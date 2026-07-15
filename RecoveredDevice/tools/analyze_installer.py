#!/usr/bin/env python3
"""Create readable reports for the Python 3.13 installer entry-point bytecode."""

from __future__ import annotations

import dis
import json
import marshal
import sys
import types
from pathlib import Path


def describe(code: types.CodeType) -> dict:
    return {
        "name": code.co_name,
        "qualified_name": code.co_qualname,
        "source_file": code.co_filename,
        "first_line": code.co_firstlineno,
        "arguments": list(code.co_varnames[: code.co_argcount]),
        "names": list(code.co_names),
        "strings": [value for value in code.co_consts if isinstance(value, str)],
        "children": [describe(value) for value in code.co_consts if isinstance(value, types.CodeType)],
    }


def main() -> int:
    if len(sys.argv) != 3:
        print("usage: analyze_installer.py ENTRY_PYC REPORT_DIR", file=sys.stderr)
        return 2
    pyc = Path(sys.argv[1])
    report_dir = Path(sys.argv[2])
    report_dir.mkdir(parents=True, exist_ok=True)
    code = marshal.loads(pyc.read_bytes()[16:])
    (report_dir / "installer_structure.json").write_text(
        json.dumps(describe(code), ensure_ascii=False, indent=2), encoding="utf-8"
    )
    with (report_dir / "installer_disassembly.txt").open("w", encoding="utf-8") as stream:
        dis.dis(code, file=stream, depth=20, show_caches=False, adaptive=False)
    print(f"entry={pyc} report={report_dir}")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
