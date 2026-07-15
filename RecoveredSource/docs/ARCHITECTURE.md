# Kiến trúc tổng thể

## Sơ đồ thành phần

```text
Program.Main
    |
    v
Form1Reg (WinForms + điều phối)
    |-- RunData / DataConfig / Settings
    |-- ThreadManager
    |-- Script engine
    |-- Workflow + app-state manager
    |-- Network profile manager
    |
    +-- DeviceCommunicator -- TCP UTF-16 --> dịch vụ điều khiển thiết bị
    +-- SocketManager ------ TCP UTF-8  --> dịch vụ Settings phụ trợ
    +-- VncClient ---------- VNC -------> màn hình thiết bị
    +-- SshNet/WinSCP ------ SSH/SFTP --> tệp và thư mục
    +-- WebClient/HttpClient/RestSharp -> HTTP cục bộ và dịch vụ ngoài
```

## Khởi động

`Program.Main` bật visual styles và tạo `Form1Reg`. Nếu có đối số dòng lệnh, đối số đầu tiên được truyền vào constructor; nếu không, giá trị `none` được dùng.

Constructor của `Form1Reg`:

1. Tạo toàn bộ control WinForms.
2. Khởi tạo `DeviceCommunicator`, `command`, `commandResult` và model thiết bị.
3. Nạp danh mục quốc gia, ngôn ngữ, nhà mạng, màn hình và dữ liệu mẫu.
4. Tạo danh sách workflow, bản lưu, cấu hình mạng và kịch bản.
5. Chọn một cổng cục bộ chưa dùng.
6. Gắn các tác vụ nền vào `ThreadManager`.

## Các tác vụ nền được đặt tên

- `AutoLeadThread`: chạy danh sách workflow.
- `RRSThread`: chạy danh sách trạng thái đã lưu.
- `BackupThread`: tạo bản lưu.
- `WipeThread`: đặt lại dữ liệu ứng dụng được chọn.
- `ChangeIpThread`: đổi cấu hình mạng.
- `ReconnectThread`: kết nối lại thiết bị.
- `ExeScriptThread`, `ExeScriptThreadAL`, `ExeScriptThreadRRS`: ba ngữ cảnh chạy kịch bản.

## Trạng thái dùng chung

`Form1Reg` giữ phần lớn trạng thái trong trường của form: thiết bị, ứng dụng, workflow, bản lưu, kết quả lệnh, tiến trình, proxy và control. `RunData`, `DataConfig` và `ThreadManager` dùng singleton. Vì vậy luồng nền thường cập nhật control thông qua `Invoke`/`BeginInvoke`.

## Luồng lệnh thiết bị

1. UI gọi một phương thức trong lớp `command`.
2. `command` tạo chuỗi `TênLệnh=payload{|}` và mã hóa UTF-16LE.
3. `DeviceCommunicator` gửi bytes qua TCP.
4. Thiết bị trả về một hoặc nhiều message, kết thúc bằng `{[|]}`.
5. `Form1Reg.onCommand` tách `name=result` và cập nhật `commandResult` hoặc UI.

## Luồng workflow

1. Chọn `offerItem` đang bật.
2. Chuẩn bị cấu hình mạng và ứng dụng.
3. Cập nhật hồ sơ môi trường nếu được chọn.
4. Mở URL hoặc ứng dụng.
5. Chạy kịch bản trước, trong và sau bước mở.
6. Chờ phản hồi thông qua `commandResult` với timeout.
7. Ghi runtime, màu trạng thái, nhận xét và tùy chọn tạo bản lưu.

## Nợ kỹ thuật nổi bật

- `Form1Reg.cs` gần 1 MB và trộn UI, I/O, network, parsing cùng nghiệp vụ.
- Polling bằng `Thread.Sleep` xuất hiện nhiều.
- Timeout và trạng thái phản hồi nằm trong các biến bool/int dùng chung.
- Chuỗi giao thức không có schema/version chính thức.
- Nhiều endpoint, tên tệp và giá trị mặc định nằm trực tiếp trong mã.

