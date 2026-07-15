# Kiến trúc phía thiết bị

## Tổng quan

```text
Windows Form1Reg
  |-- TCP UTF-16LE, cổng 2702 ------------> kidsdaemon
  |                                           |-- xử lý lệnh và phản hồi
  |                                           |-- quản lý ứng dụng/tệp/cấu hình
  |                                           |-- gọi SpringBoard qua IPC
  |                                           `-- dùng CFNetwork, SQLite, WebKit
  |
  |-- HTTP cổng 60/8080/50005 ------------> dịch vụ chưa có trong Add_Soucre
  |
  `-- SSH/SFTP ----------------------------> dịch vụ hệ thống + tiện ích package

libspringboard <---- IPC ---- kidsdaemon
DynamicLibraries ---------> tiến trình được chọn bởi plist filter
libtouch -----------------> kênh thao tác giao diện
libextendc ---------------> phần mở rộng kết nối/proxy
```

## Khởi động

Package chính cài hai cấu hình dịch vụ:

1. `/Library/LaunchDaemons/com.kids.libspringboard.plist` chạy `/usr/libexec/libspringboard`.
2. `/Library/LaunchDaemons/com.kidsautopro.kidsdaemon.plist` chạy `/usr/bin/kidsdaemon`.

Cả hai đều `RunAtLoad=true` và `KeepAlive=true`. `kidsdaemon` chạy dưới tài khoản hệ thống, kiểu nền, có cấu hình bộ nhớ riêng. Script cài đặt nạp hai dịch vụ rồi làm mới tiến trình giao diện để nhận thư viện mới.

## Công nghệ đã xác định

- Native Mach-O ARM64, Objective-C/C/C++.
- Foundation, CoreFoundation, UIKit, CoreGraphics, WebKit, CFNetwork và Security.
- GCDAsyncSocket/AsyncSocket cho TCP và UDP.
- `TCPServer` dựa trên CFStream cho listener chính.
- RocketBootstrap và CFMessagePort cho IPC nội bộ.
- SQLite cho dữ liệu cục bộ.
- RNCryptor, zlib và libiconv cho dữ liệu đóng gói/chuyển đổi.
- SystemConfiguration và NetworkExtension cho cấu hình kết nối.
- Các framework `HookKit`, `RootBridge`, `Modulous` là lớp tương thích môi trường.
- SFTP/SSH, curl, rsync, zip, unzip, gzip và sqlite3 được cung cấp bằng package riêng.
- Trình triển khai package là Python 3.13/Tkinter đóng gói bằng PyInstaller, dùng Paramiko và tối đa bốn worker.

## Mô-đun runtime chính

| Thành phần | Vai trò quan sát được |
|---|---|
| `kidsauto_MainController` | Khởi tạo listener, phân tích lệnh, điều phối phản hồi |
| `TCPServer` / `connection` | Listener, read/write stream và danh sách kết nối |
| `Anna_FileTransfer` | Kết nối máy chủ và truyền tệp |
| `Anna_AppSessions`, `kids_Sessions` | Lưu/khôi phục phiên dữ liệu |
| `Anna_AppClean`, `kids_cleans` | Làm mới dữ liệu ứng dụng |
| `Anna_DeviceInfo`, `DataFakeInfo` | Đọc và áp dụng hồ sơ môi trường |
| `Anna_RRSManager` | Quản lý kho phiên và đồng bộ tệp |
| `KIDSRequestAPI` | GET/POST/PUT và multipart HTTP phía client |
| `TTSystemProxyManager`, `KIDSSCProxyManager` | Cấu hình kết nối hệ thống |
| `Anna_SpringBoard` | Gửi yêu cầu IPC đến dịch vụ giao diện |

Danh sách symbol đầy đủ nằm trong `reports/macho/` và bản tổng hợp máy đọc được nằm trong `reports/macho_inventory.json`.
