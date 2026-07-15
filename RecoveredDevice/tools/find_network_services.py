#!/usr/bin/env python3
"""Search recovered executables for route strings and port immediates."""

from __future__ import annotations

import json
import re
import sys
from pathlib import Path

import lief
from capstone import CS_ARCH_ARM64, CS_MODE_ARM, Cs


PORTS = {60, 1701, 2702, 5901, 8080, 50005}
ROUTES = (b"/rdwifidrive/upload", b"/runningScripts", b"/setLuaPath", b"/runLua", b"/control/start_playing")


def main() -> int:
    if len(sys.argv) != 3:
        print("usage: find_network_services.py PACKAGES_ROOT OUTPUT_JSON", file=sys.stderr)
        return 2
    root = Path(sys.argv[1]).resolve()
    output = Path(sys.argv[2]).resolve()
    decoder = Cs(CS_ARCH_ARM64, CS_MODE_ARM)
    results = []

    for path in sorted(p for p in root.rglob("*") if p.is_file() and "_archive" not in p.parts):
        data = path.read_bytes()
        route_hits = [route.decode() for route in ROUTES if route.lower() in data.lower()]
        try:
            binary = lief.MachO.parse(str(path)).at(0)
        except Exception:
            if route_hits:
                results.append({"path": path.relative_to(root).as_posix(), "routes": route_hits, "port_immediates": []})
            continue

        hits = []
        for section in binary.sections:
            if section.name != "__text":
                continue
            content = bytes(section.content)
            for instruction in decoder.disasm(content, section.virtual_address):
                numbers = {int(value, 16) for value in re.findall(r"#0x([0-9a-fA-F]+)", instruction.op_str)}
                matched = sorted(numbers & PORTS)
                if matched:
                    hits.append(
                        {
                            "address": f"0x{instruction.address:X}",
                            "instruction": f"{instruction.mnemonic} {instruction.op_str}".strip(),
                            "ports": matched,
                        }
                    )
        if route_hits or hits:
            results.append({"path": path.relative_to(root).as_posix(), "routes": route_hits, "port_immediates": hits})

    output.parent.mkdir(parents=True, exist_ok=True)
    output.write_text(json.dumps(results, ensure_ascii=False, indent=2), encoding="utf-8")
    print(f"candidate_files={len(results)} route_files={sum(bool(x['routes']) for x in results)}")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
