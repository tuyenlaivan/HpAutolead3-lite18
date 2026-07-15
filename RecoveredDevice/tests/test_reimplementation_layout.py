from __future__ import annotations

import plistlib
import unittest
from pathlib import Path


ROOT = Path(__file__).resolve().parents[1]
PROJECT = ROOT / "Reimplementation"


class ReimplementationLayoutTests(unittest.TestCase):
    def test_required_source_files_exist(self):
        required = (
            "src/main.m",
            "src/kidsauto_MainController.h",
            "src/kidsauto_MainController.m",
            "src/TCPServer.h",
            "src/TCPServer.m",
            "src/connection.h",
            "src/connection.m",
            "src/KAIPCBridge.h",
            "src/KAIPCBridge.m",
            "src/KAHTTPServer.h",
            "src/KAHTTPServer.m",
            "src/KADeviceHTTPServices.h",
            "src/KADeviceHTTPServices.m",
            "src/KARFBServer.h",
            "src/KARFBServer.m",
            "src/KASpringBoardBridge.m",
            "include/KAProtocol.h",
            "Makefile",
            "control",
        )
        for relative in required:
            with self.subTest(relative=relative):
                self.assertTrue((PROJECT / relative).is_file())

    def test_launch_configuration_matches_binary(self):
        plist = plistlib.loads((PROJECT / "layout/Library/LaunchDaemons/com.recovered.kidsdaemon.plist").read_bytes())
        self.assertEqual(plist["ProgramArguments"], ["/usr/local/bin/kidsdaemon-recovered"])
        self.assertTrue(plist["RunAtLoad"])
        self.assertTrue(plist["KeepAlive"])

    def test_protocol_constants_match_recovered_contract(self):
        source = (PROJECT / "include/KAProtocol.h").read_text(encoding="utf-8")
        self.assertIn('@"{|}"', source)
        self.assertIn('@"{[|]}"', source)
        self.assertIn("2702", source)
        self.assertIn("NSUTF16LittleEndianStringEncoding", source)

    def test_response_aliases_match_windows_parser(self):
        source = (PROJECT / "src/kidsauto_MainController.m").read_text(encoding="utf-8")
        for command, response in (
            ('@"getversion"', '@"version"'),
            ('@"getidfa"', '@"IDFA"'),
            ('@"getipaddress"', '@"IPAddress"'),
            ('@"getproxyinfo"', '@"ProxyInfo"'),
            ('@"getclipboard"', '@"clipboard"'),
        ):
            self.assertIn(f"{command}: {response}", source)

    def test_http_and_rfb_ports_are_declared(self):
        http = (PROJECT / "src/KADeviceHTTPServices.m").read_text(encoding="utf-8")
        rfb = (PROJECT / "src/kidsauto_MainController.m").read_text(encoding="utf-8")
        for port in ("60", "8080", "50005"):
            self.assertIn(f"initWithPort:{port}", http)
        self.assertIn("initWithPort:5901", rfb)

    def test_springboard_ipc_receiver_covers_frame_input_and_script_lifecycle(self):
        source = (PROJECT / "src/KASpringBoardBridge.m").read_text(encoding="utf-8")
        for command in ("captureframe", "rfbpointer", "rfbkey", "rfbtext", "startscript", "runlua", "scriptstatus"):
            self.assertIn(f'@"{command}"', source)
        self.assertIn('CFMessagePortCreateLocal', source)
        self.assertIn('hid_inject_mouse_abs_move', source)
        self.assertIn('@"RGB332"', source)


if __name__ == "__main__":
    unittest.main()
