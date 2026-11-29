# Huyền Vực: Khe Nứt Thời Không

## Sửa lỗi gameplay 0.4.3 — 27/10/2026

Sửa chiêu lao/chiêu nhiều nhịp khi khựng hình, điểm nổ đạn nhanh, khóa mục tiêu xuyên tường, mua giáp quá trần và giao dịch khi không lưu được. Xem [chi tiết bản sửa](COMBAT_FIXES_043.md). Bản kiểm tra riêng nằm ở `Builds/HuyenVuc_Test/HuyenVuc_Test.exe`, mở 7 map và có tiền thử.

## Lưu tiến trình 0.4.2 — 26/10/2026

Thêm snapshot save có phiên bản, kiểm tra toàn vẹn và bản dự phòng; tự nhập PlayerPrefs cũ; rương và phần thưởng ghi cùng một lần. Sửa checkpoint khi retry và cách ly dữ liệu Editor/test khỏi bản Windows. Xem [hướng dẫn save](SAVE_042.md) và kết quả trong `Quota02/`.

## Chiến đấu 0.4.1 — 26/10/2026

Đã chỉnh nhịp chuẩn bị–phát–thu chiêu; đồng bộ animation, pose và sát thương; Sasuke dùng bộ chém kiếm thật; combo tay không có đòn móc kết thúc; bàn tay hướng tới mục tiêu thấp; hiệu ứng tụ lực, cung, cầu phong, bom và vệt lao có hình dạng riêng và giữ đúng tỉ lệ. Bốn map mới của bản 0.4.0 được giữ.

Xem [ghi chú chiến đấu](COMBAT_PRESENTATION_041.md). Báo cáo và ảnh từng pha nằm trong `CombatPresentation/`. Bộ kiểm tra dùng mục tiêu đứng yên có HP cao và dữ liệu test riêng; kết quả không thay thế chơi thử cảm giác điều khiển hoặc cân bằng.


## Bản mở rộng 0.4.0 — 25/10/2026

Game hiện có bảy chương: ba chương gốc, Sơn Lộ Khe Nứt, Cổ Thành Bị Chiếm, Làng Tuyết Tắt Lửa và Hầm Ngục Phong Ấn. Bốn chương mới có mục tiêu tương tác, nhóm canh giữ, rương phụ, cổng mở theo tiến trình và checkpoint trước boss. Nhấn **G** hoặc nút **TƯƠNG TÁC** khi ở gần. Menu chương hỗ trợ kéo ngang/cuộn chuột.

Đã sửa kiếm Sasuke phóng lớn do kế thừa scale của bone FBX. Kiếm đi theo bàn tay và giữ kích thước độc lập.

Xem [hướng dẫn bản mở rộng](EXPANSION_GUIDE.md) để thử ngay các map bằng menu **Anime Dungeon → Expansion**, hiểu chính sách save và đọc giới hạn kiểm thử. Báo cáo mới nằm trong `ExpansionBuildReport.txt`, `ExpansionNavigationReport.txt`, `ExpansionReviewReport.txt`, `ExpansionVisualReport.txt`; kết quả build mới nằm trong `ReleaseBuildReport.json`.

Map mới là bản chơi được cho đồ án. Kiểm thử tự động xác nhận luồng chơi và một số ràng buộc vật lý; độ khó, thời lượng và trải nghiệm cần tiếp tục chơi thử thủ công.

## Ghi chú lưu lại từ bản 0.3.0


Bản chơi ba chương trong project AnimeDungeonRPG, Unity 6000.3.26f1.

## Thay đổi hệ thống chiến đấu và giao diện đa nền tảng

Đợt chỉnh sửa mới gồm timeline ra đòn và hitbox theo xương; 21 kỹ năng của Naruto/Sasuke/Reze; bảng trang bị/mở kỹ năng theo tiến trình; phân thân, projectile, buff và DOT; ba alien từ bộ SciFi đã cung cấp; AI tuần tra/đuổi/rút lui/quay về; HP nổi và loot/respawn tùy chọn. PC: Tab khóa mục tiêu, K bảng kỹ năng, I hành trang. Điện thoại tự bật joystick, vuốt camera, nút đánh/nhảy/né/khóa và hotbar vòng cung; giữ icon để đọc chiêu. Safe Area và bố cục trận đấu mở rộng theo tỷ lệ màn hình; đồ họa di động có Low/Medium/High.

Đã build lại Windows phiên bản 0.3.0 ngày 18/10/2026, kết quả Succeeded, không có lỗi build. Chưa chạy kiểm thử gameplay sau đợt đại tu; các báo cáo chơi thử cũ không xác nhận trạng thái của mã mới. Chưa build Android/iOS. Luffy chỉ có module chờ model; Susanoo và dạng Reze dùng khung năng lượng/mặt nạ tự dựng, chưa phải model biến hình đầy đủ.

