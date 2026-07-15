# Mô-đun UI và điều phối

## Trách nhiệm

`Form1Reg` vừa là WinForms form chính vừa là bộ điều phối nghiệp vụ. Nó tạo control, xử lý sự kiện, giữ trạng thái kết nối, gọi giao thức thiết bị, chạy tác vụ nền và lưu cấu hình.

## Khu vực giao diện

- Support: kết nối, URL, ứng dụng, clipboard, ghi thao tác và màn hình từ xa.
- RRS: danh sách trạng thái, khôi phục, nhập/xuất, lọc và vòng lặp.
- Network: SSH, VIP72, Microleaves, manual proxy, Tinsoft, domain và script proxy.
- AutoLead: workflow, delay, URL, app và điều kiện chạy.
- Setting/ExSetting: tùy chọn thiết bị, network, import/export và điều khiển nhiều thiết bị.
- Script: kịch bản theo workflow và theo trạng thái.
- Manager: bảng nhiều thiết bị, chia danh sách và tác vụ hàng loạt.
- TextFile/AppData: sửa tệp dữ liệu và chọn thư mục ứng dụng.
- Withdraw: mô-đun phiên tài khoản và xử lý số dư được tách trong `Withdraw.cs`.

## Model UI quan trọng

- `offerListItem`, `offerListItemGlobal`: workflow cục bộ và dùng chung.
- `listbackup`: trạng thái đã lưu.
- `AppList`: danh sách ứng dụng nhận từ thiết bị.
- `listScriptAL`, `listScriptRRS`: kịch bản theo hai ngữ cảnh.
- `listssh`, `listvipacc`: cấu hình network.
- `cmdResult`: mailbox trạng thái phản hồi.

## Quy tắc tương tác thread

Tác vụ nền không cập nhật control trực tiếp. Phần lớn đường chạy dùng `Invoke` hoặc `BeginInvoke`; tuy nhiên vẫn còn nhiều trường dùng chung chưa có khóa. Khi tách mô-đun, nên đưa trạng thái vào service và truyền event/progress về UI.

## Điểm mở rộng

- Tách `InitializeComponent` sang designer riêng.
- Tách `WorkflowService`, `BackupService`, `NetworkService`, `ScriptRuntime` và `DeviceSession`.
- Thay polling bool bằng `TaskCompletionSource` hoặc request ID.
- Chuẩn hóa trạng thái UI thành enum thay vì màu và text.

