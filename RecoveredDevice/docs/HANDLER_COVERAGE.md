# Ma trận handler TCP

Tài liệu này phân biệt rõ “đã có handler” với “đã khớp response thực”. Một handler qua IPC chỉ hoàn tất tuyến truyền; kết quả cuối vẫn phụ thuộc đầu nhận phía giao diện.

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

## Điều kiện đóng các khoảng trống

1. Chạy fixture read-only trên thiết bị mẫu và lưu response nguyên bản.
2. Bổ sung fixture cho nhánh lỗi, timeout và input biên.
3. Cài package thử nghiệm, thu log của cả daemon và đầu nhận IPC.
4. So sánh response name, payload, delimiter và thời điểm phản hồi.
5. Chỉ chuyển trạng thái sang “đã khớp” khi tất cả nhánh đã quan sát đều đạt.
