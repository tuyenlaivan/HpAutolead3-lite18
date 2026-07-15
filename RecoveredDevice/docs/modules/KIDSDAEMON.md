# Mô-đun `kidsdaemon`

## Định danh nhị phân

- Loại: Mach-O executable.
- Kiến trúc: ARM64.
- Kích thước: 2,038,208 byte.
- Bản mốc SHA-256: `61A8A20A85909E55DEC2B150C276D327C36E6F68FF487DBC8387A0F6EF2724C2`.
- 7,942 symbol có tên, trong đó 3,054 phương thức Objective-C được khôi phục theo symbol table.
- Liên kết 43 framework/thư viện.

## Trách nhiệm

1. Mở TCP listener chính ở cổng `2702`.
2. Nhận frame UTF-16LE, tách lệnh bằng `{|}` và phân chia tên/payload tại dấu `=` đầu tiên.
3. Điều phối lệnh qua `kidsauto_MainController`.
4. Gửi phản hồi dạng `<Tên>=<Kết quả>{[|]}`.
5. Giao tiếp với `libspringboard` cho các thao tác cần tiến trình giao diện.
6. Đọc/ghi hồ sơ, danh sách ứng dụng, dữ liệu phiên và cấu hình kết nối.
7. Gọi HTTP phía client khi cần đồng bộ dữ liệu ngoài thiết bị.

## Các lớp quan trọng

| Lớp | Số phương thức quan sát được | Phạm vi |
|---|---:|---|
| `kidsauto_MainController` | 248 | parser lệnh và điều phối trung tâm |
| `TCPServer` | 28 | CFStream listener |
| `GCDAsyncSocket` | 388 | socket bất đồng bộ |
| `GCDAsyncUdpSocket` | 336 | UDP bất đồng bộ |
| `Anna_AppSessions` | 130 | dữ liệu phiên |
| `Anna_FileTransfer` | 82 | truyền tệp |
| `Anna_DeviceInfo` | 74 | thông tin môi trường |
| `Anna_AppClean` | 72 | làm mới dữ liệu ứng dụng |
| `Anna_RRSManager` | 24 | kho phiên |
| `KIDSRequestAPI` | 18 | HTTP request/upload |

## Khác biệt giữa hai bản package

Tất cả 20 tệp còn lại có cùng SHA-256. Riêng `kidsdaemon`:

| Package | SHA-256 |
|---|---|
| `debteamt` | `67B3EB569202BE18374204D3143ABD5886642E48EBF578B13F0A5724CAC46827` |
| `Private_...` | `61A8A20A85909E55DEC2B150C276D327C36E6F68FF487DBC8387A0F6EF2724C2` |

Bộ kiểm thử dùng bản `Private_...` vì tên package thể hiện đây là biến thể tối ưu mới hơn. Bản còn lại vẫn được giữ để so sánh symbol/chuỗi ở bước phục dựng sâu hơn.

## Mức khôi phục

Đã khôi phục được interface lớp, tên phương thức, thư viện liên kết, chuỗi hằng, URL, định dạng frame và danh sách lệnh. Chưa có mã Objective-C nguyên gốc; phần thân hàm hiện vẫn là mã máy ARM64 và cần dựng lại theo từng nghiệp vụ nếu mục tiêu là source có thể biên dịch.

