# Giao thức SSH, SFTP và WinSCP

## SSH

- Port mặc định: 22.
- Authentication: username/password.
- Protocol: SSH2.
- Thư viện: Routrek.Granados và Renci.SshNet.

`SshChecker.CheckFresh` nhận một dòng `host|user|password`, tạo SSH connection, forward tới HTTP service kiểm tra IP, gửi request `/json` và chờ `Reader` xác nhận phản hồi.

## Bitvise profile

`sshcommand` thao tác profile `.bscp`, thay local forward port và gọi Bitvise client bằng command-line arguments. Local port được gắn với thiết bị và đóng khi đổi profile.

## SFTP

Renci `SftpClient` dùng cho:

- Upload/download file.
- Liệt kê và duyệt thư mục.
- Tạo/xóa thư mục.
- Import/export bản lưu.
- Upload media, photo, Lua, package và file cấu hình.

Các callback `uploadPercent`, `downloadPercent`, `importPercent`, `exportPercent` cập nhật tiến trình UI.

## WinSCP

WinSCP `Session` được dùng cho một số phiên truyền file và cài đặt package. Project hiện có thiết lập chấp nhận host key theo policy cũ; khi triển khai lại nên dùng fingerprint cấu hình rõ ràng.

## Đường dẫn

`convert_path` đổi đường dẫn Windows/Unix. Nhiều đường dẫn thiết bị được tạo trực tiếp trong `Form1Reg`; nên gom chúng vào một catalog theo phiên bản service phía thiết bị.

