# Kiểm kê package

Đã tách thành công 32 package. File `Cai_Deb_Iphone.exe` là trình triển khai phía Windows, không phải package thiết bị nên được giữ nguyên trong `Add_Soucre`.

Trình triển khai này cũng đã được tách archive PyInstaller và phân tích riêng trong `modules/INSTALLER.md`; nó upload package qua SFTP rồi xử lý tuần tự trên tối đa bốn thiết bị song song.

## Package nghiệp vụ

| Package | Phiên bản | Vai trò |
|---|---:|---|
| `com.kidsautopro.kidsauto` (`Private_...`) | 24.12.22 | Bản chính: daemon, IPC, thư viện runtime, dữ liệu mẫu |
| `com.kidsautopro.kidsauto` (`debteamt`) | 24.12.22 | Biến thể cùng cây tệp; chỉ `kidsdaemon` khác SHA-256 |
| `com.hihi.clipboardmonitor` | 1.1.0 | Theo dõi clipboard và cầu nối dữ liệu văn bản |
| `com.hihi.showip` | 2.0-5 | Hiển thị/đọc thông tin địa chỉ kết nối |

## Lớp nạp và cấu hình

| Package | Phiên bản | Vai trò |
|---|---:|---|
| `com.ex.substitute` | 2.3.1 | Nạp thư viện động vào tiến trình được cấu hình |
| `com.opa334.choicy` | 1.4.10-3 | Chọn phạm vi nạp theo ứng dụng/tiến trình |
| `com.saurik.substrate.safemode` | 0.9.6005 | Chế độ phục hồi giao diện khi thư viện runtime gặp lỗi |
| `preferenceloader` | 2.2.8 | Nạp trang cấu hình |
| `com.opa334.altlist` | 1.0.11 | Danh sách ứng dụng trong trang cấu hình; có hai biến thể kiến trúc |
| `com.rpetrich.rocketbootstrap` | 1.1.0 | Mở rộng IPC giữa tiến trình |
| `org.coolstar.libhooker` | 0.0.1.1 | Lớp tương thích API runtime |

## Framework tương thích

| Package | Phiên bản | Vai trò |
|---|---:|---|
| `me.jjolano.fmwk.hookkit` | 1.0.16 | Framework HookKit |
| `me.jjolano.fmwk.modulous` | 1.0.9 | Framework quản lý mô-đun |
| `me.jjolano.fmwk.rootbridge` | 1.0.2 | Cầu nối đường dẫn/môi trường |
| `me.jjolano.hkmodule.substitute` | 1.0.11 | Adapter giữa lớp nạp và HookKit |
| `com.muirey03.libmryipc` | 2.0.1 | Thư viện IPC |
| `ws.hbang.common` | 1.17.1 | Cephei/CepheiPrefs và thành phần giao diện cấu hình |

## Kết nối và lưu trữ

| Package | Phiên bản | Vai trò |
|---|---:|---|
| `curl`, `libcurl4` | 8.7.1 | HTTP client và thư viện libcurl |
| `libc-ares2` | 1.28.1 | DNS bất đồng bộ |
| `libnghttp2-14` | 1.61.0 | HTTP/2 |
| `librtmp1` | 2.4 | RTMP |
| `libssh2-1` | 1.11.0 | SSH2 client library |
| `libsqlite3-1`, `sqlite3` | 3.34.1 | SQLite runtime và CLI |
| `rsync` | 3.2.4 | Đồng bộ tệp |

## Tiện ích tệp và thư viện nền

| Package | Phiên bản | Vai trò |
|---|---:|---|
| `zip` | 3.0 | Tạo archive ZIP |
| `unzip` | 6.0 | Mở archive ZIP |
| `gzip` | 1.13 | Nén GZIP |
| `libpopt0` | 1.18 | Phân tích tham số CLI |
| `libkrw0` | 1.1.1 | Thư viện tương thích cấp thấp do dependency yêu cầu |

Metadata, danh sách từng tệp, kích thước và SHA-256 đầy đủ được lưu trong `reports/package_inventory.json`. Các liên kết tệp của package được ghi vào `.symlinks.tsv` trong từng `rootfs` để bảo toàn quan hệ trên Windows.
