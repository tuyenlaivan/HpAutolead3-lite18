# Mô-đun network và truyền tệp

## Chế độ network

Form chứa adapter cho direct, manual proxy, SSH tunnel, VIP72, Microleaves, Tinsoft và một local proxy controller. Người dùng chọn loại, country và cổng cục bộ; `TryGetUnusedPort` chọn cổng trong khoảng 1000–65535.

## SSH tunnel

`sshcommand` tạo/chỉnh profile Bitvise, khởi chạy client với host, port 22, username, password và local forward port. Nó cũng đóng process hoặc tunnel theo cổng.

`SshChecker` dùng Routrek.Granados để:

1. Kết nối SSH2 port 22.
2. Mở port forwarding tới dịch vụ tra cứu IP.
3. Gửi HTTP request qua channel.
4. Dùng `Reader` phân tích phản hồi và xác định kết nối đã sẵn sàng.

## SFTP/WinSCP

Renci.SshNet và WinSCPnet được dùng song song cho:

- Liệt kê thư mục.
- Upload/download file.
- Tạo, xóa và làm rỗng thư mục.
- Nhập/xuất bản lưu.
- Upload ảnh, video, Lua và package.
- Hiển thị phần trăm tiến trình.

## Local proxy controller

Một service HTTP trên `127.0.0.1:22999` cung cấp trạng thái proxy, danh sách proxy đang chạy, thay đổi country và refresh session. `curl.exe` được gọi để giao tiếp với service này.

## Kiểm tra IP

`NetworkHelper` và form gọi dịch vụ tra cứu IP để lấy country, city, timezone, latitude, longitude và zipcode. Kết quả được giữ trong các field static hiện tại.

## Tệp cấu hình

- `proxy.ini`, `GlobalSetting/proxy.ini`
- `SSHFile`, `GlobalSetting/ssh.dat`
- `BitviseProfile/*.bscp`
- Danh sách proxy và account trong các list control hoặc DAT/TXT.

## Điểm cần tách khi triển khai lại

Tạo interface chung `INetworkProfileProvider` với các bước `Acquire`, `Start`, `Verify`, `Refresh`, `Stop`. Hiện mỗi provider có polling, timeout và format kết quả riêng nằm trực tiếp trong form.

