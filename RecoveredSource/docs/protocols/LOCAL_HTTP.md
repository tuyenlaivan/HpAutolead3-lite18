# Giao thức HTTP cục bộ

## Dịch vụ trên thiết bị

### Port 60

```text
POST http://<device>:60/rdwifidrive/upload
```

Dùng để upload tệp bằng `HttpClient`.

### Port 8080

- `/control/start_playing?path=/<file>`: bắt đầu chạy tệp script.
- `/runningScripts`: đọc danh sách script đang chạy.
- `/files`: liệt kê file.
- `/file/delete?path=/<path>`: xóa file.

### Port 50005

- `/setLuaPath`: thiết lập đường dẫn Lua.
- `/runLua`: chạy Lua.
- `/status`: kiểm tra trạng thái.

## Local proxy controller trên Windows

Base URL:

```text
http://127.0.0.1:22999/api
```

Endpoint quan sát được:

- `GET /proxy_status/<port>`
- `PUT /proxies/<port>` với JSON country.
- `POST /refresh_sessions/<port>`
- `GET /proxies_running`

Form gọi các endpoint qua `curl.exe` và phân tích JSON phản hồi.

## Nguyên tắc triển khai tương thích

- Giữ nguyên method, path, query key và định dạng JSON.
- Trả status code rõ ràng, body UTF-8 và timeout hữu hạn.
- Với upload, xác định field multipart đúng bằng cách đối chiếu đoạn `HttpRequestMessage` trong form.
- Với Lua runner, trả text mà vòng polling hiện tại có thể so sánh trực tiếp.

