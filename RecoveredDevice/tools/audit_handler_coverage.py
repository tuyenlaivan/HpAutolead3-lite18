#!/usr/bin/env python3
"""Ra soat coverage handler iOS vs danh sach lenh TCP cua Windows.

Trich ten lenh wire (main-channel, TCP 2702) tu RecoveredSource/AutoLead/Command.cs va doi chieu
voi dispatcher trong RecoveredDevice/Reimplementation/src/kidsauto_MainController.m. In ma tran:
so lenh, nhom da xu ly (local / IPC), va danh sach `not_implemented`.

Doc truc tiep tu source nen ket qua tu cap nhat khi them handler. Chay:
  python tools/audit_handler_coverage.py
Tuy chon: --json de xuat may doc; exit code 0 luon (bao cao, khong pass/fail).
"""

from __future__ import annotations

import argparse
import json
import os
import re
import sys

HERE = os.path.dirname(os.path.abspath(__file__))
DEVICE = os.path.dirname(HERE)
ROOT = os.path.dirname(DEVICE)
COMMAND_CS = os.path.join(ROOT, "RecoveredSource", "AutoLead", "Command.cs")
CONTROLLER_M = os.path.join(DEVICE, "Reimplementation", "src", "kidsauto_MainController.m")

# Hang thuoc class `Command` (kenh phu UTF-8 qua SocketManager) — KHONG phai TCP 2702.
SECONDARY = {"getstatus", "killsettings", "checkituneslogin", "logoutitune", "updatestatus", "launchapp"}


def extract_windows_commands(path: str) -> set[str]:
    """Chi lay ten lenh dung TRUOC dau '=' trong moi loi goi GetBytes (main-channel that su).

    Ho tro 2 dang: literal "Name=..." va bien `var + "=" ...` (resolve `var` ve
    `string var = "Name";` gan nhat phia truoc trong cung ham).
    """
    text = open(path, encoding="utf-8", errors="replace").read()
    names: set[str] = set()
    for call in re.finditer(r'GetBytes\(', text):
        start = call.end()
        stmt = text[start:start + 400]  # du de bao truong doi so GetBytes
        stmt = re.sub(r'^\s*string\.Concat\(\s*', '', stmt)
        # a) "Name=" literal ngay dau doi so
        lit = re.match(r'\s*"([A-Za-z][A-Za-z0-9_]*)=', stmt)
        if lit:
            names.add(lit.group(1).lower())
            continue
        # b) var + "=..." -> resolve var (literal bat dau bang '=', vd `text + "=1{|}"`)
        var = re.match(r'\s*([A-Za-z_][A-Za-z0-9_]*)\s*\+\s*"=', stmt)
        if var:
            vname = var.group(1)
            # tim assignment gan nhat phia truoc: string vname = "Name";
            before = text[:start]
            asg = re.findall(rf'\b{re.escape(vname)}\s*=\s*"([A-Za-z][A-Za-z0-9_]*)"\s*;', before)
            if asg:
                names.add(asg[-1].lower())
    return {n for n in names if n not in SECONDARY}


def extract_ios_handlers(path: str) -> tuple[set[str], set[str]]:
    text = open(path, encoding="utf-8", errors="replace").read()
    # Local: cac nhanh [key isEqualToString:@"xxx"] trong dispatchCommand (truoc nhanh IPC).
    local = {m.lower() for m in re.findall(r'isEqualToString:@"([A-Za-z0-9_]+)"', text)}
    # IPC: mang trong isInteractionCommand -> NSSet setWithArray:@[ @"..","..." ].
    ipc: set[str] = set()
    block = re.search(r'setWithArray:@\[(.*?)\]', text, re.S)
    if block:
        ipc = {m.lower() for m in re.findall(r'@"([A-Za-z0-9_]+)"', block.group(1))}
    # Loai key chi dung cho response-name mapping / getapp special (khong phai handler local that su).
    # deviceInfoJSON nhan authorisedevice/getinfo; cac key con lai la handler local hoac alias.
    local -= ipc
    return local, ipc


def main() -> int:
    ap = argparse.ArgumentParser()
    ap.add_argument("--json", action="store_true")
    args = ap.parse_args()

    win = extract_windows_commands(COMMAND_CS)
    local, ipc = extract_ios_handlers(CONTROLLER_M)
    handled = (local | ipc) & win
    not_impl = sorted(win - handled)

    result = {
        "windows_main_channel": len(win),
        "ios_local": sorted(local & win),
        "ios_ipc": sorted(ipc & win),
        "handled_total": len(handled),
        "not_implemented_count": len(not_impl),
        "not_implemented": not_impl,
    }

    if args.json:
        print(json.dumps(result, indent=2, ensure_ascii=False))
        return 0

    print(f"Lenh main-channel (Command.cs): {len(win)}")
    print(f"iOS xu ly cuc bo   : {len(handled & (local & win))}  {sorted(handled & local)}")
    print(f"iOS qua IPC        : {len(ipc & win)}  {sorted(ipc & win)}")
    print(f"Da xu ly (tong)    : {len(handled)}")
    print(f"not_implemented    : {len(not_impl)}")
    for n in not_impl:
        print(f"    - {n}")
    return 0


if __name__ == "__main__":
    sys.exit(main())