## Bắt đầu

Mở scene `Assets/AnimeDungeon/Scenes/MainMenu.unity`, nhấn Play. Chọn **Bắt đầu hành trình**, chọn chương đã mở, chọn Naruto, Sasuke hoặc Reze rồi **Vào trận**. Bản Windows, nếu đã build, nằm trong `Builds/HuyenVuc/HuyenVuc.exe`; giữ nguyên thư mục dữ liệu bên cạnh file EXE.

## Điều khiển

- WASD: di chuyển; chuột: xoay góc nhìn sau lưng.
- Space: nhảy. Nhấn Shift: né nhanh, tốn 15 MP; giữ Shift: chạy.
- J hoặc chuột trái: nối combo ba đòn.
- Q/E/R/F: kỹ năng riêng của từng nhân vật. Giữ Alt để hiện con trỏ, rê icon xem MP, cooldown, mô tả và sát thương thực tế. F của Sasuke là né bằng lôi thuật; Naruto và Reze có kỹ năng hồi phục.
- Esc: tạm dừng/tiếp tục. H: hướng dẫn.

## Chiến dịch và điểm nghỉ

Mỗi chương có hai đợt quái và một thủ lĩnh: Xích Nha, Dạ Chu, Hư Lôi. Sau đợt hai, chỉ dẫn khoảng cách dẫn đến khu vực boss. Không có vòng chỉ phạm vi chiêu dưới đất.

Game tự lưu điểm nghỉ khi bắt đầu đợt và khi dọn sạch đợt trước. **Tiếp tục** và **Trở lại điểm nghỉ** khởi động lại đúng đợt đã lưu, hồi đầy HP/MP và tạo lại quái của đợt đó. Game không lưu từng con quái đang đánh dở. Bắt đầu một chương qua chọn nhân vật sẽ chơi từ đợt đầu. Tiến trình mở chương cũ vẫn giữ nguyên.

Trong menu tạm dừng có tiếp tục, trở lại điểm nghỉ, cài đặt, hướng dẫn và về trang chủ. Cài đặt trong trận giữ nguyên trạng thái tạm dừng. Bản Windows hỗ trợ chế độ cửa sổ/toàn màn hình, 1600×900, 1920×1080, 2560×1440 và hai mức đồ họa.

## Những phần được kiểm tra

Các báo cáo mới ở `ReleaseFlowReport.txt`, `CampaignPlaytest_Naruto.txt`, `CampaignPlaytest_Sasuke.txt`, `CampaignPlaytest_Reze.txt`, `SasukeLocomotionReport.txt` và `SasukeLocomotion_Before.txt`. Báo cáo ghi lại kết quả thực tế, gồm kiểm tra tự động trong Unity; không thay thế đánh giá cân bằng bởi người chơi.

Ảnh trong `Screenshots/Release_*.png` và `Sasuke_Run_*.png` được render từ Unity. Phiên render dùng Direct3D11 Microsoft WARP để tránh thiếu bộ nhớ GPU. Đây không phải phép đo FPS trên GPU thật. Mip limit 1 chỉ dùng trong phiên kiểm tra, cấu hình project vẫn giữ mức gốc.

Bản Windows cũng đã được chạy riêng: mở menu, chọn Sasuke, di chuyển/dùng kỹ năng, tạm dừng, mở cài đặt và chuyển qua đủ ba map. Kết quả cùng bảy ảnh render nằm trong `StandaloneSmoke/`; phiên này chỉ kiểm tra khởi động và hiển thị, có bảo vệ nhân vật khỏi chết. Các lượt vượt chương bằng HP thực nằm trong báo cáo CampaignPlaytest. Bộ lấy mẫu animation có Animator hoạt động ở runtime để clip phát đúng ngoài Editor.

## Tài nguyên và lưu game

Model Naruto, Sasuke, Reze, các scene, prefab và nguồn tài nguyên được giữ lại. Thư mục nguồn `D:\tài nguyên mới` không bị sửa. Bản sao trước mỗi đợt thay đổi nằm trong `Backups/`.

Tên hiển thị mới không thay ID scene, skill hay các khóa PlayerPrefs cũ. Product/company ID nội bộ được giữ để dữ liệu lưu tiếp tục đọc được. Nhạc chiến đấu, ambience bổ sung và tiếng UI được tổng hợp trong project. Giấy phép font Be Vietnam Pro và Cormorant nằm trong `Assets/Art/UI/Fonts/`.
