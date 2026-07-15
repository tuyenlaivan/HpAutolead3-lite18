from __future__ import annotations

import json
import unittest
import urllib.request
from pathlib import Path

from mock_services import new_http_server, running


ROOT = Path(__file__).resolve().parents[2]
WINDOWS_FORM = ROOT / "RecoveredSource/AutoLead/Form1Reg.cs"
PACKAGES = ROOT / "RecoveredDevice/packages"


class HttpContractTests(unittest.TestCase):
    def test_windows_source_contains_all_observed_routes(self):
        source = WINDOWS_FORM.read_text(encoding="utf-8", errors="replace")
        routes = (
            ":60/rdwifidrive/upload",
            ":8080/control/start_playing?path=/",
            ":8080/runningScripts",
            ":8080/files",
            ":8080/file/delete?path=/giftok",
            ":50005/setLuaPath",
            ":50005/runLua",
            ":50005/status",
        )
        for route in routes:
            with self.subTest(route=route):
                self.assertIn(route, source)

    def test_package_set_has_no_matching_http_service_evidence(self):
        needles = (b"/rdwifidrive/upload", b"/runningScripts", b"/setLuaPath", b"/runLua")
        found = []
        for path in PACKAGES.rglob("*"):
            if path.is_file() and "_archive" not in path.parts and path.stat().st_size < 20_000_000:
                data = path.read_bytes()
                if any(needle in data for needle in needles):
                    found.append(str(path))
        self.assertEqual(found, [], "Unexpected device HTTP implementation evidence was found")

    def test_script_service_sequence(self):
        with running(new_http_server()) as server:
            base = f"http://127.0.0.1:{server.server_port}"
            self.assertIn("success", urllib.request.urlopen(base + "/control/start_playing?path=/sample.lua").read().decode())
            self.assertEqual(urllib.request.urlopen(base + "/runningScripts").read(), b"[]")
            self.assertIn("giftok", urllib.request.urlopen(base + "/files").read().decode())
            self.assertEqual(urllib.request.urlopen(base + "/file/delete?path=/giftok").read(), b"success")
        self.assertEqual(server.received[0]["query"], {"path": ["/sample.lua"]})

    def test_lua_service_sequence(self):
        with running(new_http_server()) as server:
            base = f"http://127.0.0.1:{server.server_port}"
            body = json.dumps({"path": "/var/mobile/Media/TouchSprite/lua/sample.lua"}).encode("ascii")
            request = urllib.request.Request(
                base + "/setLuaPath",
                data=body,
                method="POST",
                headers={"Accept": "application/json", "Content-Type": "application/json"},
            )
            self.assertEqual(urllib.request.urlopen(request).read(), b"ok")
            self.assertEqual(urllib.request.urlopen(base + "/runLua").read(), b"ok")
            self.assertEqual(urllib.request.urlopen(base + "/status").read(), b"f00")
        self.assertEqual(json.loads(server.received[0]["body"]), {"path": "/var/mobile/Media/TouchSprite/lua/sample.lua"})

    def test_upload_contract(self):
        boundary = "contract-boundary"
        body = (
            f"--{boundary}\r\nContent-Disposition: form-data; name=\"path\"\r\n\r\n/\r\n"
            f"--{boundary}\r\nContent-Disposition: form-data; name=\"files[]\"; filename=\"sample.txt\"\r\n"
            "Content-Type: application/octet-stream\r\n\r\nsample\r\n"
            f"--{boundary}--\r\n"
        ).encode()
        with running(new_http_server()) as server:
            request = urllib.request.Request(
                f"http://127.0.0.1:{server.server_port}/rdwifidrive/upload",
                data=body,
                method="POST",
                headers={
                    "Accept": "application/json",
                    "Content-Type": f"multipart/form-data; boundary={boundary}",
                },
            )
            self.assertEqual(json.loads(urllib.request.urlopen(request).read()), {"success": True})
        recorded = server.received[0]
        self.assertIn('name="path"', recorded["body"].decode())
        self.assertIn('name="files[]"', recorded["body"].decode())


if __name__ == "__main__":
    unittest.main()

