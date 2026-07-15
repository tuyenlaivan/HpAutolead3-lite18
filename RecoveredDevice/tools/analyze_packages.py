#!/usr/bin/env python3
"""Create reproducible package and Mach-O inventories for the recovered device side."""

from __future__ import annotations

import hashlib
import json
import plistlib
import re
import sys
from pathlib import Path

import lief


ASCII = re.compile(rb"[\x20-\x7e]{4,}")
URL = re.compile(r"https?://[^\s\"'<>]+", re.IGNORECASE)
NETWORK_HINTS = (
    "2702",
    "1701",
    "50005",
    "8080",
    "5901",
    "socket",
    "server",
    "listen",
    "http",
    "{|}",
    "{[|]}",
)


def sha256(path: Path) -> str:
    digest = hashlib.sha256()
    with path.open("rb") as stream:
        for block in iter(lambda: stream.read(1024 * 1024), b""):
            digest.update(block)
    return digest.hexdigest().upper()


def parse_control(path: Path) -> dict[str, str]:
    result: dict[str, str] = {}
    current = ""
    for line in path.read_text(encoding="utf-8", errors="replace").splitlines():
        if line[:1].isspace() and current:
            result[current] += "\n" + line.strip()
        elif ":" in line:
            current, value = line.split(":", 1)
            result[current] = value.strip()
    return result


def strings(path: Path) -> list[str]:
    return list(dict.fromkeys(match.group().decode("ascii", "replace") for match in ASCII.finditer(path.read_bytes())))


def macho_info(path: Path, root: Path, report_dir: Path) -> dict | None:
    try:
        fat = lief.MachO.parse(str(path))
        binary = fat.at(0)
    except Exception:
        return None

    all_strings = strings(path)
    all_symbols = [symbol.name for symbol in binary.symbols if symbol.name]
    rel = path.relative_to(root).as_posix()
    safe_name = re.sub(r"[^A-Za-z0-9_.-]+", "__", rel)
    details = report_dir / "macho"
    details.mkdir(parents=True, exist_ok=True)
    (details / f"{safe_name}.strings.txt").write_text("\n".join(all_strings), encoding="utf-8")
    (details / f"{safe_name}.symbols.txt").write_text("\n".join(all_symbols), encoding="utf-8")

    return {
        "path": rel,
        "size": path.stat().st_size,
        "sha256": sha256(path),
        "cpu": str(binary.header.cpu_type).split(".")[-1],
        "file_type": str(binary.header.file_type).split(".")[-1],
        "libraries": [library.name for library in binary.libraries],
        "symbol_count": len(all_symbols),
        "objc_methods": [name for name in all_symbols if re.match(r"^[+-]\[", name)],
        "urls": sorted(set(url for value in all_strings for url in URL.findall(value))),
        "network_strings": [
            value for value in all_strings if any(hint.lower() in value.lower() for hint in NETWORK_HINTS)
        ],
        "strings_file": f"macho/{safe_name}.strings.txt",
        "symbols_file": f"macho/{safe_name}.symbols.txt",
    }


def main() -> int:
    if len(sys.argv) != 3:
        print("usage: analyze_packages.py PACKAGES_ROOT REPORT_DIR", file=sys.stderr)
        return 2
    packages_root = Path(sys.argv[1]).resolve()
    report_dir = Path(sys.argv[2]).resolve()
    report_dir.mkdir(parents=True, exist_ok=True)

    inventory = []
    machos = []
    for package in sorted(path for path in packages_root.iterdir() if path.is_dir()):
        rootfs = package / "rootfs"
        control_path = package / "control" / "control"
        files = []
        for path in sorted(p for p in rootfs.rglob("*") if p.is_file()):
            rel = path.relative_to(rootfs).as_posix()
            files.append({"path": rel, "size": path.stat().st_size, "sha256": sha256(path)})
            info = macho_info(path, packages_root, report_dir)
            if info:
                info["package"] = package.name
                machos.append(info)

        plists = []
        for path in sorted(rootfs.rglob("*.plist")):
            try:
                value = plistlib.loads(path.read_bytes())
                plists.append({"path": path.relative_to(rootfs).as_posix(), "value": value})
            except Exception:
                plists.append({"path": path.relative_to(rootfs).as_posix(), "value": None})

        inventory.append(
            {
                "directory": package.name,
                "control": parse_control(control_path) if control_path.exists() else {},
                "files": files,
                "plists": plists,
            }
        )

    (report_dir / "package_inventory.json").write_text(
        json.dumps(inventory, ensure_ascii=False, indent=2, default=str), encoding="utf-8"
    )
    (report_dir / "macho_inventory.json").write_text(
        json.dumps(machos, ensure_ascii=False, indent=2), encoding="utf-8"
    )
    print(f"packages={len(inventory)} macho_files={len(machos)}")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
