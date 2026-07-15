# Giao thức VNC và UDP

## VNC

- Host: IP thiết bị.
- Cổng: `5901`.
- Pixel format: 8 bpp.
- Max update rate: 10 frame update/giây.
- `MyVncControl` tính `ScaleX` và `ScaleY` từ framebuffer sang kích thước control.
- Clipboard từ xa được đưa vào textbox và clipboard Windows.

Input chuột được chuyển thành tọa độ thiết bị; các thao tác touch/mouse thực tế vẫn có thể đi qua giao thức TCP chính tùy control path.

## UDP

`UDPClient` kết nối UDP tới address/port do caller truyền:

- Encoding: ASCII.
- Buffer: 8192 byte.
- `send(text, callback)` gửi datagram và lưu callback gần nhất.
- `monitorConnection` gửi `ping`, chờ 5 giây và gọi disconnect callback nếu không nhận phản hồi.

`beginRceiving` nhận liên tục và gọi callback bằng toàn bộ chuỗi ASCII nhận được.

## Lưu ý

- `callback` không được kiểm tra null trước khi gọi trong receive path.
- `checkIfResponding` tự gọi lại đệ quy khi có phản hồi.
- Không có sequence number, timestamp hoặc retry policy cho UDP.

