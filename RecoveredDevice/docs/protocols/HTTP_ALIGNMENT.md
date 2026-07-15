# Đối chiếu HTTP

## Kết luận bằng chứng

Các route dưới đây xuất hiện rõ trong `Form1Reg.cs`, nhưng không tìm thấy chuỗi route, listener hoặc executable tương ứng trong 32 package của `Add_Soucre`. Vì vậy đây là hợp đồng phía Windows đã xác định, còn implementation phía thiết bị chưa được khôi phục từ bộ package hiện tại.

## Dịch vụ upload, cổng 60

```http
POST /rdwifidrive/upload
Accept: application/json
Content-Type: multipart/form-data
```

Multipart fields:

- `path`: `/`
- `files[]`: nội dung tệp, kèm filename

## Dịch vụ script, cổng 8080

| Method | Path | Dữ liệu/giá trị phía Windows chờ |
|---|---|---|
| GET | `/control/start_playing?path=/<file>` | body chứa `success` |
| GET | `/runningScripts` | kết thúc khi body bằng `[]` |
| GET | `/files` | danh sách tên tệp |
| GET | `/file/delete?path=/giftok` | xác nhận xóa |

Polling `/runningScripts` bắt đầu sau 1 giây và lặp khoảng 3 giây một lần.

## Dịch vụ Lua, cổng 50005

Thiết lập tệp:

```http
POST /setLuaPath
Accept: application/json
Content-Type: application/json

{"path":"/var/mobile/Media/TouchSprite/lua/<file>"}
```

Sau đó:

| Method | Path | Giá trị phía Windows chờ |
|---|---|---|
| GET | `/runLua` | body chứa `ok` |
| GET | `/status` | hoàn tất khi body bằng `f00` |

## Mock đối chiếu

`tests/mock_services.py` hiện thực đủ route, method, query, JSON và multipart ở loopback. Các test xác nhận chuỗi gọi phía Windows và body mong đợi. Mock này là specification executable, không được xem là bằng chứng rằng package hiện tại có ba dịch vụ HTTP trên.

