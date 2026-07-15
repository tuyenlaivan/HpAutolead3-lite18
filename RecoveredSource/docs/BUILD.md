# Hướng dẫn build và chạy thử

## Yêu cầu

- Windows 10 hoặc mới hơn.
- .NET Framework 4.7.2 runtime trên máy chạy.
- .NET SDK có khả năng build `net472`.
- Các DLL phụ thuộc vẫn nằm trong thư mục cha của `RecoveredSource`.

## Build bằng bộ SDK cục bộ

Từ thư mục gốc:

```powershell
.\.recovery-tools\dotnet\dotnet.exe restore .\RecoveredSource\HPAutolead.csproj
.\.recovery-tools\dotnet\dotnet.exe build .\RecoveredSource\HPAutolead.csproj -c Release
```

Đầu ra:

```text
RecoveredSource/bin/Release/net472/HpAutolead.exe
```

## Cấu hình project

- `OutputType`: `WinExe`.
- `TargetFramework`: `net472`.
- `PlatformTarget`: `x86`.
- `UseWindowsForms`: `true`.
- `AllowUnsafeBlocks`: `true`.

## Dependency trực tiếp

- IPAddressControlLib
- jLib
- WinSCPnet
- RemoteViewing và RemoteViewing.Windows.Forms
- Newtonsoft.Json và System.Text.Json
- Renci.SshNet và Routrek.Granados
- plist-cil
- INIFileParser
- DotNetZip
- RestSharp
- NodaTime
- System.Resources.Extensions

## Tệp runtime cần đi kèm

Ngoài DLL, ứng dụng đọc nhiều tài nguyên theo đường dẫn tương đối: `GlobalSetting`, `TextFile`, `citycode`, `tessdata`, `SCRIPT`, `Media`, `Photo`, `RRSManager`, các tệp INI/DAT/JSON và các tiện ích kết nối. Khi thử bản build, nên chạy trong một thư mục sao chép đầy đủ các tài nguyên này.

## Kiểm tra tối thiểu

1. Khởi động form mà chưa kết nối thiết bị.
2. Xác nhận các tab và tài nguyên ảnh tải được.
3. Kiểm tra đọc `Config.cfg`, INI, JSON và danh mục dữ liệu.
4. Kiểm tra lỗi kết nối được xử lý mà form không đóng.
5. Dùng dịch vụ mô phỏng để kiểm tra framing TCP trước khi nối thiết bị thật.
6. Kiểm tra từng kênh VNC, SSH/SFTP và HTTP riêng biệt.

## Cảnh báo build hiện tại

16 cảnh báo còn lại chủ yếu là API quản lý thread cũ, biến không dùng và một trường WinForms không được gán trực tiếp. Chi tiết đầy đủ nằm trong `build.log`.

