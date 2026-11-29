# Chuyển động và hiệu ứng chiến đấu — 0.4.1

Ngày cập nhật: 26/10/2026.

## Nội dung chỉnh sửa

- Đòn đánh, pose và vùng sát thương dùng chung đồng hồ hành động. Hitstop dừng cùng một nhịp, tránh animation đã thu tay nhưng sát thương còn chạy ở thời điểm khác.
- Animation được chia theo chuẩn bị, phát chiêu và thu chiêu. Điểm tiếp xúc được đặt vào cuối windup, thay cho kéo giãn cả clip đều trên toàn bộ thời gian cast.
- Nạp bộ động tác cận chiến từ UAL2 và lấy T-pose của thư viện đó làm chuẩn retarget riêng. Sasuke dùng Sword_Regular_A/B và nhịp đầu của Sword_Regular_C; không dùng animation đấm làm đòn kiếm.
- Combo tay không có hai cú đấm và một đòn móc kết thúc. Không dùng clip đá không tồn tại rồi ép chân lên tư thế không khớp.
- Hai tay được điều khiển bằng giải khớp vai–khuỷu–cổ tay, có hướng khuỷu và giới hạn chiều dài tay. Tư thế có dịch trọng tâm nhỏ, xoay thân, chuẩn bị và thu về dần.
- Đấm điều chỉnh theo chiều cao mục tiêu và có bước tiếp cận ngắn. Vùng sát thương kiếm quét cả đầu kiếm di chuyển và phần lưỡi hiện tại; mỗi mục tiêu vẫn chỉ nhận một hit trong một đòn cơ bản.
- Kiếm giữ kích thước theo mét, đi theo tay khi đánh và chuyển ra sau lưng khi dùng chiêu hai tay. Cung và hiệu ứng tụ lực không kế thừa tỉ lệ phóng lớn của bone FBX.
- Phân thân đi tới đủ gần để đấm, dùng cùng kiểu nhịp ra đòn và chỉ gây sát thương vào thời điểm tay tiếp xúc.

## Khác biệt theo nhân vật

**Naruto:** Rasengan có lõi chakra và dải xoắn ở bàn tay; tư thế tụ lực rồi đẩy tay khi lao. Rasenshuriken được giữ trên tay trước khi ném và có cánh phong xoay. Phân thân có khói xuất hiện và combo riêng. Các dạng tăng cường dùng tư thế kết ấn và màu chakra phù hợp.

**Sasuke:** ba đòn kiếm dùng clip chém thực; Chidori có điện tập trung ở bàn tay, vệt lao và hiệu ứng tiếp xúc riêng. Katon xuất phát gần miệng. Kirin báo tụ điện phía trên mục tiêu rồi đánh xuống. Indra's Arrow dùng cung ở tay trái và tư thế tay phải kéo dây; cung giữ kích thước độc lập với rig.

**Reze:** chuẩn bị ném bom, lao bằng hỏa tiễn và chuyển trọng tâm khi bộc phá là các tư thế khác nhau. Bom có hình dạng/đường bay và vệt riêng, nổ có khói và phản hồi va chạm. Vệt hỏa tiễn bám nhân vật trong pha lao và được dọn khi ngắt chiêu.

Atlas nổ được chia đúng 8×8 ô theo texture nguồn. Âm thanh vung tay được phát gần nhịp ra đòn; bỏ tiếng chọn menu lúc bấm kỹ năng và tiếng cast lặp lại từ hai nơi.

## Kiểm tra

`CombatPresentation/RuntimeReport.txt` và `CombatPresentation/VisualReport.txt` là báo cáo của mã hiện tại. Bộ kiểm tra bao phủ 21 kỹ năng và 9 bước combo; dùng mục tiêu HP cao đứng yên, người chơi được bảo vệ và dữ liệu tiến trình test riêng. Sát thương lên mục tiêu được gọi từ runtime thật, không ép trừ HP để vượt kiểm tra. Quái phụ tự respawn được tắt trong môi trường test.

Kiểm tra gồm phát chiêu, sát thương tiếp xúc/projectile/DOT/phân thân, pause, ngắt trước windup, cancel, MP/cooldown, hàng đợi combo, tỉ lệ vũ khí/hiệu ứng và dọn đối tượng khi về menu. Ảnh từng pha nằm trong `CombatPresentation/`; ảnh bảng có thứ tự các hàng là ba đòn thường rồi đến thứ tự kỹ năng trong catalog, ba cột là chuẩn bị/phát chiêu/thu chiêu. Địch chỉ bị ẩn khi chụp bảng để nhìn rõ nhân vật; mục tiêu và va chạm vẫn tồn tại trong kiểm thử.

Render dùng Microsoft WARP để kiểm tra hiển thị, không phải benchmark GPU thật. Kết quả không thay thế chơi thử độ khó và cảm giác điều khiển. Bản chạy render đầy đủ đã đạt 375 kiểm tra với 21 kỹ năng, 9 đòn combo và 90 ảnh; báo cáo có thời điểm chạy để đối chiếu. Bộ hồi quy chương bổ sung kiểm tra animation finisher vẫn tiếp tục khi khóa input chiến đấu.

## Bản Windows

Đã build 0.4.1: Succeeded, 0 lỗi build, 2 cảnh báo trường UI chưa dùng. Bản EXE chạy kiểm tra riêng đạt tải 7 scene, 14 ảnh và không có lỗi runtime được ghi trong `StandaloneSmoke/Combat041/StandaloneSmokeReport.json`. Ba ảnh `Standalone_Combat_Naruto/Sasuke/Reze.png` xác nhận cast thật ngoài Editor.

## Phạm vi và giới hạn

Đây là chỉnh sửa trên model, rig và thư viện animation đã có của đồ án. Chưa bổ sung motion capture hoặc bộ animation riêng hoàn toàn cho từng nhân vật. Susanoo và dạng Reze vẫn là hiệu ứng/khung năng lượng, chưa thay bằng model biến hình hoàn chỉnh. ID kỹ năng, điều kiện mở, MP, cooldown và dữ liệu lưu được giữ; nhịp tiếp xúc và cách tiếp cận mục tiêu được chỉnh để khớp động tác.

Nguồn khảo sát: `CombatAnimationAudit_20261026.md`, `SwordContactAudit.txt`, các clip UAL1/UAL2 và runtime của dự án. Bản sao trước chỉnh sửa ở `Backups/BeforeCombatPresentation_20261026/`.
