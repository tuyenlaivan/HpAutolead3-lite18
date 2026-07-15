# Giao thức TCP điều khiển chính

## Transport

- TCP IPv4.
- Cổng mặc định: `2702` trong `Form1Reg`.
- Một số nhánh cũ của `Form1` còn giá trị `2021` và `6868`; entry point hiện dùng `Form1Reg`.
- Connect bất đồng bộ, không có TLS ở lớp socket.

## Request framing

Request được mã hóa `Encoding.Unicode`, tức UTF-16LE trên Windows.

```text
<CommandName>=<Payload>{|}
```

Một số lệnh không có payload vẫn gửi `=1`, `=` hoặc một giá trị đánh dấu. `sendcommand2` có thể gửi chuỗi thô mà không tự thêm delimiter.

Ví dụ cấu trúc:

```text
touch=<x> <y>{|}
swipe=<x1> <y1> <x2> <y2> <seconds>{|}
open=<bundle-id>{|}
Backup=<apps>||<filename>||<comment>||<time>||<runtime>{|}
```

## Response framing

`DeviceCommunicator` nhận từng block 256 byte, giải mã UTF-16LE và nối vào `StringBuilder`. Một message hoàn tất khi text kết thúc bằng:

```text
{[|]}
```

Một lần receive có thể chứa nhiều message. Mỗi message có dạng:

```text
<ResponseName>=<Result>{[|]}
```

`onCommand` tách tại dấu `=` đầu tiên rồi dispatch tên response không phân biệt hoa thường.

## Response names đã xử lý

`getsubfolder`, `getallprotectdata`, `removeprotectdata`, `getapp-front`, `setproxy`, `setproxysc`, `setproxy2`, `backup`, `checkrestore`, `checkbackup`, `savecommnet`, `getinfo`, `authorisedevice`, `checkversion`, `version`, `openurl1`, `openurl`, `checkip`, `uninstallapp`, `installapp`, `backupfull`, `applist`, `backuplist`, `backuppackage`, `spdownloadapp`, `fakedeviceinfo`, `fakedeviceinfoidfa`, `changenewinfo`, `changeoldinfo`, `hpdeviceinfo`, `sendtext`, `touch`, `addprotectdata`, `proxy`, `ipaddress`, `proxyinfo`, `checkwipe`, `wipeapp`, `swipe`, `open`, `spgetsignature`, `spgetactiveurl`, `spgetactiveurl1`, `getactiveurl`, `restore`, `restoreapp`, `wipe`, `randomtouch`, `spsendimg`, `idfa`, `changedevice`, `resetmousesupport`, `setudid`, `clipboard`, `error`.

## Giá trị kết quả phổ biến

- `done`: hoàn tất.
- `true` / `false`: trạng thái boolean.
- `notfound`: không tìm thấy app hoặc cấu hình.
- JSON: thông tin thiết bị.
- Chuỗi phân tách `;`, `|`, `||`, `$$` hoặc `{=}` tùy nghiệp vụ.

## Nhóm request trong `command`

### Kết nối và thông tin

`AuthoriseDevice`, `getinfo`, `getversion`, `checkVersion`, `GetIDFA`, `SetIDFA`, `GetIPAddress`, `GetIPAddressLink`, `getfront`, `GetActiveUrl`, `GetClipboard`.

### Tương tác

`touch`, `touch_luna`, `LongTouch`, `swipe`, `SwipeFast`, `randomtouch`, `mousedown`, `mouseup`, `movemouse`, `send`, `send2`, `SendFull`, `ALICheckCode`, `ALICheckId`.

### Ứng dụng

`getapp`, `open`, `close`, `InstallApp`, `UninstallApp`, `CleanIPA`, `WipeApp`, `WipeFull`.

### Trạng thái và tệp

`Backup`, `Restore`, `GetBackupList`, `DeleteBackupList`, `SaveComment`, `GetSubFolder`, `GetAllProtectData`, `GetProtectData`, `AddProtectData`, `RemoveProtectData`.

### Network

`SetProxy`, `SetProxySC`, `SetProxy2`, `DisableProxy`, `DisableProxySC`, `GetProxyInfo`, `setsocks`, `setIPv4`, `setproperty`, `SetReferer`.

### Hồ sơ môi trường

`FakeDeviceInfo`, `FakeTimezone`, `FakeCarrier`, `FakeScreen`, `FakeDeviceName`, `FakeLocation`, `FakeRegion`, `FakeLanguage`, `FakeLanIP`, `FakeBatteryPercent`.

### Web object và script

`script`, `smarttouch`, `SmartSwipe`, `smartsafaritouch`, `GetWebObject`, `GetObjectSize`, `GetObjectLocation`, `ScrollObjectToView`, `JSClick`, `RunJS`.

## Giới hạn thiết kế

- Không có request ID.
- Không có độ dài frame; delimiter có thể xuất hiện trong payload nếu không escape.
- Hai delimiter request/response khác nhau.
- Buffer receive nhỏ và decoder UTF-16 chạy theo từng block; ký tự có thể bị chia giữa hai lần receive.
- Callback đặt kết quả vào field dùng chung, nên các request cùng loại không nên chạy đồng thời.

