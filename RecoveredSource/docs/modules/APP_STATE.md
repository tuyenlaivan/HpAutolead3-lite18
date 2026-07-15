# Mô-đun ứng dụng và trạng thái

## Danh sách ứng dụng

Thiết bị trả danh sách dạng `bundleId|displayName;...`. `onGetListApp` chuyển từng mục thành `appDetail`, loại một số ứng dụng hệ thống khỏi danh sách thao tác và cập nhật combo/list UI. Danh sách được cache theo serial trong `applist.dat`.

## Cài đặt và mở ứng dụng

`command` cung cấp `InstallApp`, `UninstallApp`, `openApp` và `close`. Các wrapper trong form đặt lại `cmdResult`, gửi request và chờ kết quả `done`, `true`, `notfound` hoặc timeout.

Tệp cài đặt có thể được tải lên bằng SFTP/HTTP cục bộ trước khi lệnh cài được gửi. Danh sách file và app ID được đối chiếu bởi `checkInstallFile`.

## Đặt lại dữ liệu ứng dụng

Người dùng chọn app đơn hoặc danh sách. Payload chứa bundle ID, tùy chọn loại bỏ app và tùy chọn cập nhật hồ sơ. `cmdResult.wipe` làm tín hiệu hoàn tất. Các danh sách bổ sung được lưu tại `C:\AutoleadManager\LeadWipeApps.txt` và `RRSWipeApps.txt`.

## Bản lưu trạng thái

`backup` giữ file name, app list, comment, country, runtime và timestamp. Các nghiệp vụ:

- Lấy danh sách.
- Tạo bản lưu từ một hoặc nhiều app.
- Cập nhật comment/runtime.
- Xóa mục được chọn hoặc toàn bộ.
- Khôi phục.
- Nhập/xuất bằng SFTP và ZIP.
- Duyệt thư mục con.
- Lọc theo tuổi, country, app và trạng thái chọn.

## Luồng RRS

`autoRRS` chọn bản lưu tuần tự hoặc ngẫu nhiên, chuẩn bị network, bảo đảm app tồn tại, đặt lại dữ liệu liên quan, khôi phục, mở từng app, chờ, chạy script, cập nhật comment và bỏ chọn mục đã hoàn tất.

## Dữ liệu bảo lưu

Các lệnh `GetAllProtectData`, `GetProtectData`, `AddProtectData` và `RemoveProtectData` quản lý danh sách đường dẫn cần giữ lại trong lúc thay đổi trạng thái ứng dụng.

