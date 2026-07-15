# Giao thức TCP UTF-8 phụ trợ

## Transport

- TCP IPv4.
- Cổng cố định được gọi trong form: `1701`.
- Timeout connect: 6 giây.
- Timeout chờ response mặc định: 60 giây.

## Request

`SocketManager` mã hóa UTF-8 và thêm newline:

```text
<command>\r\n
```

## Response

Client nhận block tối đa 8192 byte, nối UTF-8 vào buffer và coi response hoàn tất khi chunk mới chứa dấu `;`. `SendCMDWithResuts` bỏ tất cả dấu `;` và trim kết quả.

## Command quan sát được

- `killSettings`
- `logoutItune`
- `checkItunesLogin`
- `handleSettings|go_appleid`
- `handleSettings|show_login`
- `handleSettings|login|<id>|<password>`
- `exit`

## Mục đích

Kênh này điều khiển một service Settings riêng trên thiết bị, tách khỏi TCP UTF-16 chính. Form dùng nó cho các bước mở Settings, kiểm tra trạng thái phiên và nhập thông tin tài khoản.

## Giới hạn

- Dấu `;` vừa là terminator vừa bị xóa toàn bộ khỏi nội dung.
- Không có request ID hoặc multiplexing.
- `sentCommand` dùng polling 100 ms.
- Khi timeout, client tự gọi reconnect.

