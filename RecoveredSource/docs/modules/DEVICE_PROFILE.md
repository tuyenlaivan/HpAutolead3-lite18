# Mô-đun hồ sơ thiết bị

## Model

- `DeviceGeneral`: thông tin tổng hợp của thiết bị.
- `deviceInfo`: serial, model, version và thông tin kết nối.
- `DeviceFake`: model hồ sơ môi trường.
- `iDevice`: sinh/chọn country, carrier, screen, timezone và user-agent.
- `DeviceScreen`, `deviceScreens`: kích thước, tỉ lệ và model.
- `Carrier`, `countrycode`, `countrycodeiOS`, `languagecode`: dữ liệu khu vực.
- `OldDevice`, `IDFABackup`, `DataDevice`: dữ liệu phiên và bản lưu liên quan.

## Nguồn dữ liệu

`RunData.loadAllData` đọc tài nguyên nhúng và file ngoài:

- Carrier list trong RESX.
- `countrycode.dat`.
- Country/language mapping trong RESX.
- Device screen catalog trong RESX.
- Timezone, firstname, lastname, email domain và script command trong RESX.

## Chọn hồ sơ

UI có thể chọn loại điện thoại/máy tính bảng, khoảng phiên bản hệ thống, country, language, region, timezone, carrier, location và screen. `iDevice.randomdevice`, `setCountryByIP` và `setRandomCountry` tạo object hoàn chỉnh.

## Gửi tới thiết bị

`command` có các request riêng hoặc payload tổng hợp cho device info, carrier, timezone, region, language, screen, device name, location, local IP, battery, user-agent và network profile. Response được lưu vào `commandResult.deviceInfo` hoặc các field chuyên biệt.

## Nhận diện phiên

`generateDeviceID` và `iDevice.generateAliDeviceID` tạo một chuỗi Base64 gồm timestamp, byte ngẫu nhiên và checksum/HMAC. Các helper khác sinh UUID hoặc chuỗi định dạng theo model dữ liệu.

## Khuyến nghị

- Tách `DeviceProfile` thành DTO có version.
- Dùng `RandomNumberGenerator` khi cần dữ liệu ngẫu nhiên ổn định chất lượng.
- Chuẩn hóa tên trường `latitude`, `longitude`, `height` và mã quốc gia.
- Đưa catalog ra JSON có schema và test validation.

