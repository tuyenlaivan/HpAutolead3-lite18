# Báo cáo khôi phục

## Nguồn đầu vào

| Tệp | SHA-256 |
|---|---|
| `HPAutolead.exe` | `C480D50AD2040B27BC33E234444CC23D45528E5BA4B8AE31A22F3646C155F367` |
| `HpAutolead.pdb` | `10C33ED337E2C92590B72645E8FA914651163AB6F078E692CE16A55AF8CE878D` |

Executable là assembly .NET x86. PDB chứa tên đường dẫn nguồn như `Form1Reg.cs`, `Command.cs`, `DeviceCommunicator.cs`, `Script.cs`, `SSHConnector.cs` và `backup.cs`, nhưng symbol không khớp assembly hiện tại. ILSpy từ chối ghép PDB vào executable; vì vậy mã được khôi phục trực tiếp từ IL.

## Công cụ

- .NET SDK 10.0 cài cục bộ trong `.recovery-tools/dotnet`.
- ILSpyCmd 10.1.1 cài cục bộ trong `.recovery-tools/ilspy`.
- Chế độ xuất project, namespace lồng thư mục, tham chiếu dependency tại thư mục cha.

## Điều chỉnh để build

Các thay đổi dưới đây chỉ nhằm tái tạo project có thể biên dịch:

- Chuyển `HintPath` của DLL sang thư mục cha.
- Thêm `System.Resources.Extensions` để biên dịch tài nguyên nhị phân trong RESX.
- Cố định phiên bản `System.Memory` và `System.Runtime.CompilerServices.Unsafe`.
- Đổi `LangVersion` sinh tự động thành `preview` tương thích SDK hiện tại.
- Thay cú pháp chỉ mục cuối mảng bằng `array[array.Length - 1]` cho `net472`.
- Gọi rõ `Enumerable.Reverse` tại sáu vị trí bị chọn nhầm overload `Span.Reverse`.

## Kết quả

- Build Release thành công.
- Executable khôi phục: `bin/Release/net472/HpAutolead.exe`.
- SHA-256 bản build: `A0DBCE2B6C50B2F209E379564977210FE878C60C3E347E41A6BB31B633ECF6A1`.
- Bản build không thể có hash giống bản đầu vào vì metadata, compiler, timestamp và cách đóng gói tài nguyên khác nhau.

## Độ tin cậy

| Phần | Mức độ |
|---|---|
| Tên lớp, trường, phương thức | Cao |
| Thân phương thức | Cao, có một số cấu trúc được ILSpy tái dựng |
| Tên biến cục bộ | Trung bình; PDB không dùng được |
| Bố cục WinForms | Cao; lấy từ IL và RESX |
| Giao thức TCP | Cao; framing và encoding hiện rõ trong mã |
| Hành vi thành phần phía thiết bị | Một phần; chỉ suy ra từ phía Windows |
| API bên ngoài | Trung bình; endpoint hiện rõ nhưng dịch vụ có thể thay đổi |

## Các điểm cần kiểm tra thêm

- `RequestsClient.cs` còn chú thích `Unknown result type` do decompiler ghi lại, dù project vẫn build.
- `ThreadManager` dùng `Thread.Abort`, `Suspend` và `Resume`; đây là cơ chế cũ, cần kiểm thử kỹ khi thay runtime.
- Nhiều khối `catch` rỗng làm mất thông tin nguyên nhân khi chạy.
- `Form1.cs` và `Form1Reg.cs` chứa nhiều phần giống nhau; entry point hiện dùng `Form1Reg`.
- Một số chuỗi giao diện bị sai encoding trong IL đã khôi phục.

