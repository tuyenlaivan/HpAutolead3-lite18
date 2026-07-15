from __future__ import annotations

import subprocess
import sys
import tempfile
import unittest
from pathlib import Path


ROOT = Path(__file__).resolve().parents[2]
BUILDER = ROOT / "RecoveredDevice/tools/build_test_package.py"
REFERENCE_BINARY = (
    ROOT
    / "RecoveredDevice/packages/Private_KidsAutov3_24.12.22~1-1+rootful_FakeInfoOptimized/rootfs/usr/bin/kidsdaemon"
)


def ar_names(data: bytes):
    if not data.startswith(b"!<arch>\n"):
        raise ValueError("not an ar archive")
    offset = 8
    names = []
    while offset + 60 <= len(data):
        header = data[offset : offset + 60]
        name = header[:16].decode("ascii").strip().rstrip("/")
        size = int(header[48:58].decode("ascii").strip())
        names.append(name)
        offset += 60 + size + (size % 2)
    return names


class PackageBuilderTests(unittest.TestCase):
    def test_builder_creates_standard_deb_members(self):
        with tempfile.TemporaryDirectory() as temp:
            output = Path(temp) / "smoke.deb"
            subprocess.run(
                [sys.executable, str(BUILDER), "--binary", str(REFERENCE_BINARY), "--output", str(output)],
                check=True,
                capture_output=True,
                text=True,
            )
            self.assertEqual(ar_names(output.read_bytes()), ["debian-binary", "control.tar.gz", "data.tar.gz"])


if __name__ == "__main__":
    unittest.main()
