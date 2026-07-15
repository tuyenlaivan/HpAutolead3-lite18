# Trạng thái khôi phục phía thiết bị

## Đã hoàn thành

- Tách 32/32 package và bảo toàn metadata, script vòng đời, rootfs cùng checksum.
- Phân tích 68 Mach-O: kiến trúc, thư viện, symbol, phương thức Objective-C và chuỗi giao thức.
- Xác định `kidsdaemon` là TCP server cổng 2702; đối chiếu encoding và framing với mã Windows.
- Disassemble 124 phương thức controller thành tám nhóm, có index và fixture theo nhóm lệnh.
- Dựng Objective-C cho controller, TCP server, connection và IPC bridge.
- Bổ sung thân xử lý cục bộ cho nhóm đọc thông tin; nhóm tương tác được định tuyến qua IPC.
- Dựng HTTP compatibility service ở cổng 60, 8080, 50005 và RFB 3.8 ở cổng 5901.
- Cài WSL2, Theos và iPhoneOS 16.5 SDK; biên dịch và đóng gói thành công binary Mach-O ARM64.
- Tạo package `com.recovered.kidsdaemon_0.1.0_iphoneos-arm.deb`.
- Chạy 20 test: framing, fragmentation, reconnect, payload lớn, nhiều client, HTTP workflow, alias response, layout và package; 20/20 đạt.

## Mức hoàn thiện theo lớp

| Lớp | Trạng thái | Điều còn cần xác nhận |
|---|---|---|
| Windows client | Source đã khôi phục và build được | Đối chiếu UI toàn bộ workflow trên môi trường mục tiêu |
| TCP transport 2702 | Đã triển khai và kiểm thử mock | Capture byte thực từ thiết bị |
| Handler đọc dữ liệu | Đã có implementation tham chiếu | Giá trị và định dạng chính xác theo từng phiên bản thiết bị |
| Handler tương tác | Đã có dispatcher và IPC bridge | Đầu nhận IPC và response thực |
| HTTP 60/8080/50005 | Đã có implementation theo contract | Lỗi, timeout và vòng đời script thực |
| RFB 5901 | Đã có RFB 3.8 tối thiểu | Nguồn framebuffer, kích thước và pixel format thực |
| Package ARM64 | Đã tạo và kiểm tra cấu trúc | Khởi động trên thiết bị mẫu |

## Chưa thể gọi là giống hoàn toàn

Phần còn thiếu hiện không còn là toolchain hay skeleton. Khoảng trống chính là dữ liệu quan sát từ thiết bị mẫu:

1. Response chuẩn của toàn bộ handler, gồm cả lỗi và timeout.
2. Đầu nhận IPC cho các thao tác phụ thuộc tiến trình giao diện.
3. Vòng đời thật của script HTTP và nội dung `/runningScripts`/`status` theo thời gian.
4. Framebuffer thật cho RFB và cách thiết bị áp dụng input event.
5. Kiểm thử khởi động, reconnect, fragmentation, nhiều client và tải lớn trên daemon đã cài.
6. Báo cáo đối chiếu end-to-end giữa Windows client và package ARM64.

Vì chưa có địa chỉ thiết bị mẫu, các mục trên đang ở trạng thái chờ dữ liệu thực, không phải thiếu môi trường build.

## Artifact chính

- Source: `RecoveredDevice/Reimplementation/src`
- Package: `RecoveredDevice/Reimplementation/packages/com.recovered.kidsdaemon_0.1.0_iphoneos-arm.deb`
- Fixture: `RecoveredDevice/tests/fixtures/tcp`
- Live runner: `RecoveredDevice/tests/live_contract.py`, `live_http_contract.py`
- Disassembly: `RecoveredDevice/disassembly`
- Hướng dẫn ARM64: `RecoveredDevice/docs/TOOLCHAIN_ARM64.md`
