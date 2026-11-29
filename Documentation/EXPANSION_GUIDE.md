# Bản mở rộng map cho đồ án — 0.4.0

Ngày cập nhật: 25/10/2026.

## Chơi trong Unity

Mở `Assets/AnimeDungeon/Scenes/MainMenu.unity`, nhấn Play và chọn chương. Có bảy chương: ba chương gốc và Sơn Lộ Khe Nứt, Cổ Thành Bị Chiếm, Làng Tuyết Tắt Lửa, Hầm Ngục Phong Ấn. Menu chương kéo ngang/cuộn chuột hoặc bấm mũi tên để xem tiếp.

Muốn thử ngay một map mới mà không cần vượt các chương trước: dùng menu **Anime Dungeon → Expansion → Play Mountain / Play Citadel / Play Winter Village / Play Dungeon (test save)**. Chế độ này dùng tiến trình tạm, không cộng thưởng vào save chính. Mặc định chọn Naruto; để thử nhân vật khác, về menu trong game và chọn nhân vật khi vẫn ở phiên test.

## Điều khiển và nhiệm vụ

- Giữ điều khiển cũ: WASD, chuột, Space, Shift, J/chuột trái và Q/E/R/F.
- **G** hoặc nút **TƯƠNG TÁC**: kích hoạt mục tiêu hoặc mở rương khi ở gần.
- Phải hạ nhóm canh giữ trước khi hoàn thành mục tiêu. Mỗi nhóm có địch cận chiến, tinh anh và địch phóng thuật.
- Sơn Lộ: phá hai phong ấn. Cổ Thành: thu hai ấn lệnh. Làng Tuyết: thắp ba đèn. Hầm Ngục: lấy hai mảnh ấn trong các nhánh phòng.
- Đủ mục tiêu sẽ mở cổng và lưu điểm nghỉ trước thủ lĩnh. Tiến vào đấu trường để bắt đầu trận cuối.
- Rương phụ có tinh anh canh giữ. Mỗi rương nhận thưởng một lần trong hồ sơ lưu, kể cả khi retry hoặc chơi lại chương.

## Save và checkpoint

Giữ ID và khóa lưu của ba chương gốc. Save đã hoàn thành chương ba được chuyển sang mở chương bốn khi vào bản mới. Save chưa hoàn thành vẫn theo thứ tự mở chương.

Ở bốn map mới, mục tiêu hoàn thành được lưu ngay. Retry trước khi mở cổng trở lại đầu map và giữ mục tiêu đã làm; các nhóm chưa hoàn thành xuất hiện lại. Sau khi mở cổng, retry đưa tới điểm nghỉ trước boss. Chọn chơi lại chương từ đầu sẽ reset mục tiêu của chương, giữ trạng thái rương đã nhận.

## Scene và công cụ

Scene mới nằm trong `Assets/AnimeDungeon/Scenes/`: `MountainPass.unity`, `MedievalCitadel.unity`, `WinterVillage.unity`, `SealedDungeon.unity`. Cả bảy scene được thêm vào Build Settings.

`ExpansionStage` quản lý mục tiêu, nhóm canh giữ, rương và cổng; vị trí spawn/checkpoint dùng Transform trong scene. Ba chương cũ tiếp tục dùng hệ thống wave.

Menu **Build four maps** là công cụ dựng lại tự động: nó ghi đè bốn scene được tạo. Nếu sửa tay scene, sao lưu trước khi chạy công cụ này. Tài nguyên nguồn trong các pack được giữ riêng; vật liệu tương thích URP dùng trong map mới nằm tại `Assets/AnimeDungeon/Environments/Expansion/`.

## Kiếm Sasuke

Đã sửa kiếm kế thừa tỉ lệ không đồng đều khoảng 28 lần từ bone bàn tay FBX. Kiếm hiện nằm dưới actor và đi theo pose bàn tay bằng tọa độ thế giới, giữ kích thước riêng. Cả mesh và đầu kiếm dùng cho hit detection nhận cùng phép biến đổi. Kiểm thử đo chiều dài toàn bộ kiếm 1,38 m và khoảng lệch điểm cầm khoảng 0,02 m khi idle, đánh và chạy.

## Sửa lỗi hiển thị

Vật liệu từ các pack được sao chép sang URP/Lit hiện tại, giữ texture và màu từ dữ liệu gốc. Tường Hầm Ngục có mặt lưng kín và vật liệu hai mặt; camera được chặn lại ở khoảng cách va chạm thực, kiểm tra lại sau bước làm mượt để không xuyên góc tường. Bộ kiểm thử đã qua 72 trường hợp quay camera sát tường (24 góc × ba nhân vật).

## Bằng chứng kiểm tra và giới hạn

- `ExpansionBuildReport.txt`: bốn scene được tạo và số mục tiêu.
- `ExpansionNavigationReport.txt`: tìm đường bằng lưới 2 m, kiểm tra sàn/capsule tới mục tiêu, rương và khu boss.
- `ExpansionReviewReport.txt`: 12 tổ hợp bốn map × ba nhân vật; mục tiêu, guard, pause, retry, rương một lần, boss/finisher, regression wave chương đầu và kích thước kiếm Sasuke.
- `ChapterPreviewReport.txt` và `Screenshots/Journey_*.png`: bảy ảnh Hành Trình được chụp từ góc trong scene; kiểm tra vật liệu không lỗi và không có pixel màu tím lỗi shader.
- `ExpansionVisualReport.txt` và `Screenshots/Expansion_*.png`: ảnh render Unity và menu chương. Dùng Microsoft WARP để kiểm tra hiển thị, không dùng làm số đo FPS GPU thật.
- Báo cáo build Windows nằm trong `ReleaseBuildReport.json`; kết quả chạy bản EXE nằm trong `StandaloneSmoke/Expansion/` Kết quả mới: Passed=True, tải đủ bảy scene, 11 ảnh, không có lỗi runtime được ghi nhận. Build Windows 0.4.0: Succeeded, 0 errors, 2 warnings về trường UI chưa dùng.

Kiểm thử luồng dùng dịch chuyển và sát thương ép để đi qua nhiều trạng thái; chưa chứng minh cân bằng độ khó hay thời lượng 35–50 phút. Map hiện là bản chơi được cho đồ án, còn cần chơi thử thủ công để điều chỉnh giao tranh, trang trí, vị trí camera và thời lượng. Boss tận dụng model/animation hiện có, chưa có bốn model mới riêng.

## Nguồn tài nguyên môi trường

- Mountain — Stylized Fantasy Environment: bộ Holotna người dùng thêm.
- Winter House — small village: bộ người dùng thêm.
- Medieval Town Exteriors: Lylek Games, giải nén phần môi trường của gói URP; không nhập bộ dự án URP mẫu đi kèm.
- Low Poly Dungeon: BrokenVector, bộ người dùng thêm.

Tên bộ và tác giả ở đây là ghi nhận nguồn tài nguyên, không thay thế điều khoản đi kèm các asset.
