# Ma trận handler TCP

Tài liệu này phân biệt rõ “đã có handler” với “đã khớp response thực”. Một handler qua IPC chỉ hoàn tất tuyến truyền; kết quả cuối vẫn phụ thuộc đầu nhận phía giao diện.

## Tổng quan định lượng (rà tự động 2026-07-16)

Rà bằng script `tools/audit_handler_coverage.py`: trích tên lệnh wire mà mỗi lời gọi `GetBytes` trong
`RecoveredSource/AutoLead/Command.cs` (class `command`, kênh TCP 2702) gửi đi, rồi đối chiếu với
dispatcher trong `kidsauto_MainController.m`. Script đọc trực tiếp từ source nên **tự cập nhật khi
thêm handler**; kết quả đầy đủ (máy đọc) ở `reports/handler_coverage.json`.

| Nhóm | Số lệnh |
|---|---|
| Lệnh main-channel trong `Command.cs` | **145** |
| iOS xử lý cục bộ (`deviceInfoJSON`, filesystem, IDFA, clipboard, proxy...) | **11** |
| iOS chuyển qua IPC (`isInteractionCommand`) | **13** |
| **Trả `not_implemented`** | **121** |

Nghĩa là hiện iOS phủ **24/145 (~17%)** lệnh. Các hằng `getStatus`, `killSettings`,
`checkItunesLogin`... thuộc class `Command` (kênh phụ UTF-8 qua `SocketManager`), KHÔNG phải TCP 2702
— đã loại khỏi ma trận. Hầu hết 118 lệnh `not_implemented` không có trong `responseNameForCommand`,
nên controller trả về đúng tên gốc kèm giá trị `not_implemented`.

Chạy lại bất cứ lúc nào:

```powershell
python .\RecoveredDevice\tools\audit_handler_coverage.py            # bảng + danh sách
python .\RecoveredDevice\tools\audit_handler_coverage.py --json     # máy đọc
```

## Đã xử lý cục bộ

| Lệnh | Response | Nguồn dữ liệu | Mức xác nhận |
|---|---|---|---|
| `AuthoriseDevice`, `getinfo` | cùng tên lệnh | `UIDevice`, `sysctl` | Schema đã có fixture; giá trị thực chờ capture |
| `VerifyAccount` | cùng tên lệnh | giá trị tham chiếu | Chờ capture cho nhánh không thành công |
| `getversion` | `version` | phiên bản package | Alias đã đối chiếu |
| `GetIDFA` | `IDFA` | `AdSupport` | Alias đã đối chiếu |
| `GetClipboard` | `clipboard` | `UIPasteboard` | Alias đã đối chiếu |
| `GetProxyInfo` | `ProxyInfo` | proxy plist | Định dạng `host:port:state` đã phục dựng |
| `GetIPAddress` | `IPAddress` | interface IPv4 | Hiện dùng địa chỉ nội bộ; nguồn ngoài chờ capture |
| `GetSubFolder` | cùng tên lệnh | filesystem | Đã có serializer danh sách |
| `GetAllProtectData` | cùng tên lệnh | filesystem | Đã có serializer tham chiếu |
| `getapp` | `getapp-front`/`Applist` | IPC, có fallback | Alias đã đối chiếu; dữ liệu đầy đủ chờ IPC |

## Đã có tuyến IPC

Các lệnh dưới đây được nhận và đóng gói qua `KAIPCBridge`. Controller chỉ trả kết quả mà đầu nhận IPC cung cấp:

- tương tác: `touch`, `LongTouch`, `swipe`, `SwipeFast`, `randomtouch`, `send`, `SendFull`, `mousedown`, `mouseup`, `movemouse`;
- ứng dụng cơ bản: `open`, `close`, `OpenUrl`.

Fixture hiện có cho `touch`, `swipe`, `send`, `getapp-front` và `Applist`. Các fixture tương tác yêu cầu bật chủ động khi chạy live runner.

## Đã xác định symbol nhưng còn cần thân xử lý/response mẫu

