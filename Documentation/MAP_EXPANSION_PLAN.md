# Kế hoạch thêm bốn map — phạm vi đồ án nhỏ

Ngày: 25/10/2026. Đây là bản đề xuất dựa trên tài nguyên đã có trong thư mục Assets và cấu trúc code hiện tại. Chưa mở/render scene trong Unity để đánh giá hình ảnh, vật liệu, collider hoặc khả năng đi lại. Chưa triển khai gameplay mới.

Kế hoạch này là phạm vi làm việc phù hợp đồ án, thay cho roadmap sản phẩm lớn trong DEVELOPMENT_PLAN.md ở lần trao đổi trước.

## 1. Tài nguyên đã kiểm tra

| Bộ tài nguyên | Có trong project | Cách dùng dự kiến |
|---|---|---|
| Mountain — Stylized Fantasy Environment | Assets/Holotna/Mountain; 15 prefab; Scenes/Demo.unity; thư mục _URP | Dựng một tuyến núi có nhánh phụ, tận dụng cầu, đá, cây và địa hình |
| Winter House — small village | Assets/Winter House - small village; 15 prefab; một scene mẫu | Một màn làng tuyết ngắn, có nhiệm vụ rõ và điểm nghỉ |
| Medieval Town Exteriors | Assets/MedievalTownExteriors; có gói Standard và URP, chưa có scene/prefab giải nén tại đây | Import gói URP rồi kiểm tra khả năng dựng khu phố, quảng trường và cổng |
| Low Poly Dungeon của BrokenVector | Assets/BrokenVector/LowPolyDungeon; 186 prefab; Dungeon_Demo và Dungeon_Assets | Dựng phòng/hành lang, cửa khóa, rương, nhánh phụ và phòng boss |

Không mặc định scene demo là màn chơi hoàn chỉnh. Không mặc định cửa/rương có sẵn logic tương tác. Các bộ này là cơ sở môi trường; chưa xác nhận có model boss mới phù hợp.

## 2. Cách nối vào game

Đề xuất giữ ba chương hiện tại theo ID cũ, thêm một phần truyện bốn chương phía sau: sau khi đánh bại Hư Lôi, người chơi phát hiện những tàn dư khe nứt vẫn tồn tại ở các vùng khác. Cập nhật lời kết hiện tại để mở phần tiếp nối này.

Thứ tự chơi đề xuất:

Làng cũ → Thành phố cũ → Trạm không gian cũ → Sơn Lộ → Cổ Thành → Làng Tuyết → Hầm Ngục.

Tổng cộng bảy chương. Cách nối này hạn chế thay ID của ba chương đã lưu. Về sau vẫn có thể chỉnh thứ tự bằng hệ thống ID ổn định nếu cần; chưa cần làm cho đồ án này.

Mục tiêu thêm khoảng 35–50 phút cho lượt đầu, chưa tính chết/chơi lại. Đây là mục tiêu thiết kế cần đo bằng playtest, không phải thời lượng đã đạt. Không tăng thời gian bằng đường đi trống hoặc HP quá cao.

## 3. Thiết kế từng màn

### Chương 4 — Sơn Lộ Khe Nứt

- Mục tiêu: phá hai điểm phong ấn để mở đường tới đỉnh núi.
- Tuyến chính: chân núi → vùng cầu → hai điểm phong ấn → đấu trường trên đỉnh → cổng sang Cổ Thành.
- Điểm mới: quan sát đường đi và chọn thứ tự xử lý hai mục tiêu; một nhánh nhỏ có rương và quái tinh anh tùy chọn.
- Giao tranh: quái cận chiến gây áp lực, quái đánh xa ở vị trí buộc người chơi đổi hướng tiếp cận. Chỉ đặt vị trí mà cả người chơi và AI đều tiếp cận được.
- Thủ lĩnh: dùng model địch hiện có phù hợp nhất sau audit; ưu tiên đòn lao có tín hiệu và khoảng trống phản công. Tên/visual chỉ chốt khi chọn model.
- Checkpoint: đầu map; trước boss sau khi hoàn thành hai phong ấn.
- Thời lượng mục tiêu: 8–12 phút.
- Giới hạn: chưa làm leo trèo tự do, parkour hay sát thương rơi phức tạp; có điểm đưa về an toàn nếu rơi khỏi tuyến.

### Chương 5 — Cổ Thành Bị Chiếm

