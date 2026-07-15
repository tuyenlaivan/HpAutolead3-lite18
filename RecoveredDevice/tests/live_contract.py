#!/usr/bin/env python3
"""Run TCP fixtures against a configured device and save normalized evidence."""

from __future__ import annotations

import argparse
import datetime as dt
import json
import re
import socket
from pathlib import Path

from protocol_contract import RESPONSE_END, StreamDecoder, encode_request


UUID = re.compile(r"\b[0-9A-Fa-f]{8}(?:-[0-9A-Fa-f]{4}){3}-[0-9A-Fa-f]{12}\b")


def normalize(value: str):
    value = value.replace("\r\n", "\n").strip()
    try:
        return json.loads(value)
    except Exception:
        return UUID.sub("<UUID>", value)


def validate(value: str, rule: dict) -> tuple[bool, str]:
    kind = rule["type"]
    if kind == "any":
        return True, "accepted"
    if kind == "non_empty":
        return bool(value), "non-empty response required"
    if kind == "one_of":
        ok = value.lower() in {str(item).lower() for item in rule["values"]}
        return ok, f"expected one of {rule['values']}"
    if kind == "json_keys":
        try:
            parsed = json.loads(value)
            missing = [key for key in rule["keys"] if key not in parsed]
            return not missing, f"missing keys: {missing}"
        except Exception as exc:
            return False, f"invalid JSON: {exc}"
    return False, f"unknown rule: {kind}"


def exchange(host: str, port: int, command: str, payload: str, response_name: str, timeout: float) -> tuple[str, bytes]:
    decoder = StreamDecoder(RESPONSE_END)
    raw = bytearray()
    with socket.create_connection((host, port), timeout=timeout) as client:
        client.settimeout(timeout)
        client.sendall(encode_request(command, payload))
        while True:
            block = client.recv(4096)
            if not block:
                raise ConnectionError("connection closed before response")
            raw.extend(block)
            messages = decoder.feed(block)
            if messages:
                message = messages[0]
                if message.name.lower() != response_name.lower():
                    raise ValueError(f"response name mismatch: {message.name}")
                return message.payload, bytes(raw)


def main() -> int:
    parser = argparse.ArgumentParser()
    parser.add_argument("--host", required=True)
    parser.add_argument("--port", type=int, default=2702)
    parser.add_argument("--fixtures", type=Path, default=Path(__file__).parent / "fixtures/tcp/read_only.json")
    parser.add_argument("--output", type=Path, required=True)
    parser.add_argument("--timeout", type=float, default=5.0)
    parser.add_argument("--enable-active", action="store_true")
    args = parser.parse_args()

    fixture = json.loads(args.fixtures.read_text(encoding="utf-8"))
    if fixture.get("requires_explicit_enable") and not args.enable_active:
        parser.error("this fixture requires --enable-active")

    report = {
        "target": {"host": args.host, "port": args.port},
        "fixture": str(args.fixtures),
        "captured_at_utc": dt.datetime.now(dt.timezone.utc).isoformat(),
        "results": [],
    }
    failures = 0
    for case in fixture["cases"]:
        item = {"id": case["id"], "command": case["command"], "payload": case["payload"]}
        try:
            response_name = case.get("response_name", case["command"])
            response, raw = exchange(args.host, args.port, case["command"], case["payload"], response_name, args.timeout)
            passed, detail = validate(response, case["expect"])
            item.update(
                {
                    "response": response,
                    "normalized_response": normalize(response),
                    "wire_hex": raw.hex().upper(),
                    "passed": passed,
                    "detail": detail,
                }
            )
            failures += int(not passed)
        except Exception as exc:
            failures += 1
            item.update({"passed": False, "detail": str(exc)})
        report["results"].append(item)

    args.output.parent.mkdir(parents=True, exist_ok=True)
    args.output.write_text(json.dumps(report, ensure_ascii=False, indent=2), encoding="utf-8")
    print(f"cases={len(report['results'])} failures={failures} output={args.output}")
    return 1 if failures else 0


if __name__ == "__main__":
    raise SystemExit(main())
