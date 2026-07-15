# Giao thức HTTP bên ngoài

## Phân loại

Mã nguồn gọi bốn nhóm dịch vụ:

1. Tra cứu IP và vị trí.
2. Quản lý network profile.
3. Hộp thư và mã xác nhận.
4. Phiên tài khoản, số dư và cập nhật ứng dụng.

Endpoint cụ thể nằm trong `Form1Reg.cs`, `NetworkHelper.cs`, `TinsoftProxy.cs`, `UpdateHelpter.cs` và `Withdraw.cs`. Một số URL hoặc API key được ghi trực tiếp trong bản cũ; tài liệu không nhân bản credential, và implementation mới nên đọc chúng từ cấu hình bảo mật.

## Tra cứu IP

Request chung:

```text
GET <ip-info-base>/<ip>
```

Các trường response được đọc gồm IP, country, country code, city, region, zip, timezone, latitude và longitude. Response được deserialize bằng Newtonsoft.Json hoặc `DataContractJsonSerializer` vào `ipData`.

## Network provider

Mẫu chung:

```text
GET <provider>/change-or-acquire?key=<key>&location=<location>
GET <provider>/status?key=<key>
```

Adapter chuyển response thành host, port, country, thời gian còn lại và trạng thái. UI sau đó áp dụng profile vào local port hoặc gửi tới thiết bị.

## Hộp thư

REST mailbox cung cấp thao tác tạo địa chỉ, liệt kê message theo login/domain và đọc message theo ID. Model: `Api1SecMail`, `Api1SecMailReadMessage`.

GraphQL mailbox cung cấp mutation tạo session và query session/mail. Model: `ApiDropmail`, `SessionDropmail`, `AddressesDropmail`, `Dropmail`.

Runtime polling đến khi tìm thấy nội dung cần thiết hoặc timeout rồi lưu vào biến script.

## Adapter mã xác nhận

Các provider có tên endpoint khác nhau nhưng cùng state machine:

1. Gửi API key và service ID để tạo phiên.
2. Đọc session/request ID và số được cấp.
3. Poll endpoint chi tiết/message.
4. Khi có dữ liệu, tách mã và đưa vào script.
5. Kết thúc hoặc hủy phiên khi timeout.

Field trạng thái dùng chung trong form: `smsru_id`, `smsru_number`, `smsru_sms`.

## Phiên tài khoản và số dư

`Withdraw.cs` dùng `RequestsClient`, `SessionHeaders`, `SessionParams`, cookie và proxy để đọc danh sách liên quan tới phiên, đọc số dư, khởi tạo một yêu cầu đổi điểm, đọc thông tin đơn và xác nhận kết quả qua các bước HTTP kế tiếp.

Các request yêu cầu nhiều header, query parameter và cookie phụ thuộc phiên. Khi tái cấu trúc, tạo DTO request/response cho từng endpoint và test bằng fixture đã ẩn dữ liệu phiên.

## Xác thực ứng dụng và cập nhật

Form gửi serial, phiên bản thiết bị và phiên bản service tới server ứng dụng, sau đó giải mã response và đọc thời hạn, version và serial. `UpdateHelpter` kiểm tra metadata phiên bản, tải file và báo progress.

## Retry và lỗi

- `RequestsClient`: mặc định ba lần, nghỉ hai giây.
- Nhiều adapter khác polling bằng `Thread.Sleep` và vòng lặp thời gian.
- Phần lớn lỗi được chuyển thành chuỗi rỗng/false hoặc bị bỏ qua.

Implementation mới nên dùng timeout, cancellation, response model có `status/error/data`, và log correlation ID theo mỗi phiên.

