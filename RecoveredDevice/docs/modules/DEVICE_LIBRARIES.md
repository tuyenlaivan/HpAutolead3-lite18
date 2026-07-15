# Các thành phần đi kèm

## `libspringboard`

Daemon phụ được khởi động cùng hệ thống. Symbol và chuỗi cho thấy nó làm cầu nối tới dịch vụ giao diện, nhận lệnh qua IPC và chuyển các thao tác như mở/đóng ứng dụng, phím hệ thống, màn hình và sự kiện giao diện.

## `libtouch.dylib`

Thư viện ARM64 sử dụng `CFMessagePortSendRequest`. Chuỗi kênh IPC cho thấy nó chuyển sự kiện chạm/chuột đến dịch vụ giao diện. `kidsdaemon` liên kết trực tiếp thư viện này.

## `libextendc.dylib`

Thư viện C mở rộng cho kết nối. Symbol gồm socket, timeout connect/read và DNS; chuỗi cấu hình cho thấy hỗ trợ kết nối qua HTTP và ánh xạ tên miền.

## `device_info.dylib`

Thư viện runtime lớn, liên kết 41 framework. Symbol cho thấy nó cung cấp:

- cầu nối `Anna_SpringBoard` có lệnh có/không phản hồi;
- đọc hồ sơ thiết bị và thông tin mạng;
- điều chỉnh giá trị trả về cho các API đã chọn;
- xử lý request WebKit/URLSession;
- cấu hình được nạp theo file plist.

## `kids_mobileGestalt.dylib`

Thư viện hồ sơ môi trường. Filter plist chọn UIKit, App Store và SpringBoard cùng một số tiến trình dịch vụ. Symbol cho thấy phạm vi gồm mô tả thiết bị, thông tin phần cứng và header môi trường.

## `MouseSupport.dylib`

Cung cấp con trỏ và thao tác chuột. Có trang cấu hình tốc độ, đảo nút và hướng cuộn; hai ảnh con trỏ được đặt trong `SpringBoard.app`.

## Thư viện tương thích ứng dụng

Package còn chứa một thư viện cấu hình theo tiến trình để điều chỉnh hành vi mạng và nhận diện môi trường của ứng dụng. Tệp plist quyết định phạm vi nạp; symbol đầy đủ được giữ trong báo cáo để có thể tách thành tài liệu riêng khi triển khai lại.

