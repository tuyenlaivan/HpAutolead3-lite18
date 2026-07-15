# Mô-đun kịch bản và workflow

## Workflow

`offerItem` mô tả một bước nghiệp vụ gồm tên, URL, app ID, app name, referer, delay trước, thời lượng chờ, range ngẫu nhiên và trạng thái bật.

`autoLeadThread` lặp qua workflow đang bật, chuẩn bị network, kiểm tra ứng dụng, chuẩn bị trạng thái dữ liệu, mở URL/app, chạy script và cập nhật runtime. Có tùy chọn tạo bản lưu sau lượt thành công.

## Kịch bản

`ScriptEntity` liên kết một ứng dụng với dictionary `{tên script: nội dung}`. `scriptKey` chọn script cụ thể hoặc `Random`. Có hai danh sách chính: AutoLead và RRS.

Runtime nằm trong ba phương thức:

- `excuteScript`: chuẩn hóa newline, tách partial script và chạy từng dòng.
- `excuteEachScript`: lấy prefix, biến gán và danh sách tham số.
- `executeSingleScript`: dispatcher lớn của khoảng 97 prefix.

## Biến

Cú pháp gán có dạng `a=randomtext(5,10)`. Runtime lưu `textvar(varname,varvalue)` rồi `sendvar(a)` hoặc `sendvar2(a)` dùng lại. Dữ liệu record dùng `DataCSV`; dữ liệu tách dòng dùng biến `line_n`.

## Nhóm lệnh

- Điều khiển: touch, swipe, send, open, close, wait.
- Sinh dữ liệu: random text/number/name/email và zipcode.
- Tệp: random line, sequential line, record fields, photo/media.
- Ứng dụng: install, uninstall, reset app data và backup app.
- Network: enable, disable và đổi profile.
- Lua/HTTP cục bộ: runlua, runts, upload script.
- Phiên thư: tạo session, đọc message và lấy mã xác nhận.
- Web helper: smart Safari touch và các lệnh object/JavaScript qua `command`.

Danh mục cú pháp chi tiết nằm tại `docs/protocols/SCRIPT_LANGUAGE.md`.

