# Ma trận triển khai và phần còn thiếu

## Đã khôi phục phía Windows

| Thành phần | Trạng thái |
|---|---|
| WinForms UI, control và event | Có trong C# và RESX |
| Workflow chính | Có trong `Form1Reg` |
| Parser và dispatcher script | Đã có |
| TCP client và request builder | Đã có |
| Response parser | Đã có |
| VNC client | Có qua dependency |
| SSH/SFTP/WinSCP | Đã có |
| Model dữ liệu và cấu hình | Đã có |
| HTTP client và adapter | Đã có |
| Project `net472` x86 | Build Release thành công |

## Đã khôi phục thêm từ package thiết bị

| Thành phần | Trạng thái |
|---|---|
| 32 package `.deb` | Đã tách đầy đủ control/rootfs |
| `kidsdaemon` ARM64 | Đã lấy symbol, phương thức, chuỗi, thư viện liên kết |
| TCP server cổng 2702 | Đã xác định trong `kidsdaemon` |
| Request/response framing | Đã đối chiếu khớp cả hai phía |
| Danh sách lệnh lõi | Đã đối chiếu với `Command.cs` |
| `libspringboard` và IPC | Đã xác định cấu hình khởi động và vai trò |
| Thư viện thiết bị đi kèm | Đã kiểm kê và lập SHA-256 |
| Mock TCP/HTTP | Đã tạo |
| Contract tests | 10/10 test đạt |

Xem bộ tài liệu mới tại `../RecoveredDevice/README.md`.

## Phần còn thiếu để đạt hành vi giống hoàn toàn

| Thành phần | Trạng thái hiện tại |
|---|---|
| Source Objective-C/C++ của daemon | Mới có interface/symbol và mã máy ARM64 |
| HTTP server cổng 60/8080/50005 | Route chỉ xuất hiện phía Windows; package hiện tại không chứa implementation |
| VNC server cổng 5901 | Chưa thấy trong package hiện tại |
| Schema response đầy đủ | Có parser Windows nhưng chưa có fixture từ daemon thật cho mọi lệnh |
| Test lỗi, timeout, reconnect, nhiều client | Mock đã có nền tảng, chưa phủ hết |
| Toolchain đóng gói ARM64 | Chưa dựng project/package mới |
| End-to-end trên môi trường đích | Chưa thực hiện |

## Khác biệt của executable Windows khôi phục

- Tên biến cục bộ do decompiler tạo lại.
- Một số control flow được tái dựng từ IL.
- PDB không khớp checksum với executable hiện tại.
- Compiler và metadata của bản build mới khác bản gốc.
- Một số chuỗi giao diện cần chuẩn hóa encoding.

## Đã xác nhận bằng interop C# ↔ mock (mới)

Harness `RecoveredDevice/tests/interop/` biên dịch trực tiếp `DeviceCommunicator.cs` thật và cho nó
nói chuyện với server TCP đóng vai thiết bị:

- **Framing nguyên khối (thiết bị điển hình):** round-trip đầy đủ 6/6 request và 6/6 response,
  khớp byte-level UTF-16LE ↔ Python. Tầng transport khôi phục đạt parity dưới điều kiện bình thường.
- **Framing cắt biên lẻ (adversarial):** uplink vẫn 6/6, nhưng downlink 0/6 — xác nhận thực nghiệm
  điểm giòn của decoder theo-block (`Encoding.Unicode.GetString` mỗi lần receive) đã nêu trong
  `docs/protocols/DEVICE_TCP.md`. Đây là hành vi giống bản gốc, không phải lỗi mới.

Chi tiết và cách chạy: `RecoveredDevice/tests/interop/README.md`.

## Mốc tiếp theo

1. Dựng skeleton Objective-C cho TCP server, controller và IPC bridge.
2. Phục dựng từng nhóm hàm từ symbol/mã ARM64 và thêm fixture.
3. Bổ sung package chứa các HTTP/VNC service còn thiếu.
4. Chạy contract test với daemon thật và lưu response chuẩn.
5. Đóng gói bản thử nghiệm rồi kiểm tra khởi động, reconnect và tải lớn.
