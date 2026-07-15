# HPAutolead — mã nguồn khôi phục

Thư mục này chứa dự án C# được khôi phục từ `HPAutolead.exe`. Dự án đã được hiệu chỉnh tối thiểu để biên dịch bằng .NET SDK và hiện tạo thành công executable `net472` x86.

## Trạng thái

- 116 tệp C#, khoảng 64.937 dòng.
- Tài nguyên WinForms và biểu tượng đã được xuất.
- Target: .NET Framework 4.7.2, Windows Forms, x86.
- Build Release: thành công, 0 lỗi và 16 cảnh báo.
- PDB đi kèm không khớp checksum với executable, vì vậy chỉ được dùng để đối chiếu tên tệp nguồn cũ.

## Bắt đầu đọc

1. [Báo cáo khôi phục](docs/RECOVERY_REPORT.md)
2. [Kiến trúc tổng thể](docs/ARCHITECTURE.md)
3. [Hướng dẫn build](docs/BUILD.md)
4. [Danh mục mô-đun](docs/modules/README.md)
5. [Danh mục giao thức](docs/protocols/README.md)
6. [Ngôn ngữ kịch bản](docs/protocols/SCRIPT_LANGUAGE.md)
7. [Định dạng dữ liệu](docs/DATA_FORMATS.md)
8. [Ma trận triển khai và phần còn thiếu](docs/IMPLEMENTATION_GAPS.md)

## Thành phần phía thiết bị

Các package trong `Add_Soucre` đã được tách và phân tích riêng tại `../RecoveredDevice/README.md`. Phần này gồm cây rootfs, báo cáo 68 Mach-O, tài liệu daemon/thư viện/giao thức và 10 contract test TCP/HTTP.

## Điểm vào chính

- `AutoLead/Program.cs`: khởi động ứng dụng.
- `AutoLead/Form1Reg.cs`: giao diện và điều phối nghiệp vụ chính.
- `AutoLead/Command.cs`: đóng gói lệnh gửi tới thiết bị.
- `AutoLead/DeviceCommunicator.cs`: kênh TCP chính.
- `AutoLead/SocketManager.cs`: kênh TCP UTF-8 phụ trợ.
- `AutoLead/ThreadManager.cs`: quản lý tác vụ nền.

## Build nhanh

```powershell
..\.recovery-tools\dotnet\dotnet.exe build .\HPAutolead.csproj -c Release
```

Đầu ra nằm trong `bin/Release/net472/`.
