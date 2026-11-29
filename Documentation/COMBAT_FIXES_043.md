# Sửa lỗi gameplay 0.4.3 — 27/10/2026

- Rasengan, Chidori và Rocket tính phần thời gian khung hình thực sự nằm trong pha lao; khựng hình không làm mất cả pha hoặc kéo dài quá quãng đường thiết kế.
- Bộc Phá Liên Hoàn và Mưa Bom phát bù các nhịp đã đến hạn khi một khung hình bị trễ, không lặp nhịp đã phát.
- Đạn nổ tại điểm tiếp xúc đầu tiên trên đường bay. Đạn nhanh không còn vượt qua mục tiêu rồi nổ ở cuối bước di chuyển.
- Mục tiêu đang khóa vẫn phải có đường nhìn hợp lệ khi chọn đích kỹ năng. Amaterasu không gắn sát thương xuyên tường; hiệu ứng đã trúng trước đó vẫn tồn tại theo thời gian của chiêu.
- Giáp đạt trần hiệu quả ở +9, giảm tối đa 35% sát thương. Cửa hàng dừng bán sau trần và hiển thị mức lợi ích thực của lần nâng tiếp theo.
- Hành trang phản ánh đúng đồ đã tháo; cửa hàng từ chối sản phẩm không hợp lệ.
- Mua đồ, thay trang bị, đổi kỹ năng và dùng bình chỉ báo thành công sau khi ghi được giao dịch; lỗi ghi hoàn tác trạng thái và tiền tương ứng.

Không đổi khóa save, schema, MP/cooldown hoặc điều kiện mở kỹ năng. Bản kiểm tra vẫn mở 7 map, có tiền thử và F8 nạp lại.

Bằng chứng tái hiện trước/sau sửa và phạm vi hồi quy nằm trong `Documentation/Quota03/`. Kiểm tra dùng cảnh được bố trí sẵn và khung hình trễ tổng hợp; không phải benchmark FPS hay đánh giá cân bằng của người chơi.
