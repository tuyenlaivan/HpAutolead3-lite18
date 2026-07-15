from __future__ import annotations

import concurrent.futures
import socket
import unittest

from mock_services import TcpMockServer, running
from protocol_contract import RESPONSE_END, StreamDecoder, encode_request


def round_trip(address, command="getversion", payload="1", fragment=0):
    decoder = StreamDecoder(RESPONSE_END)
    wire = encode_request(command, payload)
    with socket.create_connection(address, timeout=3) as client:
        if fragment:
            for index in range(0, len(wire), fragment):
                client.sendall(wire[index : index + fragment])
        else:
            client.sendall(wire)
        while True:
            messages = decoder.feed(client.recv(4096))
            if messages:
                return messages[0]


class TcpStressTests(unittest.TestCase):
    def test_reconnect_twenty_times(self):
        with running(TcpMockServer({"getversion": "1.0"})) as server:
            values = [round_trip(server.server_address).payload for _ in range(20)]
        self.assertEqual(values, ["1.0"] * 20)

    def test_byte_by_byte_fragmentation(self):
        with running(TcpMockServer()) as server:
            message = round_trip(server.server_address, "touch", "100 200", fragment=1)
        self.assertEqual((message.name, message.payload), ("touch", "done"))

    def test_large_payload(self):
        payload = "X" * (1024 * 1024)
        with running(TcpMockServer()) as server:
            message = round_trip(server.server_address, "fixture", payload, fragment=997)
        self.assertEqual(message.payload, "done")
        self.assertEqual(server.received[0].payload, payload)

    def test_eight_parallel_clients(self):
        with running(TcpMockServer()) as server:
            with concurrent.futures.ThreadPoolExecutor(max_workers=8) as pool:
                futures = [pool.submit(round_trip, server.server_address, "fixture", str(index), 3) for index in range(40)]
                results = [future.result(timeout=5).payload for future in futures]
        self.assertEqual(results, ["done"] * 40)


if __name__ == "__main__":
    unittest.main()

