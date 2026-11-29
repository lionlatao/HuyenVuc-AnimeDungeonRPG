# Lưu tiến trình — 0.4.2

Ngày cập nhật: 26/10/2026.

- Lần đầu chạy bản mới sẽ nhập tiến trình, hành trang và kỹ năng từ PlayerPrefs cũ. Dữ liệu cũ được giữ nguyên; bản lưu mới trở thành nguồn tiến trình cho các lần chạy tiếp theo. Cài đặt âm thanh, hình ảnh và điều khiển vẫn dùng PlayerPrefs.
- Save mới có phiên bản dữ liệu và mã kiểm tra toàn vẹn. Mỗi lần ghi thành công thay thế nguyên bản lưu; từ lần ghi tiếp theo có bản trước đó ở file `.bak`.
- Nếu file chính hỏng, game đọc bản dự phòng hợp lệ. Nếu cả hai hỏng hoặc save thuộc phiên bản game mới hơn, game giữ nguyên các file, hiện thông báo chưa thể lưu và không ghi đè bằng tiến trình rỗng.
- Rương đã mở và phần thưởng được lưu cùng một lần; lỗi ghi sẽ hoàn tác việc nhận rương trong phiên hiện tại. Rương vẫn chỉ nhận một lần theo tiến trình; quái của đợt chơi lại vẫn cho thưởng.
- Retry/Continue giữ đúng đợt hoặc mục tiêu đã lưu và hồi đầy HP/MP. Game không lưu HP từng con quái đang đánh dở.

Trên Windows, file nằm ở `%USERPROFILE%\AppData\LocalLow\DefaultCompany\AnimeDungeonRPG\HuyenVucProgress.json`. Giữ file `.bak` cùng thư mục để khôi phục. Không chỉnh sửa hoặc thay file khi game đang chạy.

Trong Unity Editor, tiến trình thường dùng `HuyenVucProgress.Editor.json` riêng, tránh nhập nhầm dữ liệu Editor vào bản Windows. TestMode chỉ dùng bộ nhớ; kiểm thử file dùng thư mục fixture riêng trong dự án.

Các kiểm tra tự động, phạm vi và giới hạn được ghi trong `Documentation/Quota02/`. Kiểm tra lưu trữ và luồng không thay thế chơi thử cân bằng hoặc đo FPS.
