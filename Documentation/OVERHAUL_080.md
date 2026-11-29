# Huyền Vực: Khe Nứt Thời Không — Bản Cập Nhật Đại Tu Chiến Kỹ & Đồ Họa Anime (v0.8.0)

## 1. Hệ Thống Đồ Họa Anime Cel-Shading & Ánh Sáng Điện Ảnh (`AnimeCel.shader` & `AnimeStylizer`)
- **Shader Anime Cel-Shading độc bản cho URP 17 (`AnimeDungeon/AnimeCel`):**
  - Chuyển đổi toàn bộ mô hình nhân vật (Naruto, Sasuke, Reze, Phân Thân, Màn hình Chọn Tướng, Màn hình Chính, Cut-in Tuyệt Kỹ) và toàn bộ Quái/Thủ Lĩnh từ chất liệu nhựa `URP/Lit` sang **dải sáng hoạt hình (Cel-Ramp)** sắc nét với vùng tối pha sắc tím lam huyền ảo (`_ShadowTint`) thay vì xám đen.
  - Làm mịn pháp tuyến khuôn mặt (`_SoftNormal`) giúp gương mặt nhân vật Anime trong trẻo, xóa bỏ vệt bóng loang lổ trên má và sống mũi.
  - Tích hợp **Rim Light** phát sáng theo hệ nguyên tố từng anh hùng và lớp viền mực **Inverted-Hull Outline** chuẩn truyện tranh Nhật Bản.
- **Khép kín Không gian 7 Chương & Hậu kỳ URP Post-Processing:**
  - **Chương 2 (`DowntownCity`):** Mở rộng nền nhựa đường đô thị, bổ sung dãy cao ốc chắn đường chân trời, cổng vòm Khe Nứt điêu khắc và rương tiếp tế.
  - **Chương 3 (`AstralStation`):** Đóng kín hoàn toàn trần kim loại và vách ngăn hai đầu trạm không gian (triệt tiêu 100% lỗi hở `Default-Skybox`), nâng cấp Lõi Phản Ứng Đa Vòng.
  - **Chương 4–7 (`ExpansionBuilder`):** Bổ sung `VolumeProfile` hậu kỳ URP (`ACES Tonemapping`, `Bloom`, `Vignette`, `ColorAdjustments`) cho cả 4 bản đồ mở rộng; thêm rừng thông, đá tảng và cột mốc ven đường cho Sơn Lộ (Chương 4); đóng **vòm trần đá ngầm một chiều** cho Hầm Ngục Phong Ấn (Chương 7) để xóa bỏ khoảng không đen phía trên mà vẫn giữ tầm nhìn bản đồ tổng quan.

## 2. Chiều Sâu Chiến Đấu Chuẩn ARPG Hiện Đại (Né Hoàn Hảo · Phá Giáp · Boss Đa Pha)
- **Cơ chế Né Hoàn Hảo & Phản Kích Chí Mạng (`Perfect Dodge / Witch Time`):**
  - Bấm `Shift` (hoặc nút né trên tay cầm/cảm ứng) sát thời điểm đòn đánh hoặc đạn của kẻ địch chạm người sẽ kích hoạt **NÉ HOÀN HẢO**: không tốn MP mà còn **hồi ngay MP**, khựng thời gian cực ngắn (`Micro-Hitstop`), phát sóng xung kích lam ngọc và cường hóa đòn đánh kế tiếp trong `2.5s` thành **Đòn Phản Kích Chí Mạng (`×1.35 ST` + giật sét `⚡`)**.
- **Thanh Phá Giáp Thủ Lĩnh (`Boss Stagger / Break Bar`):**
  - Mọi Thủ Lĩnh nay có **Thanh Phá Giáp màu vàng kim** ngay dưới thanh máu. Tấn công liên hoàn, tung kỹ năng và đặc biệt là Phản Kích sẽ tích đầy thanh này, khiến Thủ Lĩnh rơi vào trạng thái **PHÁ GIÁP (`CHOÁNG 3.8s`)**, ngắt tức thì chiêu đang gồng và chịu **×1.35 sát thương** từ mọi nguồn.
- **Thủ Lĩnh Chuyển Pha 2 Thật Sự (`Cuồng Nộ` ở 50% HP) & Vòng Cảnh Báo Đỏ/Vàng (`Ground Telegraph`):**
  - Khi máu xuống dưới 50%, Thủ Lĩnh bùng nổ sóng Hắc Ám chuyển sang **Pha 2 (`CUỒNG NỘ`)**: đổi hào quang viền đỏ thẫm, tăng tốc độ ra đòn, mở rộng chùm đạn độc 5 hướng / song lôi / húc vệt sét.
  - Bổ sung **Vòng & Hành Lang Cảnh Báo Dưới Đất** cho đòn đánh nguy hiểm của Thủ Lĩnh và Tinh Anh; vòng cảnh báo tự động **chuyển sang sắc Vàng – Lam Ngọc ở `0.28s` cuối** để báo hiệu khung giờ vàng bấm Né Hoàn Hảo.
- **Phím Uống Bình Máu Cấp Tốc (`Phím C / Ô Dược Phẩm trên HUD`) & Rương Tiếp Tế Chương 1–3:**
  - Bổ sung ô Bình hồi phục (`C`) ngay cạnh thanh kỹ năng `Q E R F` kèm vòng đếm hồi chiêu `3s` và cảnh báo nhấp nháy khi máu thấp, không cần mở túi đồ giữa trận.
  - Bổ sung **Rương Tiếp Tế Chiến Trường** cho cả 3 chương đầu (tương tác bằng phím `G` nhận Vàng, Tinh chất và hồi máu).

## 3. Chấm Hạng Chiến Đấu `S / A / B / C`, Tay Cầm (Gamepad) & Hoàn Thiện Giao Diện
- **Hệ thống Chấm Hạng `S / A / B / C` & Thưởng Vượt Ải Lần Đầu:** Đánh giá dựa trên thời gian vượt ải, chuỗi Combo cao nhất và lượng sát thương gánh chịu; lưu kỷ lục Hạng & Thời gian nhanh nhất ngay trên từng thẻ Chương và bảng Tổng kết Chiến thắng.
- **Hỗ trợ Tay cầm (`Xbox / DualSense Controller`):** Điều khiển mượt mà bằng hai cần analog, cò vai và cụm phím hành động song song với Bàn phím/Chuột và Cảm ứng.
- **Tinh chỉnh Giao diện HUD:** Khắc phục lỗi chiều rộng và độ tương phản thanh `100 MP`, Việt hóa 100% tên quái Hư Không Chương 3, chống đè chồng thanh máu quái và tự động làm mờ nhẹ các dải nhắc phím khi vào chuỗi giao tranh.
