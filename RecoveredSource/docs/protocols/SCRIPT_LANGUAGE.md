# Ngôn ngữ kịch bản

## Parser

Mỗi lệnh thường nằm trên một dòng:

```text
command(arg1,arg2,...)
```

Gán kết quả vào biến:

```text
variable=command(arg1,arg2)
```

`excuteEachScript` dùng regex lấy phần trước dấu `(` làm prefix và nội dung trong ngoặc làm tham số. Tham số được tách bằng dấu phẩy, vì vậy chuỗi chứa dấu phẩy không có cơ chế escape tổng quát.

`excuteScript` bỏ `\r`, tách theo `\n`, xử lý partial script rồi chạy tuần tự. Runtime giữ biến trong `List<textvar>` và dữ liệu bảng trong `List<DataCSV>`.

## Điều khiển cơ bản

| Prefix | Cú pháp điển hình | Chức năng |
|---|---|---|
| `touch` | `touch(x,y)` | Chạm tại tọa độ |
| `touchrandom` | `touchrandom(x1,y1,x2,y2,duration,speed)` | Chạm ngẫu nhiên trong vùng |
| `touchrandom4` | `touchrandom4(x1,y1,...,x4,y4,duration,speed)` | Chọn một trong bốn điểm |
| `swipe` | `swipe(x1,y1,x2,y2,time[,time2])` | Vuốt theo tọa độ |
| `send` | `send('text')` | Gửi text hoặc phím đặc biệt |
| `send2` | `send2('text')` | Gửi text theo kênh Unicode thay thế |
| `sendfull` | `sendfull('text')` | Gửi toàn bộ text |
| `wait` | `wait(seconds)` | Chờ cố định |
| `waitrandom` | `waitrandom(min,max)` | Chờ ngẫu nhiên |
| `rd` | `rd(command1(),command2())` | Chọn ngẫu nhiên một lệnh con |
| `stop` | `stop()` | Dừng ngữ cảnh script |

Các phím như `{HOME}`, `{ENTER}` và `{TAB}` được truyền qua `send`.

## Ứng dụng và URL

| Prefix | Chức năng |
|---|---|
| `open` | Mở app theo bundle ID |
| `close` | Đóng app hoặc toàn bộ app |
| `openurl` | Mở URL |
| `install` | Cài app theo bundle ID |
| `uninstall` | Gỡ app |
| `wipeapp` | Đưa dữ liệu app được chọn về trạng thái ban đầu |
| `backupapp` | Tạo bản lưu cho app |
| `checksaverrs` | Kiểm tra trạng thái lưu |
| `savecomment` | Cập nhật comment bản lưu |
| `noloadurl` | Bỏ qua bước mở URL trong workflow hiện tại |
| `respring` | Làm mới giao diện hệ thống thiết bị |

## Dữ liệu ngẫu nhiên và biến

| Prefix | Chức năng |
|---|---|
| `randomtext` | Chuỗi chữ với độ dài min/max |
| `randomnumber` | Chuỗi số với độ dài min/max |
| `randomfirstname`, `randomfirstname2` | Chọn tên từ catalog |
| `randomlastname` | Chọn họ từ catalog |
| `randomemail` | Tạo địa chỉ email và lưu `currentEmail` |
| `randomemail2` | Gửi lại `currentEmail` |
| `randomemaildomain` | Chọn domain từ catalog |
| `sendzipcode` | Gửi zipcode từ hồ sơ khu vực |
| `sendvar`, `sendvar2` | Gửi giá trị biến đã gán |
| `randomscript` | Chọn partial script |

Ví dụ:

```text
a=randomtext(5,10)
wait(1)
sendvar(a)
```

## Tệp văn bản và record

| Prefix | Chức năng |
|---|---|
| `randomfromfile` | Chọn một dòng ngẫu nhiên |
| `randomfromfiledel` | Chọn và xóa dòng |
| `randomfromfiledel2` | Biến thể gửi text qua kênh thứ hai |
| `randomfromfilesave` | Chọn dòng và lưu vào tệp đích |
| `mailfromfile`, `mailfromfile2` | Lấy trường dữ liệu thư từ tệp |
| `passfromfile`, `passfromfile2` | Lấy trường đi kèm từ tệp |
| `getdata` | Lấy record tuần tự từ bảng `|` |
| `getdatarandom` | Lấy record ngẫu nhiên |
| `getlinerandom` | Tách dòng thành `line_1...line_n` |
| `getlinerandomdel` | Tách và xóa dòng nguồn |
| `sendline` | Gửi `line_n` |
| `senddata`, `senddata2` | Gửi field theo tên cột |
| `sendtext`, `sendtext2` | Gửi text lấy từ runtime data |