- ứng dụng: `InstallApp`, `UninstallApp`, `CleanIPA`;
- tệp và phiên: `Backup`, `Restore`, `Kids_Restore`, `GetBackupList`, `DeleteBackupList`, `GetProtectData`, `AddProtectData`, `RemoveProtectData`;
- hồ sơ thiết bị: `FakeDeviceInfo`, `FakeOldDeviceInfo`, `FakeTimezone`, `FakeCarrier`, `FakeLocation`, `FakeRegion`, `FakeLanguage`, `FakeLanIP`, `FakeBatteryPercent`;
- web/script: `smarttouch`, `SmartSwipe`, `GetWebObject`, `GetObjectSize`, `GetObjectLocation`, `ScrollObjectToView`, `JSClick`, `RunJS`;
- kho phiên: `ConfigServerData`, `isRRSValidOnServer`, `UploadAllRRSToServer`, `RemoveAllRRSFiles`;
- kết nối mở rộng: `DisableProxySC`, `SetProxySC`, `DisableProxy`, `GetVPNList`, `SwitchVPN`.

Với các lệnh này, mã máy và symbol cho biết điểm vào nhưng chưa đủ để khẳng định schema response ở mọi nhánh. Controller giữ `not_implemented` cho lệnh chưa có tuyến rõ ràng, tránh tạo response giả trông như đã hoàn tất.

## Cụm chính trong 118 lệnh `not_implemented`

Nhóm theo chức năng để dễ ưu tiên (không đầy đủ — danh sách chuẩn ở `reports/handler_coverage.json`).
Các lệnh này `Command.cs` gửi qua TCP 2702 nhưng `kidsauto_MainController.m` chưa nhận diện (rơi vào
nhánh `else → not_implemented`). Cần thêm handler hoặc tuyến IPC, kèm fixture response mẫu.

- **Tương tác nâng cao / smart-touch (15):** `touch_luna`, `touchbydomain`, `touchtohidetext`, `touchtotext`, `swipefrompoint`, `smartsafaritouch`, `smartsafaritouchtext`, `smarttouchbutton`, `smartswipeshort`, `searchkeyb`, `searchkeyd`, `searchkeygg`, `searchkeyy`, `loadmore`, `selectdomain`.
- **Safari / web / script (5):** `safarigoto`, `safarisearch`, `safaritools`, `getandrestoresafaricookies`, `script`.
- **Hồ sơ giả / thiết bị (11):** `fake4g`, `fakedevicename`, `fakeidfaios14`, `fakescreen`, `faketype`, `fakeversion`, `randominfo`, `changebrightness`, `changenewinfo`, `changeoldinfo`, `hpdeviceinfo`.
- **IDFA / chữ ký / tài khoản (7):** `setidfa`, `checkdeleteidfa`, `getsignature`, `appleid`, `applyappleaccount`, `alicheckcode`, `alicheckid`.
- **Proxy / mạng / thời gian (11):** `setproxy`, `setproxy2`, `setproxyhttp`, `setreferer`, `setsocks`, `setipv4`, `settime`, `allwaycheckip`, `checkip`, `checkduplicateip`, `getipaddresslink`.
- **Backup / restore / wipe — biến thể kids/luna (9):** `backupapp_kids`, `backupapplite_kids`, `checkbackup`, `savecomment`, `wipeapp`, `wipeapp_luna`, `wipefull`, `wipefull_kids`, `luna_wipe`.
- **User-Agent tùy biến (2):** `applyfakecustomuseragent`, `setcustomuseragent`.
- **Điều khiển script / chuột / log:** `pausescript`, `rdtouchpause`, `rdtouchresume`, `rdtouchstop`, `resetmousesupport`, `enablemouse`, `savelogs`, `inputtextfromcb`, `getscreen`, `getscrollbarpos`, `setproperty`.
- **Trạng thái / truy vấn:** `checkwipe`, `checkrestore`, `getactiveurl`, `getallfakeinfo`, `getallproxyfromdevice`, `getappleaccount`, `getandsavenewsafaricookies`, `fakerandominfo`, `bypasscaptcha`.
- **Phiên / khác:** `resping`, `uploadolddevice`, `checkversion`, `send2`.

## Điều kiện đóng các khoảng trống

1. Chạy fixture read-only trên thiết bị mẫu và lưu response nguyên bản.
2. Bổ sung fixture cho nhánh lỗi, timeout và input biên.
3. Cài package thử nghiệm, thu log của cả daemon và đầu nhận IPC.
4. So sánh response name, payload, delimiter và thời điểm phản hồi.
5. Chỉ chuyển trạng thái sang “đã khớp” khi tất cả nhánh đã quan sát đều đạt.
