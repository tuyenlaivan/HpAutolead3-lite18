# Mô-đun HTTP và tích hợp

## HTTP client

Mã dùng nhiều lớp:

- `WebClient` cho GET/POST đơn giản.
- `HttpClient` cho upload và request có handler.
- `RestSharp` trong `RequestsClient` cho POST JSON, cookie, header, proxy và retry.
- `curl.exe` cho local proxy controller và kiểm tra network.

`RequestsClient.Post` ghép query parameters, header, cookie và JSON body, thử tối đa ba lần theo mặc định, nghỉ hai giây giữa các lần và trả `RequestTimeout` khi hết lượt.

## Nhóm endpoint

- Dịch vụ quản lý phiên ứng dụng và cập nhật.
- Dịch vụ tra cứu IP, country, timezone và location.
- Local proxy controller.
- HTTP service trên thiết bị để upload file và chạy script.
- Dịch vụ hộp thư tạm thời qua REST/GraphQL.
- Dịch vụ nhận mã xác nhận từ nhiều nhà cung cấp.
- Dịch vụ số dư và xử lý yêu cầu tài khoản trong `Withdraw`.

## DTO

- Mail: `Api1SecMail`, `Api1SecMailReadMessage`, `ApiDropmail`, `SessionDropmail`, `AddressesDropmail`, `Dropmail`.
- Network: `TinsoftProxy`, `Tinsoftsv`, `ProxyTinsoft`, `LocationTinsoft`, `ResponseMicro`, `MicroleavesInfo`, `LuminatiPort`.
- Session HTTP: `SessionHeaders`, `SessionParams`, `CookieData`, `GiftCardInfo`, `SiteData`.
- Update: `Update`, `Status`, `UpdateStatus`.

## Quản lý cấu hình

Endpoint, token và tham số hiện nằm rải rác trong form và script. Khi triển khai mới, đưa base URL và credential vào một provider cấu hình, không ghi credential vào log, và tạo adapter riêng cho từng dịch vụ để thay đổi độc lập.

## Retry và timeout

Timeout hiện không đồng nhất: từ vài giây cho TCP, 10–120 giây cho command polling, tới vòng lặp chờ message. Cần định nghĩa policy chung theo loại request và hỗ trợ cancellation.

