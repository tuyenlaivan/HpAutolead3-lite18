# Mô-đun hạ tầng dùng chung

## ThreadManager

Singleton giữ dictionary tên thread và delegate. Có thao tác start/resume, stop, suspend và dừng tất cả. Tên thread chính được liệt kê trong tài liệu kiến trúc.

Implementation hiện dùng `Thread.Abort`, `Suspend` và `Resume`. Nếu tái cấu trúc, nên thay bằng `Task`, `CancellationToken`, `SemaphoreSlim` và event bất đồng bộ.

## Cấu hình

- `DataConfig`: đọc `Config.cfg` thành `ConfigData`.
- `Properties.Settings`: application/user settings.
- INIFileParser: các file thiết lập theo chức năng.
- `RunData`: catalog dùng chung được nạp một lần.

## Mã hóa và checksum

- `RNCryptor`: encrypt/decrypt payload theo password.
- `BlowFish`: implementation cipher đi kèm.
- `EncryptHelper`: helper mã hóa chuỗi.
- SHA-1/MD5/HMAC được dùng cho checksum, header hoặc mã phiên.
- `ComputeTotp`: tạo mã sáu chữ số theo HMAC-SHA1 và time-step 30 giây.

## Nén và plist

- DotNetZip/SevenZip cho gói dữ liệu và bản lưu.
- Claunia.PropertyList đọc/ghi plist.

## Hình ảnh

Assembly tham chiếu AForge và Tesseract trong thư mục runtime. Form có cửa sổ `CaptchaCheck`, ảnh chụp và dữ liệu `tessdata` để hỗ trợ bước xác nhận hình ảnh.

## Cập nhật

`UpdateHelpter` kiểm tra phiên bản, tải file, nhận progress và xử lý hoàn tất. Endpoint và quy tắc thay thế file cần được cấu hình ngoài mã nếu triển khai lại.

## Logging

Hiện log chủ yếu dùng `Console.WriteLine`, label UI và comment trong list. Nên tạo logger có mức độ, correlation ID theo request, file rolling và bộ lọc dữ liệu phiên.

