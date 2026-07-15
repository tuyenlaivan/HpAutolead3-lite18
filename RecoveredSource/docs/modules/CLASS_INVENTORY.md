# Danh mục lớp và model

## Điểm vào và giao diện

- `Program`: entry point.
- `Form1Reg`: form chính được khởi chạy.
- `Form1`: implementation form tương tự còn trong assembly.
- `OfferOption`: cửa sổ sửa workflow.
- `InputDialog`: hộp nhập liệu.
- `DownloadProgress`: hiển thị tiến trình tải.
- `CaptchaCheck`: cửa sổ xác nhận hình ảnh.
- `AutoClosingMessageBox`: thông báo tự đóng.
- `MyVncControl`: control VNC tùy chỉnh.
- `ListViewItem1`, `LV_ITEM`, `ListViewColumnSorter`: hỗ trợ list view.

## Giao tiếp thiết bị

- `DeviceCommunicator`: TCP UTF-16LE.
- `SocketManager`: TCP UTF-8 phụ trợ.
- `UDPClient`, `UDPSocketConnectCallback`, `UDPSocketDisconnectCallback`: UDP.
- `StateObject`: buffer nhận TCP.
- `IDeviceConnectDelegate`: callback kết nối.
- `Command`, `command`: hằng và request builder.
- `commandResult`: trạng thái phản hồi.
- `SSHConnector`: placeholder không có implementation.

## SSH và network

- `ssh`, `sshcommand`: model và orchestration SSH/Bitvise.
- `SshChecker`, `Reader`: kiểm tra SSH qua port forwarding.
- `NetworkHelper`: IP/country/location helper.
- `TinsoftProxy`, `Tinsoftsv`, `ProxyTinsoft`, `LocationTinsoft`: adapter/model Tinsoft.
- `ResponseMicro`, `MicroleavesInfo`, `LuminatiPort`: adapter/model network provider.
- `Vip72`, `Vip72Chung`, `InterfaceVip72`, `vipaccount`: adapter và account model.

## Workflow, script và trạng thái

- `offerItem`: workflow item.
- `Script`, `ScriptEntity`: script model.
- `textvar`: biến script.
- `DataCSV`: field/value của record.
- `RunData`: catalog runtime.
- `backup`: metadata bản lưu.
- `EnumRunningSTT`: trạng thái tác vụ chính.
- `ThreadManager`: registry thread.
- `AppInstallState`: trạng thái cài app.

## Ứng dụng và thiết bị

- `app`, `appDetail`, `appInfo`: model ứng dụng.
- `deviceInfo`, `DeviceGeneral`, `DataDevice`, `OldDevice`: thông tin thiết bị.
- `DeviceFake`, `iDevice`: hồ sơ môi trường.
- `DeviceScreen`, `deviceScreens`: catalog màn hình.
- `Carrier`: nhà mạng.
- `countrycode`, `countrycodeiOS`, `languagecode`, `geo`, `ipData`: khu vực.
- `generateDeviceID`: helper mã phiên.
- `IDFABackup`: model bản lưu định danh.
- `AuthoriseDevice`: response thông tin thiết bị.

## HTTP, phiên và cookie

- `RequestsClient`: REST POST client có retry, cookie và proxy.
- `SessionHeaders`, `SessionParams`: tham số/header phiên.
- `CookieData`, `CookieExtractor`: model và parser cookie.
- `ParamsUtils`: helper query/body.
- `SiteData`: model site.
- `GiftCardInfo`: model thông tin xử lý số dư.
- `Withdraw`: các workflow HTTP của tab tài khoản.

## Hộp thư và mã xác nhận

- `Api1SecMail`, `Api1SecMailReadMessage`: DTO REST.
- `ApiDropmail`, `SessionDropmail`, `AddressesDropmail`, `Dropmail`: DTO GraphQL.

## Cấu hình và cập nhật

- `ConfigData`, `DataConfig`: cấu hình JSON.
- `Properties.Settings`, `Properties.Resources`: settings và tài nguyên.
- `UpdateHelpter`, `Update`, `UpdateStatus`, `Status`: cập nhật.
- `PutData`, `Rootobject`, `Parsedresult`: DTO phản hồi tổng quát.

## Mã hóa và tiện ích

- `EncryptHelper`: helper mã hóa.
- `BlowFish`: cipher implementation.
- `RNCryptor.Cryptor`, `Encryptor`, `Decryptor`, `Schema`, `Options` và các enum liên quan: payload encryption.
- `Utils`: random, country, lookup ứng dụng và helper chung.
- `ExtensionMethods`: deep clone bằng BinaryFormatter.

## Win32 interop

- `NMHDR`, `NMITEMACTIVATE`, `POINT`: struct UI native.
- `Win32AllocationTypes`, `Win32MemoryProtection`, `Win32ProcessAccessType`: enum thao tác process/memory.

Các anonymous type và class compiler-generated không được liệt kê vì chúng là sản phẩm của compiler, không phải mô-đun nghiệp vụ độc lập.

