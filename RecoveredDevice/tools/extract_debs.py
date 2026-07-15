#!/usr/bin/env python3
"""Extract Debian package control/data archives without external Unix tools."""

from __future__ import annotations

import argparse
import io
import lzma
import os
import shutil
import sys
import tarfile
from pathlib import Path


def _decompress(path: Path) -> bytes:
    data = path.read_bytes()
    name = path.name.lower()
    if name.endswith((".xz", ".lzma")):
        return lzma.decompress(data)
    if name.endswith(".gz"):
        import gzip

        return gzip.decompress(data)
    if name.endswith((".zst", ".zstd")):
        import zstandard

        with zstandard.ZstdDecompressor().stream_reader(io.BytesIO(data)) as reader:
            return reader.read()
    return data


def _safe_members(archive: tarfile.TarFile, destination: Path):
    root = destination.resolve()
    for member in archive.getmembers():
        candidate = (destination / member.name).resolve()
        if os.path.commonpath((root, candidate)) != str(root):
            raise ValueError(f"Unsafe archive path: {member.name}")
        yield member


def _extract_tar(path: Path, destination: Path) -> int:
    destination.mkdir(parents=True, exist_ok=True)
    payload = _decompress(path)
    with tarfile.open(fileobj=io.BytesIO(payload), mode="r:") as archive:
        all_members = list(_safe_members(archive, destination))
        links = [member for member in all_members if member.issym() or member.islnk()]
        members = [member for member in all_members if member not in links]
        archive.extractall(destination, members=members, filter="data")
        if links:
            manifest = destination / ".symlinks.tsv"
            manifest.write_text(
                "path\ttarget\ttype\n"
                + "".join(
                    f"{member.name}\t{member.linkname}\t"
                    f"{'symbolic' if member.issym() else 'hard'}\n"
                    for member in links
                ),
                encoding="utf-8",
            )
        return sum(member.isfile() for member in members)


def extract_package(package_dir: Path) -> tuple[int, int]:
    archive_dir = package_dir / "_archive"
    control_archive = next(iter(sorted(archive_dir.glob("control.tar*"))), None)
    data_archive = next(iter(sorted(archive_dir.glob("data.tar*"))), None)
    if not control_archive or not data_archive:
        raise FileNotFoundError(f"Missing control/data archive in {package_dir}")

    control_dir = package_dir / "control"
    rootfs_dir = package_dir / "rootfs"
    for target in (control_dir, rootfs_dir):
        if target.exists():
            shutil.rmtree(target)
        target.mkdir(parents=True)

    return _extract_tar(control_archive, control_dir), _extract_tar(data_archive, rootfs_dir)


def main() -> int:
    parser = argparse.ArgumentParser()
    parser.add_argument("packages_root", type=Path)
    args = parser.parse_args()

    failures = 0
    for package_dir in sorted(path for path in args.packages_root.iterdir() if path.is_dir()):
        try:
            control_count, data_count = extract_package(package_dir)
            print(f"{package_dir.name}\tcontrol={control_count}\tdata={data_count}")
        except Exception as exc:  # keep inventorying all packages
            failures += 1
            print(f"{package_dir.name}\tERROR={exc}", file=sys.stderr)
    return 1 if failures else 0


if __name__ == "__main__":
    raise SystemExit(main())
