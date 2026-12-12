# Lexi
Ứng dụng ôn từ vựng tiếng Đức và tiếng Anh cho Windows 10/11 với .NET Framework 4.8.

[Tải Lexi.exe](https://github.com/tranminhhieupcm-cpu/Lexi/releases/latest/download/Lexi.exe) từ bản phát hành mới nhất. Thoát bản cũ từ khay hệ thống. Đặt Lexi.exe trong thư mục riêng có quyền ghi và mở ứng dụng. Nếu đã bật mở cùng Windows, tắt ở bản cũ và bật lại ở bản mới khi đổi đường dẫn.

Giữ Ctrl + Alt rồi nhấn Q để ghi nhanh vùng chọn (gửi Ctrl+C), I để nhập JSON v1, R để ôn, F để tra cứu hoặc D để mở trang chủ. Esc ẩn cửa sổ. Ôn bằng Space và phím 1–4. Xem Vi-du.json và Schema.json để tạo bài.

Kho học lưu cục bộ tại %LOCALAPPDATA%/LexiVN. Dùng nút Sao lưu trước khi chuyển máy. Không đưa dữ liệu cá nhân lên kho mã nguồn.

## Cập nhật
Sau khi mở 15 giây và mỗi 24 giờ, Lexi hỏi GitHub về phiên bản mới nhất. Có thể kiểm tra thủ công bằng Thiết lập → Kiểm tra cập nhật. Khi bạn đồng ý, Lexi kiểm tra đường dẫn, kích thước, SHA-256 của GitHub và phiên bản tệp, sao lưu dữ liệu rồi thay tệp và mở lại. Chưa ký số. Mã băm không bảo vệ khỏi tài khoản phát hành bị chiếm quyền. Nếu cần khôi phục, thoát Lexi và đổi tên tệp Lexi.exe.<phiên bản>.bak thành Lexi.exe sau khi chuyển tệp hiện tại sang chỗ khác.

## Phát hành
Chạy build.ps1 trên Windows để biên dịch và kiểm thử. Tăng AssemblyVersion trong Version.cs theo dạng major.minor.patch.0 khi muốn phát hành. Khi đẩy thay đổi Version.cs lên main, GitHub Actions chạy kiểm thử và tạo release vmajor.minor.patch. Không ghi đè phiên bản cũ.

## 1.3 · Học theo cụm
- Chọn mục tiêu 5, 10, 20 hoặc 40 lượt trong Thiết lập. Xem lịch 28 ngày và chuỗi ngày có ôn trong Tiến độ. Chỉ các lượt ôn tính lịch mới tính vào chỉ số này.
- Kho từ có bộ lọc, đánh dấu sao, chỉnh sửa nội dung, chủ đề, lưu trữ và khôi phục. Muốn xóa hẳn, chuyển mục vào Đã lưu trữ trước. Sửa mặt thẻ đặt lại lịch thẻ đó. Sửa từ gốc đặt lại lịch cả mục.
- Nghe từ hoặc câu mẫu bằng giọng SAPI cài trên Windows. Giọng đọc có thể thiếu với một số ngôn ngữ. Lexi không gửi nội dung bài học tới dịch vụ phát âm.
- Luyện nhóm đã lọc, từ yêu thích hoặc thẻ yếu (đã ôn và chọn Nhớ/Dễ dưới 80%) tối đa 20 thẻ mỗi lượt. Luyện thêm không thay đổi lịch và thống kê.
- Lịch sử dụng mô hình trí nhớ FSRS-6, hệ số mặc định, mục tiêu 90%, tùy chỉnh bước quên 5 phút, tối đa 36500 ngày. Không huấn luyện trọng số riêng. Lịch cũ được giữ đến khi bạn đánh giá lại thẻ, khi đó Lexi khởi tạo thông số mới. Thẻ của nhiều từ được xếp xen kẽ.
- Tự giữ tối đa 7 bản theo ngày có ghi kho, chụp trước lần ghi đầu của ngày nếu đã có kho. Thiết lập → Khôi phục để nạp tệp đã xuất sau khi xác nhận. Tệp cá nhân và các bản sao không mã hóa. Nên sao lưu vào thiết bị khác.
- Công thức và hệ số tham khảo [py-fsrs](https://github.com/open-spaced-repetition/py-fsrs), giấy phép MIT trong THIRD-PARTY-NOTICES.txt và tài nguyên kèm tệp chạy. Không yêu cầu Python hay thư viện bên thứ ba lúc chạy.
