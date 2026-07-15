#!/usr/bin/env python3
"""Capture the RFB 3.8 handshake and one RGB332 framebuffer from a device."""

from __future__ import annotations

import argparse
import json
import socket
import struct
from datetime import datetime, timezone
from pathlib import Path


def read_exact(client: socket.socket, size: int) -> bytes:
    output = bytearray()
    while len(output) < size:
        block = client.recv(size - len(output))
        if not block:
            raise ConnectionError("RFB connection closed")
        output.extend(block)
    return bytes(output)


def rgb332_to_ppm(data: bytes, width: int, height: int) -> bytes:
    pixels = bytearray()
    for value in data:
        red = ((value >> 5) & 7) * 255 // 7
        green = ((value >> 2) & 7) * 255 // 7
        blue = (value & 3) * 255 // 3
        pixels.extend((red, green, blue))
    return f"P6\n{width} {height}\n255\n".encode("ascii") + pixels


def capture(host: str, port: int, timeout: float) -> tuple[dict, bytes]:
    with socket.create_connection((host, port), timeout=timeout) as client:
        client.settimeout(timeout)
        server_version = read_exact(client, 12)
        client.sendall(b"RFB 003.008\n")
        security_count = read_exact(client, 1)[0]
        security_types = read_exact(client, security_count)
        if 1 not in security_types:
            raise ValueError(f"RFB security type 1 unavailable: {security_types!r}")
        client.sendall(b"\x01")
        security_result = struct.unpack(">I", read_exact(client, 4))[0]
        if security_result != 0:
            raise ValueError(f"RFB security result: {security_result}")
        client.sendall(b"\x01")
        width, height = struct.unpack(">HH", read_exact(client, 4))
        pixel_format = read_exact(client, 16)
        name_length = struct.unpack(">I", read_exact(client, 4))[0]
        name = read_exact(client, name_length).decode("utf-8", "replace")
        client.sendall(struct.pack(">BBHHHH", 3, 0, 0, 0, width, height))
        header = read_exact(client, 4)
        if header[0] != 0 or struct.unpack(">H", header[2:])[0] != 1:
            raise ValueError("Unexpected framebuffer update header")
        x, y, frame_width, frame_height, encoding = struct.unpack(">HHHHi", read_exact(client, 12))
        if encoding != 0:
            raise ValueError(f"Expected raw encoding, received {encoding}")
        pixels = read_exact(client, frame_width * frame_height)
        report = {
            "captured_at_utc": datetime.now(timezone.utc).isoformat(),
            "target": {"host": host, "port": port},
            "server_version": server_version.decode("ascii", "replace"),
            "security_types": list(security_types),
            "name": name,
            "width": width,
            "height": height,
            "pixel_format_hex": pixel_format.hex().upper(),
            "rectangle": {"x": x, "y": y, "width": frame_width, "height": frame_height, "encoding": encoding},
            "frame_bytes": len(pixels),
        }
        return report, rgb332_to_ppm(pixels, frame_width, frame_height)


def main() -> int:
    parser = argparse.ArgumentParser()
    parser.add_argument("--host", required=True)
    parser.add_argument("--port", type=int, default=5901)
    parser.add_argument("--timeout", type=float, default=10.0)
    parser.add_argument("--output", type=Path, required=True)
    args = parser.parse_args()
    report, image = capture(args.host, args.port, args.timeout)
    args.output.mkdir(parents=True, exist_ok=True)
    (args.output / "rfb_capture.json").write_text(json.dumps(report, ensure_ascii=False, indent=2), encoding="utf-8")
    (args.output / "rfb_frame.ppm").write_bytes(image)
    print(f"RFB {report['width']}x{report['height']} frame_bytes={report['frame_bytes']}")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
