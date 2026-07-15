from __future__ import annotations

import socket
import unittest
from pathlib import Path

from mock_services import TcpMockServer, running
from protocol_contract import RESPONSE_END, StreamDecoder, encode_request, encode_response


ROOT = Path(__file__).resolve().parents[2]
DEVICE_BINARY = (
    ROOT
    / "RecoveredDevice/packages/Private_KidsAutov3_24.12.22~1-1+rootful_FakeInfoOptimized/rootfs/usr/bin/kidsdaemon"
)
WINDOWS_COMMAND = ROOT / "RecoveredSource/AutoLead/Command.cs"
WINDOWS_RECEIVER = ROOT / "RecoveredSource/AutoLead/DeviceCommunicator.cs"

CORE_COMMANDS = (
    "AuthoriseDevice",
    "GetProxyInfo",
    "OpenUrl",
    "open",
    "close",
    "getapp",
    "InstallApp",
    "UninstallApp",
    "send",
    "SendFull",
    "swipe",
    "SwipeFast",
    "randomtouch",
    "touch",
    "LongTouch",
    "GetIPAddress",
    "GetIDFA",
    "GetProtectData",
    "GetBackupList",
    "Backup",
    "Restore",
    "FakeDeviceInfo",
    "GetClipboard",
    "GetWebObject",
    "RunJS",
)


class TcpContractTests(unittest.TestCase):
    def test_static_framing_evidence_exists_on_both_sides(self):
        device = DEVICE_BINARY.read_bytes()
        sender = WINDOWS_COMMAND.read_text(encoding="utf-8", errors="replace")
        receiver = WINDOWS_RECEIVER.read_text(encoding="utf-8", errors="replace")
        self.assertIn(b"{|}", device)
        self.assertIn(b"{[|]}", device)
        self.assertIn('"{|}"', sender)
        self.assertIn("{[|]}", receiver)

    def test_core_command_names_exist_on_both_sides(self):
        device = DEVICE_BINARY.read_bytes().lower()
        windows = WINDOWS_COMMAND.read_text(encoding="utf-8", errors="replace").lower()
        for command in CORE_COMMANDS:
            with self.subTest(command=command):
                self.assertIn(command.lower().encode(), device)
                self.assertIn(command.lower(), windows)

    def test_request_wire_encoding(self):
        self.assertEqual(
            encode_request("touch", "100 200"),
            "touch=100 200{|}".encode("utf-16le"),
        )

    def test_response_decoder_handles_fragmentation_and_batching(self):
        decoder = StreamDecoder(RESPONSE_END)
        wire = encode_response("touch", "done") + encode_response("open", "true")
        messages = []
        for index in range(0, len(wire), 7):
            messages.extend(decoder.feed(wire[index : index + 7]))
        self.assertEqual([(m.name, m.payload) for m in messages], [("touch", "done"), ("open", "true")])

    def test_loopback_round_trip(self):
        decoder = StreamDecoder(RESPONSE_END)
        with running(TcpMockServer({"GetIDFA": "A-B-C"})) as server:
            with socket.create_connection(server.server_address, timeout=2) as client:
                client.sendall(encode_request("GetIDFA", "1"))
                received = []
                while not received:
                    received.extend(decoder.feed(client.recv(64)))
        self.assertEqual((received[0].name, received[0].payload), ("GetIDFA", "A-B-C"))
        self.assertEqual((server.received[0].name, server.received[0].payload), ("GetIDFA", "1"))


if __name__ == "__main__":
    unittest.main()
