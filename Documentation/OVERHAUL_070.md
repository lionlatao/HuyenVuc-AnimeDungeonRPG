# Huyền Vực: Khe Nứt Thời Không — Bản Cập Nhật Đại Tu Toàn Diện (v0.7.0)

## 1. Hệ Thống Giao Diện Dark Anime RPG (Obsidian Glassmorphism)
- **Khôi phục Bảng màu Tối (`AnimeUITheme` & `DungeonUI`):** Loại bỏ hoàn toàn lỗi ghi đè nền trắng sáng (`0.965, 0.975, 1.0`) và ép chữ đen trên toàn bộ thẻ bài, thanh trượt, hộp thoại và cửa sổ. Toàn bộ giao diện nay sử dụng chất liệu kính đen huyền ảo (`Surface` & `Glass`) kết hợp viền phát sáng đa sắc theo từng anh hùng (Cam Chakra cho Naruto, Tím Sharingan cho Sasuke, Đỏ Hồng Thuốc Nổ cho Reze) và chữ vàng kim / trắng ngà sắc nét.
- **Màn hình Chính & Chọn Anh Hùng (`AnimeBackdrop` & `StageGradient`):** Thay thế nền kem che khuất cảnh vật bằng dải chuyển sắc đêm huyền không trong suốt bên phải để lộ rõ Thánh Điện 3D, cùng ánh đèn sân khấu vũ trụ tôn vinh mô hình nhân vật 3D.
- **Sửa lỗi Cắt chữ & Chồng lấp HUD (`DungeonUI.Menu` & `DungeonUI.Combat`):**
  - Tự động thu gọn khoảng đệm nút cỡ nhỏ (`w < 160`) để nút **"Hành trang"** trên màn hình Tạm dừng hiển thị trọn vẹn, không còn bị cắt thành `"Hành"`.
  - Ẩn hoàn toàn dòng chữ combo thừa phía trên thanh kỹ năng và dời bảng theo dõi nhiệm vụ xuống `y = -176` để trạng thái cường hóa (`buffState`) tại `y = -150` không đè lên khung chân dung anh hùng.
  - Phím **"G · TƯƠNG TÁC"** chỉ xuất hiện khi người chơi đứng trong bán kính `3.6m` quanh mục tiêu hoặc rương báu chưa kích hoạt.
  - Nâng cấp khung khóa mục tiêu (`lockFrame`) thành 4 góc ngắm chiến thuật phát sáng nhịp nhàng.

## 2. Đại Tu Hiệu Ứng Kỹ Năng (`PixelFX`) & Xóa Bỏ Hình Khối Thô (`Primitives`)
- **Chuẩn hóa Lưới Flipbook (`tilesX × tilesY`) cho toàn bộ 23 Sprite Sheet:** Khắc phục triệt để lỗi cắt lệch khung hình và nhân đôi họa tiết do giả định cứng 8 cột trước đây (`shadow-flames` `9×8`, `jetpack` `9×7`, `fireball` `4×9`, `energy-disc` `3×5`, `rocket` `4×9`, `sword-slash` `5×5`, `lightning-strike` `11×9`, v.v.) và khóa `frameOverTime` chính xác theo tổng số khung hình thực tế.
- **Bền vững Shader khi Xuất bản `.exe` (`AtlasVFX.shader`):** Tích hợp thuộc tính trộn màu động (`_SrcBlend`, `_DstBlend`) và chế độ giữ nguyên màu gốc (`_Monochrome = 0`) ngay trên `Resources/VFX/AtlasTemplate.mat`, đảm bảo không bao giờ mất shader trong bản dựng độc lập.
- **Thay thế Hình cầu & Thanh vẽ thô bằng Flipbook Động:**
  - Ẩn lưới `PrimitiveType.Sphere` của cầu năng lượng (`CombatEnergy.Orb`) và gắn trực tiếp flipbook `fireball`, `energy-disc` + `tornado`, `chain-lightning`, `grenade` lên đầu đạn và tụ lực tay (`AbilityHoldVisual`).
  - Thay thế mũ đa giác đen của Reze (`BombHelmet`) và khung vạch tím của Sasuke (`Susanoo`) bằng hào quang `shadow-flames` + `spell-charge` sống động; thay thế vệt trượt phẳng dưới chân Reze (`RezeRocketExhaust`) bằng cặp phản lực `jetpack` ở hai bàn chân.
  - Chỉnh lại tư thế đeo kiếm bên hông (`SwordStowed`) của Sasuke khi thi triển nhẫn thuật và bổ sung vệt chém `sword-slash` / `double-slash` cho chuỗi đánh thường 3 nhịp cùng hiệu ứng `crit-number` khi chí mạng.

## 3. Việt Hóa Chuẩn Lore & Cổng Phong Ấn Chương 4–7
- Biên tập lại toàn bộ tên gọi và mô tả kỹ năng trong `HeroSkills.asset` theo đúng văn phong hành động giả tưởng chuẩn xác (loại bỏ ghi chú kỹ thuật tiếng Anh).
- Bổ sung cổng xoáy không gian `portal` (`PixelFX`) cho các trụ phong ấn đang kích hoạt tại Chương 4–7 (`ExpansionStage`).
