# Định dạng dữ liệu và cấu hình

## Phạm vi lưu trữ

Ứng dụng dùng ba vùng dữ liệu:

- Thư mục chạy: cấu hình chung, tài nguyên và dữ liệu mẫu.
- Thư mục theo serial thiết bị: danh sách ứng dụng và thiết lập riêng.
- `C:\AutoleadManager`: dữ liệu quản lý nhiều thiết bị và danh sách chia sẻ.

## INI

Các tệp chính gồm `autolead.ini`, `setting.ini`, `proxy.ini`, `rrs.ini` và `device.ini`. Chúng được đọc bằng INIFileParser hoặc API settings.

Nhóm khóa chính:

- `Autolead`: lưu IP vào nhận xét, dùng bản lưu, giới hạn runtime, tỉ lệ tạo bản lưu, tọa độ UI và tham số URL.
- `Setting`: quốc gia, ngôn ngữ, vùng, múi giờ, nhà mạng, vị trí và loại thiết bị.
- `RRS`: lựa chọn ngẫu nhiên, vòng lặp, thời gian chờ và kịch bản.
- `Proxy`: loại kết nối và quốc gia.

## JSON

- `Config.cfg`: object `ConfigData` gồm `team`, `sshServer`, `smartLinkServer`.
- `scriptsAL.txt`, `scriptsRRS.txt`: JSON array của `ScriptEntity`.
- Mỗi `ScriptEntity` có mã ứng dụng, tên ứng dụng, dictionary tên-kịch bản, chỉ mục và khóa đang chọn.
- Danh sách workflow dùng các trường của `offerItem`: tên, URL, app ID, app name, delay, range và trạng thái bật.
- Phản hồi thiết bị có thể chứa JSON `AuthoriseDevice`, `DeviceGeneral` hoặc các model trạng thái.

## DAT/TXT

DAT và TXT không dùng một schema duy nhất. Các delimiter quan sát được:

| Delimiter | Công dụng |
|---|---|
| `|` | Trường trong một dòng, danh sách app, carrier và proxy |
| `||` | Payload bản lưu và metadata |
| `;` | Danh sách ứng dụng hoặc kết thúc phản hồi TCP UTF-8 |
| `$$` | Nhóm dữ liệu thư mục bảo lưu |
| `{=}` | Tách tên ứng dụng và danh sách đường dẫn |
| `<>` | Gắn ghi chú trạng thái vào comment |

## Bản lưu trạng thái

Model `backup` chứa:

- `filename`
- `appList`
- `comment`
- `country`
- `runtime`
- `timecreate`
- `timemod`

Payload lệnh thường có dạng:

```text
Backup=<app-list>||<filename>||<comment>||<time-mod>||<runtime>{|}
```

## Tệp dữ liệu kịch bản

Kịch bản đọc tệp dưới `TextFile` theo hai cách:

- Danh sách dòng tự do: chọn một dòng hoặc lấy tuần tự.
- Bảng phân tách bằng `|`: dòng đầu là tên cột, các dòng sau là record. `getdata` và `getdatarandom` đưa record vào `listDataCSV`; `senddata`, `senddata2` lấy giá trị theo tên cột.

Một số biến dòng được lưu dưới tên `line_1`, `line_2`, ... để lệnh `sendline` dùng lại.

## Tài nguyên nhúng

RESX chứa:

- Ảnh, icon và tài nguyên form.
- Danh sách nhà mạng.
- Mã quốc gia và ngôn ngữ.
- Dòng máy và độ phân giải.
- Múi giờ.
- Tên, họ, miền email và gợi ý câu lệnh script.

## Khuyến nghị khi tái cấu trúc

- Định nghĩa DTO và JSON Schema cho từng tệp.
- Gắn version vào cấu hình và payload.
- Chuẩn hóa encoding UTF-8 cho tệp văn bản.
- Thay delimiter tự do bằng JSON cho dữ liệu nhiều trường.
- Không ghi thông tin xác thực trực tiếp vào log hoặc tệp dùng chung.

