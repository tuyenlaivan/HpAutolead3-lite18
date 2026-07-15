# Interop harness: code Windows thật ↔ mock thiết bị

Bộ này chạy **chính lớp `DeviceCommunicator` khôi phục** (biên dịch trực tiếp từ
`RecoveredSource/AutoLead/`, không copy) làm client TCP và cho nó nói chuyện với một server
Python đóng vai thiết bị. Mục tiêu: chứng minh đường wire UTF-16LE của .NET và bộ giải mã
Python khớp nhau ở mức byte, và ghi nhận giới hạn framing đã biết.

## Thành phần

- `InteropHarness.csproj` — console net472 x86, `<Compile Include>` thẳng 3 file nguồn thật:
  `DeviceCommunicator.cs`, `StateObject.cs`, `IDeviceConnectDelegate.cs`.
- `Program.cs` — implement `IDeviceConnectDelegate`, kết nối, gửi request theo đúng khuôn
  `Encoding.Unicode.GetBytes(name + "=" + payload + "{|}")` (giống hệt `command`), thu response,
  ghi kết quả JSON ra file (tránh lẫn với `Console.WriteLine` của code thật).
- `run_interop.py` — dựng server, chạy harness, đối chiếu 2 chiều theo 2 kịch bản framing.

## Chạy

```powershell
Push-Location .\RecoveredDevice\tests\interop
python .\run_interop.py
Pop-Location
```

Nếu chưa có `bin\Release\net472\InteropHarness.exe`, runner tự build bằng SDK cục bộ.

## Kết quả kỳ vọng

| Kịch bản | Uplink (.NET→device) | Downlink (device→.NET) | Ý nghĩa |
|---|---|---|---|
| **A — framing nguyên khối** (thiết bị thật điển hình) | 6/6 OK | 6/6 OK | Parity đầy đủ: request builder + receive/framing của code gốc khớp mock byte-level |
| **B — cắt ở byte 7** (adversarial) | 6/6 OK | 0/6 | Ghi nhận giới hạn: xem bên dưới |

## Giới hạn đã xác nhận (trung thành với tool gốc)

`DeviceCommunicator.ReceiveCallback` giải mã theo **từng block**:
`Encoding.Unicode.GetString(stateObject.buffer, 0, num)` cho mỗi lần receive, rồi mới nối chuỗi.
Khi một ký tự UTF-16 (2 byte) bị chia giữa hai lần receive (biên độ lẻ), block bị giải mã sai,
làm hỏng cả terminator `{[|]}` → message không bao giờ được dispatch.

Đây **đúng như cảnh báo** trong `docs/protocols/DEVICE_TCP.md` và
`docs/IMPLEMENTATION_GAPS.md`, và là hành vi **giống bản gốc** (không phải lỗi mới). Thiết bị thật
thường gửi message đủ nhỏ (buffer 256 byte) hoặc theo biên 2-byte nên hiếm khi kích hoạt; kịch bản B
là cố ý dựng biên lẻ để phơi bày điểm giòn này. Nếu sau này muốn làm bền (đánh đổi tính trung thành),
thay bằng `System.Text.Decoder` incremental (`Encoding.Unicode.GetDecoder()`) giữ state giữa các lần
receive — nhưng việc này thay đổi hành vi nên chỉ làm khi đã thống nhất rời khỏi mục tiêu parity.