- Mục tiêu: hạ hai nhóm canh giữ, thu hai ấn lệnh để mở cổng quảng trường.
- Tuyến chính: cổng ngoài → hai khu phố nối nhau → cổng trong → quảng trường boss.
- Điểm mới: có thể chọn xử lý nhóm nào trước; mở một lối tắt quay về điểm nghỉ. Một sân phụ có rương được canh bởi tinh anh.
- Giao tranh: phối hợp cận chiến và đánh xa; người chơi phải chọn mục tiêu thay vì kéo cả đàn vào một chỗ.
- Thủ lĩnh: tận dụng model và animation hiện có; khác biệt bằng chuỗi đánh có nghỉ và đợt gọi viện binh ngắn, sau khi kiểm chứng AI hoạt động trong phố.
- Checkpoint: đầu map; trước quảng trường. Retry checkpoint thứ hai giữ cổng đã mở.
- Thời lượng mục tiêu: 10–14 phút.
- Giới hạn: chỉ dùng ngoại thất; chưa thêm nội thất nhà, hệ thống hội thoại hoặc NPC nhiệm vụ riêng.

### Chương 6 — Làng Tuyết Tắt Lửa

- Mục tiêu: kích hoạt ba đèn phong ấn quanh làng; mỗi lần kích hoạt có một cuộc phục kích ngắn.
- Tuyến chính: lối vào → ba điểm trong làng → khu vực khe nứt trung tâm → mở đường xuống hầm ngục.
- Điểm mới: trình tự mục tiêu linh hoạt; một căn sân khuất có rương. Dùng ánh sáng để phân biệt điểm đã hoàn thành và điểm còn thiếu.
- Giao tranh: địch có nhịp tấn công chậm/rõ hơn nhưng trừng phạt đứng yên; kết màn bằng tinh anh mạnh hoặc mini-boss thay cho boss lớn mới.
- Checkpoint: đầu map; trước trận cuối sau khi ba đèn hoàn thành.
- Thời lượng mục tiêu: 5–8 phút, tương xứng kích thước bộ cảnh.
- Giới hạn: chưa có thanh thân nhiệt, đói rét hay trượt băng; không giảm tốc nhân vật kéo dài chỉ để tạo cảm giác lạnh.

### Chương 7 — Hầm Ngục Phong Ấn

- Mục tiêu: tìm hai mảnh ấn để mở phòng lõi và phá nguồn tàn dư khe nứt.
- Tuyến chính: phòng vào → giao lộ → hai nhánh có mảnh ấn → mở lối tắt → phòng lõi.
- Điểm mới: khám phá có mục đích, cửa khóa mở được, một phòng kho báu tùy chọn. Có chỉ dẫn đủ để quay lại cửa chính.
- Giao tranh: phòng nhỏ yêu cầu chọn vị trí; giới hạn số địch để camera và né vẫn hoạt động. Kết hợp những vai trò địch đã học ở các màn trước.
- Boss cuối: model có sẵn, hai giai đoạn hành vi vừa phải; giai đoạn hai thay nhịp/chuỗi chiêu thay vì chỉ tăng máu. Chốt theo animation thực có.
- Checkpoint: đầu map; tại cửa phòng lõi sau khi thu hai mảnh ấn.
- Thời lượng mục tiêu: 12–16 phút.
- Giới hạn: map dựng sẵn, chưa sinh ngẫu nhiên; chỉ thêm bẫy nếu vòng chơi chính đã hoàn chỉnh.

## 4. Phần dùng chung cần làm, giữ nhỏ

1. Điểm tương tác chung: hiển thị lời nhắc, nhấn phím/nút tương tác; dùng cho phong ấn, đèn, cửa và rương. PC và touch gọi cùng hành động.
2. Theo dõi mục tiêu theo map: ID mục tiêu, đã hoàn thành/chưa hoàn thành, bộ đếm trên HUD; hoàn thành mở cửa hoặc kích hoạt trận cuối. Không xây quest framework tổng quát.
3. Encounter theo khu vực: nhóm địch bắt đầu khi vào vùng hoặc tương tác; optional encounter không chặn mục tiêu chính.
4. Checkpoint theo map: lưu điểm nghỉ và snapshot mục tiêu tương ứng. Địch thường ở khu checkpoint có thể tạo lại; cửa đã mở và rương một lần phải tuân theo chính sách lưu được định nghĩa rõ.
5. Phần thưởng: vàng/tinh chất/nâng cấp theo hệ thống đang có; chưa thêm crafting, rarity, cây kỹ năng mới. Khóa ID rương để tránh nhận nhiều lần ngoài chủ đích.

Rương phụ nên tạo lựa chọn: bỏ qua để đi nhanh hoặc đánh tinh anh để có tài nguyên nâng cấp. Không đặt phần thưởng bắt buộc trong nhánh được gọi là tùy chọn.

## 5. Những chỗ code hiện tại cần sửa khi triển khai