Với bảng, dòng đầu là header và delimiter là `|`.

## Media và script ngoài

| Prefix | Chức năng |
|---|---|
| `upphoto` | Upload ảnh cụ thể |
| `upphotorandom` | Chọn ảnh ngẫu nhiên |
| `upphotorandomdel` | Chọn ảnh rồi loại khỏi nguồn |
| `upmedia` | Upload media cụ thể |
| `upmediarandom` | Chọn media ngẫu nhiên |
| `upmediarandomdel` | Chọn media rồi loại khỏi nguồn |
| `runlua` | Upload/chạy tệp Lua |
| `runts` | Chạy script qua HTTP service cục bộ |

## Network

| Prefix | Chức năng |
|---|---|
| `enableproxy` | Bật profile network hiện có |
| `disableproxy` | Tắt profile network |
| `changeproxy` | Áp dụng profile từ tham số |

## Gửi lệnh trực tiếp

- `sendcommand('...')`: thêm delimiter `{|}` qua `command.sendcommand`.
- `sendcommand2('...')`: gửi chuỗi thô qua `command.sendcommand2`.

## Dữ liệu xác nhận và phiên thư

Runtime có các prefix sau để làm việc với adapter dịch vụ bên ngoài:

- Khởi tạo phiên số: `simcode_getnumber`, `otpsim_getnumber`, `simthue_getnumber`, `rentcode_getnumber`, `thuecode_getnumber`, `codeyahoo_getnumber`, `cloudotp_getnumber`.
- Đọc mã theo phiên: `simcode_getotp`, `simcode_getotpnumber`, `otpsim_getotp`, `otpsim_getotpnumber`, `simthue_getotpnumber`, `rentcode_getotpnumber`, `thuecode_getotpnumber`, `codeyahoo_getotpnumber`, `cloudotp_getotpnumber`.
- Hộp thư: `stepn_getmail`, `stepn_getmail2`, `stepn_getmailcode`, `stepn_getmailcode2`, `stepn_getactivecode`.
- Luồng tài khoản: `stepn_open`, `stepn_signup`, `stepn_setpassword`, `stepn_link2fa`, `loginid`, `loginidfromfile`, `loginidfromfiledel`, `logoutid`.
- Sinh/gửi mã thời gian: `send2fa`, `sendtext2fa`.

Các adapter lưu session ID vào field của form, polling endpoint đến khi có dữ liệu hoặc timeout, rồi đưa kết quả vào biến/script tiếp theo.

## Web helper

`smartsafaritouchtext` gửi text mô tả đối tượng tới service thiết bị và chờ tối đa khoảng 10 giây. Những thao tác web khác được truy cập qua `sendcommand` hoặc các phương thức trong `command`: `smarttouch`, `SmartSwipe`, `smartsafaritouch`, `safarisearch`, `safarigoto`, `GetWebObject`, `GetObjectSize`, `GetObjectLocation`, `ScrollObjectToView`, `JSClick`, `RunJS`.

## Timeout

- Touch/send thông thường: khoảng 5 giây.
- Smart text interaction: khoảng 10 giây.
- Network/API: tùy provider, thường polling theo giây.
- `wait` và `waitrandom`: do script chỉ định.

## Giới hạn parser

- Regex không xử lý tốt ngoặc lồng sâu.
- Không có escape chuẩn cho dấu phẩy trong tham số.
- Lệnh không hợp lệ thường bị bỏ qua do `catch` rỗng.
- Không có kiểu dữ liệu rõ ràng; mọi tham số khởi đầu là chuỗi.
- Biến cùng tên có thể tồn tại nhiều lần; nhiều chỗ lấy mục cuối.

## Hướng triển khai parser tương thích

1. Giữ parser hiện tại làm chế độ legacy.
2. Viết tokenizer hỗ trợ quote, escape, dấu phẩy và ngoặc.
3. Tạo registry `prefix -> handler` thay cho switch lớn.
4. Chuẩn hóa `ScriptResult`, timeout và cancellation.
5. Thêm test cho đủ 97 prefix đã trích từ `executeSingleScript`.

