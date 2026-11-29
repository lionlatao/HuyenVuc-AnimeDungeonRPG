# BẢN CẬP NHẬT 0.6.0: ĐỒNG NHẤT VFX CHIÊU THỨC & ĐẠI TU GIAO DIỆN ANIME ARPG

## 1. Tổng quan phiên bản 0.6.0
Phiên bản 0.6.0 mang đến diện mạo hoàn toàn mới cho *Huyền Vực: Khe Nứt Thời Không* (`AnimeDungeonRPG`), giải quyết triệt để sự thiếu đồng nhất giữa hiệu ứng và chiêu thức, đồng thời nâng tầm toàn bộ giao diện người dùng (UI) theo chuẩn Action Anime RPG đỉnh cao (phong cách Genshin Impact / Devil May Cry / Honkai).

---

## 2. Đồng Nhất Hiệu Ứng Chiêu Thức (VFX Harmonization)
Toàn bộ các khối cầu 3D sơ khai (`Sphere`) và các vòng dây LineRenderer thô sơ đã được thay thế bằng động cơ hoạt ảnh Sprite Sheet PixelFX cao cấp với 23 bộ hoạt ảnh chuyên biệt:
- **Naruto Uzumaki**:
  - *Rasengan (Q)*: Xoáy tụ năng lượng `spell-charge` xanh ngọc bích trên tay $\rightarrow$ Đâm bộc phá nén khí với đĩa Chakra `energy-disc` và sóng xung kích `plasma-explosion`.
  - *Kage Bunshin (E)*: Xuất hiện và tan biến với bom khói dày đặc `smoke-bomb`.
  - *Rasenshuriken (R)*: Phóng đĩa Chakra xoay xé rách không khí $\rightarrow$ Bộc phá lốc xoáy bão tố `tornado` cuốn phăng kẻ địch.
  - *Chakra Nova (F)*: Sóng nén Chakra cực đại `big-explosion` làm rung chấn địa hình toàn màn hình.
- **Sasuke Uchiha**:
  - *Chidori (Q)*: Lôi điện tụ ngưng nổ lách tách `charge-up` trên tay $\rightarrow$ Lao nhanh với vệt lôi ảnh và đâm xuyên mục tiêu tạo vụ nổ sét `chain-lightning` + `plasma-explosion`.
  - *Fireball (E)*: Hỏa cầu cuộn tròn lửa đỏ rực $\rightarrow$ Bộc phá vòng tròn biển lửa cháy xém mặt đất `fire-ring` + nổ lửa `big-explosion`.
  - *Chidori Nagashi (R)*: Sóng sét sấm nổ toàn thân 360 độ `thunderclap` giật tê liệt toàn bộ quái xung quanh.
  - *Kirin (Ultimate)*: Cột Lôi Thần `lightning-strike` giáng từ tầng trời cao xé rách đất trời, chớp lóa toàn màn hình.
  - *Amaterasu*: Hắc hỏa `shadow-flames` và `burning` cháy bập bùng liên tục thiêu đốt thân thể mục tiêu.
  - *Đòn chém thường*: Vệt đao quang kiếm ảnh `sword-slash` và nhát chém chữ X bộc phát tia lửa `double-slash`.
- **Reze (Bomb Devil)**:
  - *Rocket (Q)*: Động cơ phản lực lửa kép `jetpack` rực lửa ở chân, đá bộc phá plasma `plasma-explosion`.
  - *Bomb (E)*: Ném lựu đạn nổ mảnh bay vòng cung $\rightarrow$ Nổ tung mảnh đạn khói lửa `grenade` + `big-explosion`.
  - *Chain Bomb (R) & Bomb Rain*: Chuỗi bom liên hoàn nổ tung đất đá.
  - *Grand Explosion*: Vụ nổ hủy diệt hạt nhân khổng lồ `big-explosion` làm chấn động toàn bộ màn hình.

---

## 3. Đại Tu Giao Diện Chiến Đấu Đẳng Cấp (Combat UI Overhaul)
- **Khung Máu & Năng Lượng (Vitals Frame)**:
  - Khung đa giác Obsidian viền dạ quang Cyber-Ninja sắc sảo.
  - Thanh máu có dải màu Emerald sang Neon Lime, kết hợp vệt trắng/cam trễ (Ghost Damage Bar) giật lùi giúp nhận biết tức thì lượng sát thương vừa chịu.
  - Cảnh báo Máu Thấp (Low HP Danger Heartbeat): Viền màn hình chớp đỏ theo nhịp tim khi HP < 25%.
  - Báo động Tuyệt Kỹ: Chữ vàng rực rỡ **"ULTIMATE READY • 100 MP"** bừng sáng khi năng lượng chạm mốc 100%.
- **Thanh Máu Boss Sử Thi 18px (Epic Boss Bar)**:
  - Đặt trang trọng chính giữa đỉnh màn hình, độ dày nâng từ 5px lên 18px với khung sừng quỷ mạ vàng và badge **BOSS**.
  - Phân tầng máu đa lớp: `[HP x3]`, `[HP x2]`, `[HP x1 · CUỒNG NỘ]` kèm % máu còn lại.
- **Bộ Đếm Combo & Bậc Phong Cách Chuẩn DMC / Genshin**:
  - Đặt tại góc phải màn hình với font số 42pt in nghiêng đậm nét, nảy to (`scale 1.4 -> 1.0`) trên mỗi cú đánh.
  - Hệ thống Bậc Phong Cách: **D (Dismal) $\rightarrow$ C (Cool) $\rightarrow$ B (Brutal) $\rightarrow$ A (Atomic) $\rightarrow$ S (Sensational) $\rightarrow$ SS (Shinobi) $\rightarrow$ SSS (Smokin' Sexy!)**.
  - Thanh đo phong cách tự động tụt dần sau 1.25s nếu không duy trì nhịp tấn công.
- **Số Sát Thương Bay Nảy Cung (Pop & Arc Damage Floaters)**:
  - Quỹ đạo nảy vòng cung sinh động, có đổ bóng viền đen sắc nét.
  - Đòn Chí Mạng (CRITICAL HIT): Chữ số mạ vàng to gấp rưỡi kèm tiền tố `★ CRIT!` nổi bật.
- **Thanh Kỹ Năng (Hotbar)**:
  - Hoạt ảnh bộc phát ánh sáng và scale punch 14% (`1.14 -> 1.0`) khi chiêu vừa hồi xong, viền phát quang theo hệ nhân vật.

---

## 4. Kiểm Thử & Tương Thích
- Hoàn toàn tương thích với file lưu cũ (Save Schema v1).
- Vượt qua 100% các bộ kiểm thử tự động của dự án:
  - `CombatRegressionReview`: 19/19 checks passed.
  - `CampaignVerify`: Chạy giả lập 125.7s mượt mà qua các chương chiến dịch.
  - `ReleaseFlowReview`: Luồng menu, checkpoint, pause và lưu trữ passed.