- CampaignProgress: danh sách scene/title/location/description, các clamp tối đa 2, testWaves[3], lưu/unlock/complete. Phân biệt giới hạn chương và giới hạn nhân vật; nhân vật vẫn là ba.
- DungeonUI.Campaign và dữ liệu ngôn ngữ: đang dựng ba thẻ cố định và hiển thị /3. Chuyển thành danh sách cuộn bảy chương, giữ thumbnail và trạng thái mở khóa.
- GameIdentity: tên boss, mục tiêu, lời thắng và câu giới thiệu đang cố định ba chương. Bổ sung nội dung và sửa lời kết chương ba.
- StageLayout: Range(0,2), checkpoint/tuyến đi và thông số địch. Tách tuning HP/damage theo map vì công thức tăng theo chapter hiện tại có thể làm màn mới quá dài.
- DungeonGame/DungeonCampaign/DungeonSession: hiện dựa wave, cổng theo tọa độ z, giới hạn map hình chữ nhật và vị trí checkpoint theo z. Map nhiều nhánh/độ cao cần trigger và Transform đặt trong scene cho spawn/checkpoint/boss; không chỉ nối thêm scene vào array.
- EnemyRoster và hành vi boss: rà các nhánh LevelIndex == 1/2 và lựa chọn hành vi theo chương; chọn bộ địch/boss cho màn mới rõ ràng, tránh tự rơi vào bộ hành vi cũ không phù hợp.
- Save: giữ khóa và ID ba chương cũ; bổ sung dữ liệu objective/chest có version. Save cũ sau khi clear chương ba mở được chương bốn; không tự mở toàn bộ bảy chương.
- Build Settings/BuildRelease: thêm scene mới qua danh sách campaign; thử build standalone sau tích hợp.

Chỉ sửa những điểm cần để hỗ trợ bốn màn; chưa tái cấu trúc toàn bộ dự án.

## 6. Thứ tự làm để kiểm chứng sớm

1. Kiểm tra scene demo trong Unity, bản URP của Medieval Town, shader/material, scale/collider, camera và đường đi. Tạo scene gameplay riêng trong Assets/AnimeDungeon/Scenes, giữ nguyên bản tài nguyên gốc.
2. Làm một bản Hầm Ngục nhỏ: 3–5 phòng, một cửa khóa, một mảnh ấn, một rương và một trận cuối. Dùng nó để hoàn thiện tương tác/mục tiêu/checkpoint. Đây là map thử đầu tiên về kỹ thuật, dù nằm cuối thứ tự câu chuyện.
3. Làm Sơn Lộ với hai mục tiêu và địa hình cao thấp. Kiểm chứng movement/AI không bị logic z và giới hạn cũ cản trở.
4. Làm Cổ Thành sau khi xác nhận tài nguyên import; dùng lại mục tiêu/cửa/rương.
5. Làm Làng Tuyết ngắn; dùng lại interaction và encounter, tập trung không khí và nhịp chơi.
6. Hoàn thiện Hầm Ngục cuối, nối bảy chương, chỉnh thưởng/độ khó/lời kết và build demo đồ án.

Mỗi map bàn giao theo thứ tự: đi hết tuyến được → mục tiêu/cửa/quái hoạt động → checkpoint đúng → chỉnh cảnh/ánh sáng/âm thanh → chơi thử trong bản build. Ước lượng chi tiết sau bước 1 và map thử; chưa chốt lịch khi chưa thấy scene chạy thực tế.

## 7. Điều kiện một map được xem là hoàn thành

- Có điểm đầu, mục tiêu rõ, điểm nghỉ, trận kết và cổng sang màn tiếp theo.
- Chơi được với cả ba nhân vật; mọi mục tiêu bắt buộc đều tiếp cận được.
- Không kẹt camera/nhân vật/AI ở cửa, cầu, dốc và hành lang trong tuyến thử.
- Chết, retry, về menu, thoát/mở lại vẫn đúng checkpoint và trạng thái mở cửa.
- Không farm lại rương một lần bằng retry/load; optional enemy không ngăn hoàn thành.
- HUD/menu chương hiển thị đúng; save ba chương cũ vẫn tiếp tục được.
- Mỗi màn có một cơ chế/nhiệm vụ khác biệt; thời lượng đạt bằng giao tranh và khám phá có ý nghĩa.
- Có ít nhất một lượt chơi thật bằng HP thường trong bản build và ghi lại lỗi còn tồn.

Phạm vi ưu tiên: bốn map chơi trọn vẹn, tương tác đơn giản, khác biệt nhiệm vụ và sử dụng lại tài nguyên combat. Nhân vật mới, multiplayer, chế tạo đồ, thế giới mở và hệ thống sinh tồn để ngoài đợt này.
