#!/usr/bin/env python3
"""Disassemble recovered Objective-C methods into command-oriented reports."""

from __future__ import annotations

import json
import re
import sys
from pathlib import Path

import lief
from capstone import CS_ARCH_ARM64, CS_MODE_ARM, Cs


GROUP_RULES = {
    "transport": ("init]", "startrocketlisten", "analydata", "returnresult", "tcpserver", "send_8hi0"),
    "identity": ("authorise", "verifyaccount", "deviceinfo", "fakecarrier", "faketimezone", "fakelocation", "fakelanguage", "fakeregion", "fakescreen", "fakelanip", "fakebattery", "devicename", "getappleaccount", "applyappleaccount"),
    "applications": ("openurl", "openapp", "openapplication", "closeapp", "closeapplication", "cleanipa", "backupipa", "uninstallapp", "installapp", "wipeapp", "getapp"),
    "sessions": ("backup", "restore", "savecomment", "getbackuplist", "deletebackuplist", "rrs", "sessions"),
    "interaction": ("sendtext", "sendfull", "movemouse", "swipe", "touch", "inputtext", "presshome", "screenshot"),
    "network": ("proxy", "externalip", "configureproxies", "proxychains"),
    "ipc": ("cpdmessage", "mainthread", "withuserinfo", "messagecenter", "safaricenter"),
}


def group_for(symbol: str) -> str:
    lowered = symbol.lower()
    for group, terms in GROUP_RULES.items():
        if any(term in lowered for term in terms):
            return group
    return "other"


def safe_name(symbol: str) -> str:
    return re.sub(r"[^A-Za-z0-9_.-]+", "_", symbol).strip("_")[:180]


def main() -> int:
    if len(sys.argv) != 3:
        print("usage: disassemble_command_groups.py MACHO OUTPUT_DIR", file=sys.stderr)
        return 2
    binary_path = Path(sys.argv[1]).resolve()
    output = Path(sys.argv[2]).resolve()
    output.mkdir(parents=True, exist_ok=True)

    binary = lief.MachO.parse(str(binary_path)).at(0)
    methods = {}
    addresses = sorted({symbol.value for symbol in binary.symbols if symbol.value})
    for symbol in binary.symbols:
        if symbol.name.startswith(("-[kidsauto_MainController", "+[kidsauto_MainController")):
            methods.setdefault(symbol.name, symbol.value)

    decoder = Cs(CS_ARCH_ARM64, CS_MODE_ARM)
    raw = binary_path.read_bytes()
    index = []
    for name, address in sorted(methods.items(), key=lambda item: item[1]):
        next_address = next((candidate for candidate in addresses if candidate > address), address + 4)
        size = max(4, min(next_address - address, 128 * 1024))
        offset = binary.virtual_address_to_offset(address)
        code = raw[offset : offset + size]
        instructions = list(decoder.disasm(code, address))
        group = group_for(name)
        group_dir = output / group
        group_dir.mkdir(parents=True, exist_ok=True)
        destination = group_dir / f"{address:016X}_{safe_name(name)}.s"
        lines = [f"; source: {binary_path}", f"; symbol: {name}", f"; address: 0x{address:X}", f"; inferred-size: {size}", ""]
        lines.extend(f"0x{item.address:016X}:\t{item.mnemonic:<9}\t{item.op_str}" for item in instructions)
        destination.write_text("\n".join(lines) + "\n", encoding="utf-8")
        index.append(
            {
                "group": group,
                "symbol": name,
                "address": f"0x{address:X}",
                "inferred_size": size,
                "instruction_count": len(instructions),
                "assembly": destination.relative_to(output).as_posix(),
            }
        )

    (output / "index.json").write_text(json.dumps(index, ensure_ascii=False, indent=2), encoding="utf-8")
    summary = {group: sum(1 for item in index if item["group"] == group) for group in sorted({i["group"] for i in index})}
    print(json.dumps({"methods": len(index), "groups": summary}, ensure_ascii=False))
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
