# Tìm kiếm HTTP/VNC service

## Phương pháp

Đã quét:

- toàn bộ tệp đã tách từ 32 package;
- route ASCII trong mọi tệp;
- section ARM64 `__text` của Mach-O;
- immediate tương ứng các cổng 60, 1701, 2702, 5901, 8080 và 50005;
- launch plist và executable khởi động;
- archive của trình triển khai PyInstaller.

Kết quả máy đọc được nằm tại `reports/network_service_candidates.json`.

## Kết luận

- Không tệp nào chứa `/rdwifidrive/upload`, `/runningScripts`, `/setLuaPath`, `/runLua` hoặc `/control/start_playing`.
- Cổng `2702` xuất hiện trong `kidsdaemon` tại `0x100009CB4`, thuộc hàm `init`, khớp TCP listener chính.
- Hai immediate `8080` trong `kidsdaemon` nằm tại `0x10002589C` và `0x100025BEC`, thuộc `OFFProxy` và `disableProxy`; đây là cấu hình proxy, không phải HTTP listener.
- Immediate `5901` rời rạc xuất hiện trong một tiện ích nền nhưng không có route, cấu hình khởi động hay symbol server tương ứng.
- Không có bằng chứng implementation cho cổng `60`, `50005` hoặc VNC `5901` trong `Add_Soucre` hiện tại.

## Bản tương thích đã bổ sung

Do tập package đầu vào không chứa các service này, project `Reimplementation` hiện có implementation độc lập dựa trên contract quan sát được:

- `KADeviceHTTPServices`: cổng 60, 8080 và 50005;
- `KARFBServer`: RFB 3.8 cổng 5901;
- các route và handshake được đưa vào kiểm thử cấu trúc.

Đây chưa phải bằng chứng về hành vi chính xác của service ban đầu. Response lỗi, vòng đời script, framebuffer và pixel format vẫn phải được hiệu chỉnh bằng capture từ thiết bị mẫu.

Do immediate nhỏ như `60` xuất hiện rất nhiều trong mã máy, chúng chỉ được xem là ứng viên khi có thêm route, symbol socket/listener hoặc launch configuration. Quy tắc này loại bỏ các kết quả trùng số không liên quan.
