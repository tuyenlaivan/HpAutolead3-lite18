# Kiểm thử với thiết bị thật

Workspace chưa có địa chỉ thiết bị kiểm thử, vì vậy chưa tạo capture thực tế. Hai runner đã sẵn sàng và mặc định chỉ dùng nhóm đọc dữ liệu.

## TCP

```powershell
Push-Location .\RecoveredDevice\tests
python .\live_contract.py `
  --host <device-ip> `
  --fixtures .\fixtures\tcp\read_only.json `
  --output ..\reports\live\tcp-read-only.json
Pop-Location
```

Với fixture tương tác/ứng dụng, cần thêm `--enable-active` để tránh chạy nhầm nhóm có thay đổi trạng thái:

```powershell
python .\live_contract.py --host <device-ip> `
  --fixtures .\fixtures\tcp\interaction.json `
  --enable-active `
  --output ..\reports\live\tcp-interaction.json
```

## HTTP

```powershell
Push-Location .\RecoveredDevice\tests
python .\live_http_contract.py `
  --host <device-ip> `
  --output ..\reports\live\http-read-only.json
Pop-Location
```

HTTP runner chỉ đọc `/runningScripts`, `/files` và `/status`. Capture lưu status code, content type, body, body chuẩn hóa và byte hex.

## Chuẩn hóa kết quả

- JSON được parse thành object để loại khác biệt thứ tự key.
- Xuống dòng được đổi về `\n`.
- UUID trong text được thay bằng `<UUID>` ở trường chuẩn hóa; raw response vẫn được giữ.
- TCP kiểm tra response name phải khớp command không phân biệt hoa/thường.
- Mỗi báo cáo có thời điểm UTC, target, fixture và trạng thái từng case.

