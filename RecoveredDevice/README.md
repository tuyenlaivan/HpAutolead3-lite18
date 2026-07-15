# Khôi phục thành phần phía thiết bị

Thư mục này chứa kết quả tách 32 package, báo cáo cấu trúc nhị phân ARM64, tài liệu mô-đun và bộ kiểm thử đối chiếu với mã Windows trong `RecoveredSource`.

## Điểm bắt đầu

- [Kiến trúc và luồng khởi động](docs/ARCHITECTURE.md).
- [Vai trò của toàn bộ package](docs/PACKAGE_INVENTORY.md).
- [Dịch vụ trung tâm `kidsdaemon`](docs/modules/KIDSDAEMON.md).
- [Các thư viện phía thiết bị](docs/modules/DEVICE_LIBRARIES.md).
- [Trình triển khai package trên Windows](docs/modules/INSTALLER.md).
- [Hợp đồng TCP đã xác nhận từ cả hai phía](docs/protocols/TCP_2702.md).
- [Hợp đồng HTTP và mức bằng chứng hiện có](docs/protocols/HTTP_ALIGNMENT.md).
- [Cách chạy và mở rộng bộ kiểm thử](docs/TESTING.md).
- [Phần đã đủ và phần còn thiếu](docs/RECOVERY_STATUS.md).
- [Skeleton Objective-C và cách build](Reimplementation/README.md).
- [Disassembly và fixture theo nhóm lệnh](docs/DISASSEMBLY_AND_FIXTURES.md).
- [Kết quả tìm HTTP/VNC service](docs/SERVICE_DISCOVERY.md).
- [Chạy kiểm thử với thiết bị thật](docs/LIVE_VALIDATION.md).

## Cấu trúc dữ liệu

- `packages/<package>/control`: metadata và script vòng đời package.
- `packages/<package>/rootfs`: cây tệp sẽ được đặt lên thiết bị.
- `packages/<package>/_archive`: các archive nguyên bản bên trong package.
- `reports/package_inventory.json`: metadata, SHA-256 và toàn bộ tệp.
- `reports/macho_inventory.json`: kiến trúc, thư viện liên kết, phương thức Objective-C và chuỗi mạng.
- `reports/macho/*.strings.txt`: chuỗi tĩnh theo từng Mach-O.
- `reports/macho/*.symbols.txt`: symbol theo từng Mach-O.
- `tools`: công cụ tách và tạo lại báo cáo.
- `tests`: mock server và kiểm thử hợp đồng TCP/HTTP.

## Tạo lại báo cáo

```powershell
$env:PYTHONPATH = (Resolve-Path '..\.recovery-tools\python')
python .\tools\extract_debs.py .\packages
python .\tools\analyze_packages.py .\packages .\reports
```

Hai package `debteamt` và `Private_KidsAutov3_24.12.22~1-1+rootful_FakeInfoOptimized` chứa cùng cây 21 tệp. Tất cả tệp giống SHA-256 ngoại trừ `usr/bin/kidsdaemon`; vì vậy bản `Private_...` được dùng làm mốc đối chiếu chính.
