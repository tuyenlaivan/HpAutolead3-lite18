"""Interop C# <-> mock: chay CHINH DeviceCommunicator that (bien dich tu RecoveredSource/AutoLead)
lam client, ket noi toi server TCP dong vai thiet bi, va doi chieu 2 chieu.

Hai kich ban framing:

  A) FRAMING THIET BI THUC TE (nguyen khoi): server gui ca response mot lan (bien gioi ky tu
     UTF-16 thang hang). Day la truong hop dien hinh cua thiet bi that. KY VONG: round-trip OK.

  B) FRAMING CAT-LE (adversarial, giong mock_services): server cat response o byte 7 (le) de test
     bo giai ma incremental cua Python. DeviceCommunicator giai ma theo TUNG BLOCK
     (Encoding.Unicode.GetString(buffer,0,num)) nen ky tu UTF-16 bi chia doi lam hong terminator.
     KY VONG: harness KHONG dispatch duoc message -> ghi nhan gioi han that (dung canh bao trong
     docs/IMPLEMENTATION_GAPS.md va docs/protocols/DEVICE_TCP.md). Day la hanh vi trung thanh voi
     tool goc, khong phai loi moi.

Chay:
  python run_interop.py
"""

from __future__ import annotations

import json
import os
import socketserver
import subprocess
import sys
import tempfile
import threading
from contextlib import contextmanager

HERE = os.path.dirname(os.path.abspath(__file__))
TESTS = os.path.dirname(HERE)
ROOT = os.path.dirname(os.path.dirname(TESTS))
sys.path.insert(0, TESTS)

from protocol_contract import REQUEST_END, StreamDecoder, encode_response  # noqa: E402

HARNESS_EXE = os.path.join(HERE, "bin", "Release", "net472", "InteropHarness.exe")
DOTNET = os.path.join(ROOT, ".recovery-tools", "dotnet", "dotnet.exe")
CSPROJ = os.path.join(HERE, "InteropHarness.csproj")

RESPONSES = {
    "GetIDFA": "idfa-ABCDEF-123456",
    "getinfo": '{"model":"iPhone12,1","ios":"16.5"}',
    "touch": "done",
    "swipe": "done",
    "Backup": "true",
    "open": "done",
}


def _make_handler(split_at):
    class _H(socketserver.BaseRequestHandler):
        def handle(self):
            decoder = StreamDecoder(REQUEST_END)
            while True:
                try:
                    data = self.request.recv(4096)
                except OSError:
                    break
                if not data:
                    break
                for message in decoder.feed(data):
                    self.server.received.append(message)
                    result = self.server.responses.get(message.name.lower(), "done")
                    resp = encode_response(message.name, result)
                    if split_at is not None and len(resp) > split_at:
                        self.request.sendall(resp[:split_at])
                        self.request.sendall(resp[split_at:])
                    else:
                        self.request.sendall(resp)
    return _H


class _Server(socketserver.ThreadingTCPServer):
    allow_reuse_address = True
    daemon_threads = True

    def __init__(self, responses, split_at):
        super().__init__(("127.0.0.1", 0), _make_handler(split_at))
        self.responses = {k.lower(): v for k, v in responses.items()}
        self.received = []


@contextmanager
def running(server):
    t = threading.Thread(target=server.serve_forever, daemon=True)
    t.start()
    try:
        yield server
    finally:
        server.shutdown()
        server.server_close()
        t.join(timeout=2)


def ensure_harness():
    if os.path.exists(HARNESS_EXE):
        return
    print("[build] dang build harness ...")
    subprocess.run([DOTNET, "build", CSPROJ, "-c", "Release", "-v", "q"], check=True, cwd=ROOT)


def run_harness(port):
    outfd, outpath = tempfile.mkstemp(suffix=".json")
    os.close(outfd)
    try:
        proc = subprocess.run([HARNESS_EXE, str(port), outpath],
                              capture_output=True, text=True, timeout=40)
        if proc.returncode != 0:
            return None, proc.stderr.strip()
        with open(outpath, "r", encoding="utf-8") as fh:
            return json.load(fh), None
    finally:
        try:
            os.remove(outpath)
        except OSError:
            pass


def _expected_responses(sent):
    out = []
    for r in sent:
        name = r.partition("=")[0]
        out.append(f"{name}={RESPONSES.get(name, 'done')}")
    return out


def scenario(title, split_at, expect_roundtrip):
    server = _Server(RESPONSES, split_at)
    port = server.server_address[1]
    with running(server):
        data, err = run_harness(port)
    print(f"\n=== {title} ===")
    if data is None:
        print("[FAIL] harness loi:", err)
        return False

    sent = data["sent"]
    received = data["received"]
    server_got = [f"{m.name}={m.payload}" for m in server.received]

    ok_up = server_got == sent  # .NET -> device (request decode)
    expected = _expected_responses(sent)
    ok_down = received == expected  # device -> .NET (response decode)

    print(f"[.NET->device] mock nhan dung {len(server_got)}/{len(sent)} request: {'OK' if ok_up else 'MISMATCH'}")
    if not ok_up:
        print("   gui :", sent)
        print("   nhan:", server_got)
    print(f"[device->.NET] harness giai ma {len(received)}/{len(expected)} response: {'OK' if ok_down else 'khac ky vong'}")
    if received != expected:
        print("   mong:", expected)
        print("   nhan:", received)

    if expect_roundtrip:
        passed = ok_up and ok_down
        print("=>", "PASS" if passed else "FAIL")
        return passed
    else:
        # Ky vong: request van decode duoc (uplink on), nhung downlink KHONG round-trip
        # (ghi nhan gioi han decoder theo-block cua code goc).
        documented = ok_up and not ok_down
        print("=> Ghi nhan gioi han (uplink OK, downlink hong do UTF-16 chia byte le):",
              "DUNG NHU DU DOAN" if documented else "KHAC DU DOAN")
        return documented


def main():
    ensure_harness()
    a = scenario("A) Framing thiet bi thuc te (nguyen khoi)", split_at=None, expect_roundtrip=True)
    b = scenario("B) Framing cat-le byte 7 (adversarial)", split_at=7, expect_roundtrip=False)
    print("\n----------------------------------------")
    print("Kich ban A (parity binh thuong):", "PASS" if a else "FAIL")
    print("Kich ban B (gioi han decoder goc):", "GHI NHAN DUNG" if b else "KHAC DU DOAN")
    return 0 if (a and b) else 1


if __name__ == "__main__":
    raise SystemExit(main())
