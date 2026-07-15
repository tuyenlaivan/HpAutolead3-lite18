#!/usr/bin/env python3
"""Build a Debian package from a compiled ARM64 daemon and recovered layout."""

from __future__ import annotations

import argparse
import gzip
import io
import os
import shutil
import struct
import tarfile
import tempfile
from pathlib import Path


def ar_member(name: str, payload: bytes) -> bytes:
    header = (
        f"{name + '/':<16}{0:<12}{0:<6}{0:<6}{'100644':<8}{len(payload):<10}`\n"
    ).encode("ascii")
    return header + payload + (b"\n" if len(payload) % 2 else b"")


def tar_gz(entries: list[tuple[Path, str, int]]) -> bytes:
    buffer = io.BytesIO()
    with gzip.GzipFile(fileobj=buffer, mode="wb", mtime=0) as zipped:
        with tarfile.open(fileobj=zipped, mode="w") as archive:
            for source, destination, mode in entries:
                info = archive.gettarinfo(str(source), arcname=destination)
                info.mode = mode
                info.mtime = 0
                with source.open("rb") as stream:
                    archive.addfile(info, stream)
    return buffer.getvalue()


def is_arm64_macho(path: Path) -> bool:
    data = path.read_bytes()[:16]
    if len(data) < 8:
        return False
    if data[:4] == b"\xca\xfe\xba\xbe" and len(data) >= 12:
        return struct.unpack(">I", data[8:12])[0] == 0x0100000C
    if data[:4] == b"\xcf\xfa\xed\xfe":
        return struct.unpack("<I", data[4:8])[0] == 0x0100000C
    return False


def main() -> int:
    parser = argparse.ArgumentParser()
    parser.add_argument("--binary", type=Path, required=True, help="compiled ARM64 Mach-O daemon")
    parser.add_argument("--project", type=Path, default=Path(__file__).parents[1] / "Reimplementation")
    parser.add_argument("--output", type=Path, required=True)
    args = parser.parse_args()

    binary = args.binary.resolve()
    project = args.project.resolve()
    if not binary.is_file() or not is_arm64_macho(binary):
        parser.error("--binary must be a compiled ARM64 Mach-O executable")

    with tempfile.TemporaryDirectory() as temp_name:
        temp = Path(temp_name)
        control = temp / "control"
        shutil.copy2(project / "control", control)
        control_entries = [(control, "./control", 0o644)]

        data_entries = [(binary, "./usr/local/bin/kidsdaemon-recovered", 0o755)]
        for source in (project / "layout").rglob("*"):
            if source.is_file():
                destination = "./" + source.relative_to(project / "layout").as_posix()
                data_entries.append((source, destination, 0o644))

        package = b"!<arch>\n"
        package += ar_member("debian-binary", b"2.0\n")
        package += ar_member("control.tar.gz", tar_gz(control_entries))
        package += ar_member("data.tar.gz", tar_gz(data_entries))
        args.output.parent.mkdir(parents=True, exist_ok=True)
        args.output.write_bytes(package)
    print(f"package={args.output} bytes={args.output.stat().st_size}")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
