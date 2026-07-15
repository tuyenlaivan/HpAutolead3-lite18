# Mô-đun thiết bị và điều khiển

## Thành phần

- `DeviceCommunicator`: kết nối TCP chính, gửi và nhận bất đồng bộ.
- `command`: factory/adapter tạo payload lệnh.
- `commandResult`: chứa kết quả gần nhất cho từng nhóm lệnh.
- `IDeviceConnectDelegate`: callback kết nối, nhận và gửi.
- `SocketManager`: kênh TCP UTF-8 phụ trợ.
- `UDPClient`: ping và callback UDP.
- `MyVncControl`: ánh xạ chuột, bàn phím và hiển thị framebuffer.

## Nhóm lệnh

- Phiên thiết bị: thông tin, version, trạng thái và clipboard.
- Tương tác: touch, long-touch, swipe, mouse, key và text.
- Ứng dụng: list, open, close, install, uninstall.
- Tệp/trạng thái: backup, restore, subfolder và protected paths.
- Network: set/get/disable proxy, địa chỉ IP và referer.
- Hồ sơ môi trường: device info, timezone, region, language, carrier, screen và location.
- Web object: tìm object, lấy kích thước/vị trí, scroll, click và JavaScript.
- Vận hành: screenshot, log, reload và kiểm tra version.

## Mô hình đồng bộ

Phần gọi thường đặt một field trong `cmdResult` về giá trị mặc định, gửi lệnh, sau đó polling đến khi field đổi hoặc timeout. Vì không có request ID, mỗi loại lệnh giả định chỉ có một request đang chờ.

## Điều kiện để tái tạo phía thiết bị

Phía thiết bị cần cung cấp TCP server hiểu UTF-16LE, parser delimiter, dispatcher tên lệnh, response `name=value{[|]}`, cùng service thao tác ứng dụng, tệp, màn hình và thông tin hệ thống. Mã phía thiết bị không có trong assembly Windows.

