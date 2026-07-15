# Disassembly và fixture theo nhóm lệnh

## Kết quả

Đã tách disassembly cho 124 phương thức của `kidsauto_MainController` bằng địa chỉ symbol trong Mach-O ARM64.

| Nhóm | Số hàm |
|---|---:|
| Applications | 14 |
| Identity/environment | 18 |
| Interaction | 15 |
| IPC | 10 |
| Network | 12 |
| Sessions/data | 21 |
| Transport | 7 |
| Chưa phân nhóm | 27 |

Mỗi tệp `.s` ghi source binary, symbol, virtual address, kích thước suy ra và instruction ARM64. `disassembly/index.json` liên kết nhóm, symbol, địa chỉ và đường dẫn assembly.

## Symbol quan trọng

| Symbol | Địa chỉ |
|---|---:|
| `init` | `0x100009A70` |
| `StartRocketListen` | `0x100009E50` |
| `returnResult...` | `0x10000B060` |
| `analyData...` | `0x10000BBD8` |
| `verifyAccount...` | `0x10001A0A8` |
| `authoriseDevice...` | `0x10001ABB0` |
| `openUrl...` | `0x10001C2E0` |
| `installApp...` | `0x100028434` |
| `fakeDeviceInfo...` | `0x10002964C` |
| `getBackupList...` | `0x10002B4E8` |
| `sendtext...` | `0x10002D56C` |
| `Anna_Swipe...` | `0x10002EA24` |
| TCP start method | `0x1000323B8` |

## Fixture

Các fixture JSON nằm trong `tests/fixtures/tcp`:

- `read_only.json`: thông tin, phiên bản, IDFA, proxy, IP và clipboard.
- `interaction.json`: touch, swipe và text; yêu cầu bật rõ khi chạy thật.
- `applications.json`: đọc ứng dụng phía trước và danh sách ứng dụng; yêu cầu bật rõ.

Mỗi case có command, payload, quy tắc response và symbol/bằng chứng dùng để lập fixture. Runner lưu cả response nguyên bản, response chuẩn hóa và byte response dạng hex.

## Tạo lại disassembly

```powershell
$env:PYTHONPATH = (Resolve-Path '..\.recovery-tools\python')
python .\RecoveredDevice\tools\disassemble_command_groups.py `
  .\RecoveredDevice\packages\Private_KidsAutov3_24.12.22~1-1+rootful_FakeInfoOptimized\rootfs\usr\bin\kidsdaemon `
  .\RecoveredDevice\disassembly
```

