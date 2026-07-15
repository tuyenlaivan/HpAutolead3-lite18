# Mô-đun triển khai package trên Windows

## Định danh

- Tệp: `Add_Soucre/Cai_Deb_Iphone.exe`.
- SHA-256: `7F389587CA6170704516F5D9508AD44B85DFF38BA1AFD03D0B75A4C08D821A54`.
- Dạng đóng gói: PyInstaller, Python 3.13, giao diện Tkinter.
- Entry point: `Cai_Deb_Iphone.pyc`.
- Thư viện chính: Paramiko, threading, JSON và `concurrent.futures`.

## Workflow đã khôi phục

1. Người dùng nhập một hoặc nhiều địa chỉ thiết bị và chọn thư mục package.
2. Ứng dụng lấy toàn bộ tệp có đuôi `.deb` trong thư mục.
3. Tạo tối đa 4 worker, mỗi worker xử lý một thiết bị.
4. Mỗi worker mở SSH với timeout 10 giây rồi mở SFTP.
5. Tạo thư mục tạm `/var/root/deb_installs` nếu chưa tồn tại.
6. Upload từng package vào thư mục tạm với chế độ xác nhận.
7. Chạy trình quản lý package cho từng tệp và chờ exit status.
8. Cập nhật số package đã xử lý, đóng SFTP/SSH và trả tổng số.

## Trạng thái source

Archive PyInstaller đã được tách vào `RecoveredDevice/installer`. Python 3.13 bytecode chưa được dựng lại thành source dòng-lệnh hoàn chỉnh, nhưng đã có:

- `reports/installer_structure.json`: lớp, hàm, tham số, hằng và số dòng gốc.
- `reports/installer_disassembly.txt`: disassembly đầy đủ của entry bytecode.

## Điểm cần cải thiện khi dựng lại

- Thứ tự package hiện phụ thuộc thứ tự liệt kê của thư mục; nên chuyển sang manifest dependency có thứ tự rõ ràng.
- Workflow chờ exit status nhưng không phân loại stdout/stderr cho từng package.
- Thư mục tạm chưa được dọn sau khi hoàn tất.
- Cấu hình kết nối mặc định nên chuyển ra file cấu hình hoặc màn hình nhập riêng.
- Cập nhật Tkinter từ worker thread nên chuyển qua queue về UI thread.

