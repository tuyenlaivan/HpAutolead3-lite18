# Dịch vụ tương thích phía thiết bị

Đây là bản dựng Objective-C dựa trên symbol, mã máy và contract đã quan sát. Mục tiêu hiện tại là tái tạo hình dạng giao thức để kiểm thử hai phía; những hành vi chưa có response mẫu được đánh dấu rõ, không được coi là đã khớp hoàn toàn.

## Thành phần

- `kidsauto_MainController`: nhận lệnh TCP, chọn handler và đặt đúng tên response.
- `TCPServer` và `connection`: listener IPv4 cổng 2702, UTF-16LE, ghép frame phân mảnh và nhiều client.
- `KAIPCBridge`: cầu nối `CFMessagePort` tới tiến trình giao diện.
- `KAHTTPServer` và `KADeviceHTTPServices`: dịch vụ HTTP tương thích ở cổng 60, 8080 và 50005.
- `KARFBServer`: khung RFB 3.8 ở cổng 5901, có handshake, input event và framebuffer raw.
- `layout`: cấu hình khởi động nền cho package thử nghiệm.

## Trạng thái handler

Đã có thân xử lý cục bộ cho thông tin thiết bị, phiên bản, IDFA, clipboard, proxy, địa chỉ mạng nội bộ, thư mục, dữ liệu bảo vệ và truy vấn ứng dụng. Nhóm thao tác giao diện được chuyển qua IPC. Nếu đầu nhận IPC chưa được triển khai, response là `not_implemented` để runner phân biệt với response thật.

HTTP đã có parser, upload, danh sách tệp, xóa tệp, trạng thái script và cầu nối chạy script. RFB đã có giao thức tối thiểu nhưng framebuffer hiện là nguồn ảnh thay thế; cần thiết bị mẫu để nối nguồn màn hình thật và xác nhận kích thước/pixel format.

## Tạo package ARM64

Môi trường đã được cài trong WSL `Ubuntu-24.04`, Theos nằm tại `/home/codex/theos`, SDK hiện có là iPhoneOS 16.5. Chạy từ thư mục gốc workspace:

```powershell
powershell -ExecutionPolicy Bypass -File .\RecoveredDevice\Reimplementation\build_arm64.ps1
```

Script sao chép project vào filesystem Linux trước khi đóng gói để giữ đúng permission của Debian control archive. Kết quả:

`RecoveredDevice/Reimplementation/packages/com.recovered.kidsdaemon_0.1.0_iphoneos-arm.deb`

Binary trong package đã được xác nhận là Mach-O 64-bit ARM64.

## Giới hạn xác nhận

- Chưa có thiết bị mẫu nên chưa chạy được kiểm thử khởi động và đối chiếu response thực.
- Một số nghiệp vụ phụ thuộc tiến trình giao diện vẫn cần implementation phía nhận IPC.
- HTTP/RFB được dựng từ contract phía Windows; chưa có package gốc chứa các service này để đối chiếu mã máy.
- Kích thước và pixel format RFB cần được chuẩn hóa bằng capture thực tế.
