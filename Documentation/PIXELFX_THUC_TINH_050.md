# BẢN CẬP NHẬT 0.5.0: ĐỘNG CƠ PIXELFX VÀ HỆ THỐNG THỨC TỈNH TINH HOA

## 1. Tổng quan phiên bản 0.5.0
Phiên bản 0.5.0 mang đến cuộc cách mạng về hiệu ứng chiến đấu trực quan (VFX) với động cơ **PixelFX**, đồng thời hoàn thiện hệ sinh thái RPG thông qua cơ chế **Thức Tỉnh Tinh Hoa (Essence Awakening)** và cân bằng giới hạn nâng cấp trang bị.

---

## 2. Động cơ hiệu ứng hoạt họa PixelFX
Dự án đã tích hợp công nghệ Sprite Sheet Flipbook từ thư viện mã nguồn mở [patch-gg/pixelfx](https://github.com/patch-gg/pixelfx):
- **12 bộ Sprite Sheet Pixel/Anime độ phân giải cao:**
  1. `portal.png` (8x9, 72 frames): Cổng không gian thời không.
  2. `spell-charge.png` (6x8, 48 frames): Tụ luồng Chakra / Năng lượng tập trung.
  3. `big-explosion.png` (14x16, 217 frames): Vụ nổ hủy diệt quy mô lớn.
  4. `grenade.png` (10x13, 127 frames): Lựu đạn nổ mảnh chiến thuật của Reze.
  5. `plasma-explosion.png` (7x8, 52 frames): Vụ nổ sóng xung kích plasma.
  6. `smoke-bomb.png` (11x14, 151 frames): Làn khói phân thân Kage Bunshin của Naruto.
  7. `fireball.png` (4x9, 36 frames): Hỏa cầu Goukakyuu chi Thuật.
  8. `chain-lightning.png` (5x11, 55 frames): Sấm sét liên hoàn Chidori Nagashi.
  9. `energy-disc.png` (3x5, 15 frames): Đĩa Chakra Rasenshuriken xoay tốc độ cao.
  10. `rocket.png` (4x9, 36 frames): Đuôi lửa phản lực tên lửa Reze.
  11. `dark-explosion.png` (11x11, 115 frames): Vụ nổ hắc ám Susanoo.
  12. `shadow-flames.png` (9x8, 72 frames): Hắc hỏa Amaterasu thiêu đốt không dứt.

- **Kiến trúc `PixelFX.cs` trong Unity:**
  - Tự động sinh `ParticleSystem` với module `TextureSheetAnimation` theo dạng lưới thực nghiệm.
  - Hỗ trợ cả 2 chế độ hòa trộn URP: Additive (hào quang phát sáng rực rỡ) và Alpha Blended (khói bụi, lửa đen chi tiết).
  - Tự động dọn dẹp bộ nhớ (auto-destroy sau khi hoạt ảnh kết thúc) để đảm bảo 60 FPS mượt mà.

---

## 3. Hệ thống Cân bằng Tiến trình RPG
- **Giới hạn Lò rèn Vũ khí (`MaxWeaponLevel = 10`):**
  - Khắc phục lỗi nâng cấp vũ khí vô tận.
  - Mỗi cấp tăng +5% sát thương cơ bản (tối đa +50% ở cấp 10).
- **Tính năng mới: Thức tỉnh Tinh hoa (`EssenceAwakening`):**
  - Tận dụng tài nguyên Tinh chất (Essences) nhận được từ Boss và Quái Tinh Anh.
  - Tối đa 5 bậc thức tỉnh.
  - Mỗi bậc gia tăng vĩnh viễn +4% uy lực kỹ năng và tuyệt kỹ tối thượng (tối đa +20% ở bậc 5).
- **Giao diện Cửa hàng Lò rèn 4 ô:**
  - 1. Bình hồi phục HP (50 vàng).
  - 2. Rèn vũ khí (+5% sát thương/cấp, giới hạn cấp 10).
  - 3. Gia cố giáp (+5% giảm sát thương/cấp, giới hạn 35% giảm sát thương).
  - 4. Thức tỉnh tinh hoa (+4% uy lực chiêu/bậc, tiêu tốn Tinh chất).
  - Hiển thị badge tiền tệ tương ứng (Vàng: vàng kim, Tinh chất: ngọc lam Neon). Tự động khóa nút khi đã đạt cấp tối đa hoặc không đủ tài nguyên.

---

## 4. Tương thích Lưu trữ & Hiệu năng
- Hoàn toàn tương thích với file lưu cũ (Save Schema v1).
- Tất cả bộ kiểm tra tự động đã chạy và đạt chuẩn tuyệt đối:
  - `CombatRegressionReview`: 19/19 checks passed.
  - `CombatPresentationReview`: Toàn bộ 21 kỹ năng và đòn đánh hiển thị chuẩn xác.
  - `CampaignVerify`: Chạy giả lập 3 chương đầu mượt mà không lỗi.
  - `ExpansionReview`: 7 chương bản đồ chiến dịch và hệ thống Boss vượt qua kiểm tra.
  - `ReleaseFlowReview`: Luồng Checkpoint, Lưu trữ, Pause, Tiếp tục hành trình hoạt động hoàn hảo.
