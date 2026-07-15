# Bộ kiểm thử đối chiếu TCP/HTTP

## Chạy toàn bộ

Từ thư mục gốc dự án:

```powershell
powershell -ExecutionPolicy Bypass -File .\RecoveredDevice\tests\run_tests.ps1
```

Hiện có 20 test, chỉ dùng thư viện chuẩn Python ở lớp runner. Lần chạy gần nhất: 20/20 đạt.

## TCP

Các test kiểm tra:

1. Hai delimiter tồn tại ở cả phía Windows và device binary.
2. 25 lệnh lõi tồn tại ở cả `Command.cs` và `kidsdaemon`.
3. Request được mã hóa đúng UTF-16LE.
4. Decoder ghép được frame bị phân mảnh ở byte lẻ và nhiều response nối tiếp.
5. Mock TCP server nhận request, tách payload và trả response theo đúng contract.

## HTTP

Các test kiểm tra:

1. Tám route/địa chỉ cổng xuất hiện trong `Form1Reg.cs`.
2. Dịch vụ script cổng 8080: query `path`, kết quả `success`, `[]` và file marker.
3. Dịch vụ Lua cổng 50005: POST JSON rồi GET run/status.
4. Dịch vụ upload cổng 60: multipart field `path` và `files[]`.
5. Quét tĩnh xác nhận các package đầu vào chưa có chuỗi implementation của các route HTTP này.
6. Kiểm tra source tương thích có khai báo đủ cổng HTTP và RFB.

## Stress và package

- Kết nối lại 20 lần liên tiếp.
- Fragment request từng byte.
- Payload 1 MiB.
- 40 lượt qua 8 client song song.
- Kiểm tra source/layout/plist của skeleton Objective-C.
- Kiểm tra alias response giữa fixture, phía Windows và controller Objective-C.
- Kiểm tra builder tạo đúng ba member chuẩn của package `.deb`.
- Biên dịch thật bằng Theos/iPhoneOS SDK và xác nhận binary Mach-O ARM64 trong package.

## Thiết bị thật

Xem `LIVE_VALIDATION.md` để chạy fixture TCP và HTTP qua địa chỉ thiết bị rồi lưu response chuẩn hóa.

## Khi có package HTTP bổ sung

Đặt package vào `Add_Soucre`, chạy lại công cụ tách và phân tích, sau đó đổi test `test_package_set_has_no_matching_http_service_evidence` thành kiểm tra dương: executable nào chứa route, cổng nào được bind và schema response nào xuất hiện. Tiếp theo bổ sung fixture lấy từ response thực tế để so sánh byte-for-byte.
