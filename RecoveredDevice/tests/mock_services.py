"""Small loopback services used to compare client and device protocol behavior."""

from __future__ import annotations

import json
import socketserver
import threading
from contextlib import contextmanager
from http.server import BaseHTTPRequestHandler, ThreadingHTTPServer
from urllib.parse import parse_qs, urlsplit

from protocol_contract import REQUEST_END, RESPONSE_END, StreamDecoder, encode_response


class _TcpHandler(socketserver.BaseRequestHandler):
    def handle(self):
        decoder = StreamDecoder(REQUEST_END)
        while data := self.request.recv(4096):
            for message in decoder.feed(data):
                self.server.received.append(message)
                response = encode_response(message.name, self.server.responses.get(message.name.lower(), "done"))
                # Deliberately split on an odd byte to verify incremental decoding.
                self.request.sendall(response[:7])
                self.request.sendall(response[7:])


class TcpMockServer(socketserver.ThreadingTCPServer):
    allow_reuse_address = True

    def __init__(self, responses=None):
        super().__init__(("127.0.0.1", 0), _TcpHandler)
        self.responses = {key.lower(): value for key, value in (responses or {}).items()}
        self.received = []


class HttpMockHandler(BaseHTTPRequestHandler):
    def _record(self, body=b""):
        parsed = urlsplit(self.path)
        self.server.received.append(
            {
                "method": self.command,
                "path": parsed.path,
                "query": parse_qs(parsed.query),
                "content_type": self.headers.get("Content-Type", ""),
                "accept": self.headers.get("Accept", ""),
                "body": body,
            }
        )
        return parsed

    def do_GET(self):
        parsed = self._record()
        body = {
            "/control/start_playing": b"success",
            "/runningScripts": b"[]",
            "/files": b'["giftok"]',
            "/file/delete": b"success",
            "/runLua": b"ok",
            "/status": b"f00",
        }.get(parsed.path, b"not-found")
        self.send_response(200 if body != b"not-found" else 404)
        self.end_headers()
        self.wfile.write(body)

    def do_POST(self):
        length = int(self.headers.get("Content-Length", "0"))
        body = self.rfile.read(length)
        parsed = self._record(body)
        if parsed.path == "/setLuaPath":
            try:
                response = b"ok" if json.loads(body)["path"] else b"invalid"
            except Exception:
                response = b"invalid"
        elif parsed.path == "/rdwifidrive/upload":
            response = b'{"success":true}'
        else:
            response = b"not-found"
        self.send_response(200 if response != b"not-found" else 404)
        self.end_headers()
        self.wfile.write(response)

    def log_message(self, *_):
        pass


@contextmanager
def running(server):
    thread = threading.Thread(target=server.serve_forever, daemon=True)
    thread.start()
    try:
        yield server
    finally:
        server.shutdown()
        server.server_close()
        thread.join(timeout=2)


def new_http_server():
    server = ThreadingHTTPServer(("127.0.0.1", 0), HttpMockHandler)
    server.received = []
    return server
