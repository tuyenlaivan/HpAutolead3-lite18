# Môi trường build ARM64

## Trạng thái

- WSL2: `Ubuntu-24.04`, dữ liệu đặt trên ổ E.
- Tài khoản build: `codex`.
- Theos: `/home/codex/theos`.
- SDK: iPhoneOS 16.5.
- Kiến trúc project: `arm64`, deployment target iOS 12.0.
- Package đã tạo: `com.recovered.kidsdaemon_0.1.0_iphoneos-arm.deb`.
- Binary đã xác nhận: `Mach-O 64-bit arm64 executable`.

## Build lặp lại

```powershell
powershell -ExecutionPolicy Bypass -File .\RecoveredDevice\Reimplementation\build_arm64.ps1
```

Không build package trực tiếp trên `/mnt/e`: NTFS biểu diễn thư mục control với permission `0777`, trong khi bộ đóng gói yêu cầu tối đa `0775`. Script build sao chép source vào `/home/codex/build`, tạo package ở đó rồi chép artifact về workspace.

## Xác minh package

```sh
dpkg-deb -I com.recovered.kidsdaemon_0.1.0_iphoneos-arm.deb
dpkg-deb -x com.recovered.kidsdaemon_0.1.0_iphoneos-arm.deb /tmp/kidsdaemon-check
file /tmp/kidsdaemon-check/usr/local/bin/kidsdaemon-recovered
```

## Điều kiện còn cần cho kiểm thử thực

- Địa chỉ thiết bị mẫu có thể truy cập từ máy chạy runner.
- Cách triển khai package phù hợp với thiết bị mẫu.
- Đầu nhận IPC tương ứng trong tiến trình giao diện.
- Thư mục capture riêng để lưu response đã chuẩn hóa và log khởi động.
