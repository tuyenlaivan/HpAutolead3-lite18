#!/usr/bin/env python3
"""Capture non-mutating HTTP service responses from a configured device."""

from __future__ import annotations

import argparse
import datetime as dt
import json
import urllib.error
import urllib.request
from pathlib import Path


READ_ONLY_ROUTES = (
    (8080, "/runningScripts"),
    (8080, "/files"),
    (50005, "/status"),
)


def normalize(body: str):
    body = body.replace("\r\n", "\n").strip()
    try:
        return json.loads(body)
    except Exception:
        return body


def main() -> int:
    parser = argparse.ArgumentParser()
    parser.add_argument("--host", required=True)
    parser.add_argument("--output", type=Path, required=True)
    parser.add_argument("--timeout", type=float, default=5.0)
    args = parser.parse_args()

    report = {
        "target": args.host,
        "captured_at_utc": dt.datetime.now(dt.timezone.utc).isoformat(),
        "results": [],
    }
    reachable = 0
    for port, route in READ_ONLY_ROUTES:
        url = f"http://{args.host}:{port}{route}"
        item = {"method": "GET", "port": port, "route": route}
        try:
            with urllib.request.urlopen(url, timeout=args.timeout) as response:
                raw = response.read()
                body = raw.decode(response.headers.get_content_charset() or "utf-8", errors="replace")
                item.update(
                    {
                        "reachable": True,
                        "status": response.status,
                        "content_type": response.headers.get("Content-Type", ""),
                        "body": body,
                        "normalized_body": normalize(body),
                        "wire_body_hex": raw.hex().upper(),
                    }
                )
                reachable += 1
        except Exception as exc:
            item.update({"reachable": False, "error": str(exc)})
        report["results"].append(item)

    args.output.parent.mkdir(parents=True, exist_ok=True)
    args.output.write_text(json.dumps(report, ensure_ascii=False, indent=2), encoding="utf-8")
    print(f"routes={len(READ_ONLY_ROUTES)} reachable={reachable} output={args.output}")
    return 0 if reachable else 1


if __name__ == "__main__":
    raise SystemExit(main())
