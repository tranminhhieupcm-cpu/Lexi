# Lexi
Ứng dụng ôn từ vựng tiếng Đức và tiếng Anh cho Windows 10/11 với .NET Framework 4.8.

[Tải Lexi.exe](https://github.com/tranminhhieupcm-cpu/Lexi/releases/latest/download/Lexi.exe) từ bản phát hành mới nhất. Thoát bản cũ từ khay hệ thống. Đặt Lexi.exe trong thư mục riêng có quyền ghi và mở ứng dụng. Nếu đã bật mở cùng Windows, tắt ở bản cũ và bật lại ở bản mới khi đổi đường dẫn.

Giữ Ctrl + Alt rồi nhấn Q để ghi nhanh vùng chọn (gửi Ctrl+C), I để nhập JSON v1, R để ôn, F để tra cứu hoặc D để mở trang chủ. Esc ẩn cửa sổ. Ôn bằng Space và phím 1–4. Xem Vi-du.json và Schema.json để tạo bài.

Kho học lưu cục bộ tại %LOCALAPPDATA%/LexiVN. Dùng nút Sao lưu trước khi chuyển máy. Không đưa dữ liệu cá nhân lên kho mã nguồn.

## Cập nhật
Sau khi mở 15 giây và mỗi 24 giờ, Lexi hỏi GitHub về phiên bản mới nhất. Có thể kiểm tra thủ công bằng nút Cập nhật. Khi bạn đồng ý, Lexi kiểm tra đường dẫn, kích thước, SHA-256 của GitHub và phiên bản tệp, sao lưu dữ liệu rồi thay tệp và mở lại. Chưa ký số. Mã băm không bảo vệ khỏi tài khoản phát hành bị chiếm quyền. Nếu cần khôi phục, thoát Lexi và đổi tên tệp Lexi.exe.<phiên bản>.bak thành Lexi.exe sau khi chuyển tệp hiện tại sang chỗ khác.

## Phát hành
Chạy build.ps1 trên Windows để biên dịch và kiểm thử. Tăng AssemblyVersion trong Version.cs theo dạng major.minor.patch.0 khi muốn phát hành. Khi đẩy thay đổi Version.cs lên main, GitHub Actions chạy kiểm thử và tạo release vmajor.minor.patch. Không ghi đè phiên bản cũ.
