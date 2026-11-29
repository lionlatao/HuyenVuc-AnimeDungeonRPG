# Kế hoạch sửa chữa chuyên sâu — Huyền Vực: Khe Nứt Thời Không

Ngày khảo sát: **26/10/2026**. Phạm vi: dự án Unity tại `D:\Unityhub\MazeEscape\AnimeDungeonRPG` và bản Windows `Builds/HuyenVuc`.

Định hướng theo trao đổi: còn nhiều thời gian trước khi nộp đồ án; ưu tiên sửa nền tảng, tạo bằng chứng kỹ thuật và nâng chất lượng trải nghiệm. Lịch dưới đây tính theo năng lực thực hiện, chưa gắn hạn nộp.

Tài liệu này là kế hoạch mới cho hiện trạng **7 chương, 3 nhân vật, 21 kỹ năng, bản 0.4.1**. `DEVELOPMENT_PLAN.md` ngày 25/10 còn nhiều giả định ba chương; chỉ dùng làm lịch sử tham khảo khi hai tài liệu khác nhau.

## 1. Kết luận và mục tiêu

Dự án đã có khối lượng nội dung đáng kể: chiến dịch, checkpoint, ba bộ kỹ năng, combo, finisher, AI, hành trang, cửa hàng và UI cảm ứng. Điểm cần đầu tư trước là khả năng kiểm chứng chất lượng và tính nhất quán giữa các hệ thống. Thêm bản đồ hoặc nhân vật lúc này sẽ làm tăng số tổ hợp phải sửa và kiểm thử.

Mục tiêu bản nghiệm thu đề xuất:

- Chơi trọn bảy chương trên Windows bằng cả ba nhân vật; tiếp tục, chết, retry và chuyển chương đúng hợp đồng lưu.
- Combat có phản hồi rõ, thao tác ổn định, né tránh được đòn đã báo hiệu; từng kỹ năng có vai trò và thông số giải thích được.
- Mỗi chương có mục tiêu dễ hiểu và khác biệt về nhịp chơi; không có lỗi buộc khởi động lại để đi tiếp.
- Save và bộ test tách biệt; lỗi có thể tái hiện; build, báo cáo và phiên bản mã đối chiếu được.
- Có số đo hiệu năng trên phần cứng xác định và tài liệu đủ để trình bày kiến trúc, kiểm thử, kết quả trước/sau khi bảo vệ.

Giữ Unity **6000.3.26f1**, URP **17.3.0**, Input System **1.20.0** trong giai đoạn ổn định. Windows là nền tảng nghiệm thu mặc định. Android, gamepad và nhân vật mới là nhánh tùy chọn sau khi các mốc cốt lõi đạt yêu cầu.

## 2. Cách đọc bằng chứng

Lần khảo sát này đã đọc mã nguồn, cấu hình, log, báo cáo lưu sẵn và xem ảnh runtime đã lưu. **Chưa chạy Unity, chưa chạy lại EXE, chưa build mới và chưa đo FPS**. Các phát hiện dưới đây phân biệt ba loại:

- **Xác nhận trong mã:** điều kiện, phép tính hoặc luồng ghi dữ liệu nhìn thấy trực tiếp; có thể lập ca hồi quy cụ thể.
- **Bằng chứng lưu sẵn:** kết quả của lần chạy trước; có giá trị trong phạm vi phương pháp được ghi, chưa chứng minh mã và binary hiện tại hoàn toàn đồng nhất.
- **Cần xác minh runtime:** nguy cơ hoặc đánh giá chất lượng cần tái hiện/chơi thử/đo đạc trước khi kết luận là lỗi.

| Bằng chứng hiện có | Điều có thể kết luận | Điều chưa được chứng minh |
|---|---|---|
| `ReleaseBuildReport.json`: Succeeded, 0 errors, 2 warnings, 269.932.097 byte, khoảng 111,5 giây | Đã có một lần build thành công được lưu | Không có commit/hash/version/thời gian trong chính report để xác minh tương ứng nguồn–build |
| `StandaloneSmoke/Combat041/StandaloneSmokeReport.json`: passed, 7 scene, 14 ảnh | Lần smoke test đó tải được các scene và chụp các trạng thái đã định | Không xác nhận thắng đủ chương bằng thao tác thật; code bật `game.testing=true` |
| `CombatPresentation/VisualReport.txt`: 375 checks, 21 kỹ năng, 9 đòn combo, 90 ảnh | Bộ kiểm tra runtime/pose/VFX có độ bao phủ đáng kể trên mục tiêu đứng yên | Không xác nhận cân bằng, né tránh, đánh mục tiêu chạy hoặc trải nghiệm người mới |
| `ExpansionReviewReport.txt` | Có kiểm tra mục tiêu, cổng, checkpoint, rương và finisher | Test dùng teleport và sát thương cưỡng bức; chưa là lượt chơi tự nhiên |
| `ExpansionNavigationReport.txt` | Có tuyến capsule trên lưới tĩnh 2 m tới các điểm chính chương 4–7 | Chưa xác nhận controller đi xuyên suốt với AI, camera, nhảy và va chạm động |
| Các ảnh smoke và combat | Có cơ sở đánh giá bố cục và tư thế tại thời điểm chụp | Ảnh tĩnh không đánh giá được độ mượt, độ trễ điều khiển hay FPS |

Ảnh và báo cáo render ghi **Microsoft Basic Render Driver / WARP**. Đây không phải benchmark GPU mục tiêu. Thời gian EXE mang ngày 17/10 không đủ để kết luận build cũ: `HuyenVuc_Data/Managed/Assembly-CSharp.dll` có thời gian sửa ngày 26/10, phù hợp lần build gần nhất; cần manifest/hash để xác minh chắc chắn.

## 3. Phát hiện và thứ tự xử lý

P0: chặn hoàn thành game, crash, hỏng/mất save thực tế. P1: ảnh hưởng độ tin cậy của kiểm thử hoặc chức năng chính. P2: chất lượng, khả năng bảo trì và trình bày. P3: mở rộng. **Chưa xác nhận một P0 runtime mới trong lần khảo sát này**; nếu baseline phát hiện P0 thì đưa lên trước toàn bộ backlog.

| ID | Mức | Bằng chứng và tác động | Hướng sửa / điều kiện hoàn thành |
|---|---|---|---|
| QA-01 | P1 | `CampaignProgress.BeginTest()` dùng `Array.Clear(testWaves,0,3)` trong khi `testWaves` dài bằng 7 scene. Dữ liệu đợt ở index 3–6 có thể tồn tại qua lần BeginTest tiếp theo trong cùng runtime | Xóa toàn mảng; test ghi dữ liệu chương 4–7 rồi bắt đầu profile test mới phải về mặc định |
| QA-02 | P1 | `SkillLoadout.At/Equip` đọc/ghi PlayerPrefs trực tiếp; `CombatInventory` đọc trang bị thật, `ToggleEquipment` vẫn ghi trong TestMode. `Buy/Drink/Award` lại bị chặn | Cùng một SaveRepository cho profile thật và profile test in-memory; test phải thực hiện mua/uống/đổi đồ được trong sandbox và không đổi dữ liệu thật |
| QA-03 | P1 | `CampaignVerify.ProcessVictory` còn `Mathf.Min(2,chapter+1)` và `Enumerable.Range(1,3)`. Luồng hiện tại có chương tiếp sau chương 3 nên assertion cũ không còn khớp | Tách kịch bản ba chương wave và bốn chương objective; dùng dữ liệu chapter; chạy campaign liên tục 1→7 |
| QA-04 | P1 | `GamePreferences` có bộ đệm test nhưng `BeginTest()` không reset; `TouchPresentation` vẫn đọc PlayerPrefs thật. Kết quả còn phụ thuộc cấu hình máy/profile | Reset test context tập trung; preset input/quality/audio/trang bị/seed rõ ràng; hai lần chạy từ cùng fixture cho kết quả tương đương |
| DATA-01 | P1 | Campaign, objective, chest, tiền, kỹ năng nằm ở nhiều khóa PlayerPrefs; ví dụ mở rương ghi Chest trước rồi mới Award. Chưa có snapshot/backup và giao dịch chung | SaveData có schema, validation, backup, migration; cập nhật trạng thái rương và phần thưởng trong cùng snapshot; kiểm thử gián đoạn ghi |
| RPG-01 | P1 | Giáp dùng `Max(.65,1-level*.04)`: +9 đã chạm trần giảm 35%; +10 trở đi vẫn mua được nhưng không thêm phòng thủ. UI cửa hàng vẫn ghi mỗi lần -4% | Giới hạn cấp hoặc thiết kế lại đường cong; hiển thị lợi ích trước/sau đúng; không trừ tiền khi đã đạt tối đa |
| RPG-02 | P1 | Vũ khí tăng tuyến tính không giới hạn; tinh chất được nhận/hiển thị nhưng tìm trong runtime chưa thấy đường tiêu | Chốt progression theo 7 chương, giới hạn nâng cấp, bảng nguồn–tiêu; bổ sung công dụng có thiết kế hoặc bỏ phần tinh chất chưa dùng khỏi trải nghiệm |
| UI-01 | P2 | `InventoryScreen` luôn ghi “đang trang bị” kể cả khi đã tháo; text vũ khí hiển thị mức tăng tiềm năng thay vì trạng thái hiệu lực | Dùng view model phản ánh equipped và chỉ số thực; test trước/sau tháo đồ |
| ENG-01 | P1 | `git rev-parse` xác nhận thư mục chưa thuộc Git repository. Có nhiều backup thủ công | Tạo Git phù hợp Unity, theo dõi `.meta`, bỏ Library/Temp/Logs khỏi nguồn; xác minh khôi phục được trước refactor |
| ENG-02 | P2 | `DungeonGame` partial chia sẻ input, enemy state, damage, session, scene load và save; mã nhiều lệnh trên một dòng | Định dạng trước theo thay đổi riêng; tách trách nhiệm từng phần và giữ facade để bảo toàn scene references |
| ENG-03 | P2 | Có Input Actions asset nhưng `DungeonGame.Update` đọc Keyboard/Mouse trực tiếp; touch gọi đường riêng | Chuyển sang lớp action chung cho move/look/attack/dodge/skill/interact; kiểm thử focus, pause và UI chặn gameplay |
| PERF-01 | P2 | `CombatHit.Sweep` tạo `foes.ToArray()` trong đường đánh; UI Rebuild hủy toàn bộ con; VFX và sampler tạo object ở runtime | Đây là ứng viên profiling, chưa phải bằng chứng chậm. Đo allocations/spikes trước rồi cache/pool tại điểm có lợi |
| REL-01 | P1 | Report build ít metadata; thư mục giao có `AnimeDungeonRPG_BurstDebugInformation_DoNotShip`; build tại thư mục dùng lại | Build vào staging sạch, tạo manifest/hash/check report, chỉ đóng gói file runtime cần thiết; smoke lại gói cuối |
| DOC-01 | P2 | Kế hoạch cũ đặt scope 3 chương và 9 tổ hợp; code/report hiện tại đã là 7 chương | Đồng bộ scope, guide và ma trận 21 tổ hợp; đánh dấu rõ phạm vi của báo cáo lịch sử |

Nguồn trực tiếp: `Scripts/CampaignProgress.cs`, `SkillLoadout.cs`, `CombatInventory.cs`, `GamePreferences.cs`, `TouchPresentation.cs`, `ExpansionStage.cs`, `DungeonUI.CombatMenus.cs`, `DungeonGame.cs`, `CombatHit.cs`; `Editor/CampaignVerify.cs`, `BuildRelease.cs`. Các đường dẫn này nằm dưới `Assets/AnimeDungeon/`.

### Những vấn đề phải kiểm chứng trước khi gắn nhãn lỗi

1. **AI mắc góc hoặc không tới được người chơi:** hiện đuổi trực tiếp, tách đám đông và tránh tường cục bộ; chưa thấy đường tìm lộ trình toàn cục trong luồng này. Dùng tuyến có góc chữ L, cửa hẹp, bậc thang và nhiều quái để xác nhận. Chỉ đưa NavMesh/path planner vào nơi topology đòi hỏi.
2. **Hit và khóa mục tiêu:** kiểm tra đánh quái thấp, quái lớn, mục tiêu sau góc, đang nhảy/chạy và tốc độ khung hình thấp. `FindCombatTarget` ưu tiên locked target theo khoảng cách trước nhánh kiểm tra che khuất; cần chốt chính sách khóa khi mất tầm nhìn và kiểm tra đường gây sát thương cuối.
3. **Đồng hồ hành động:** 0.4.1 đã có shared action time, hitstop, pose và cancel. Tiếp tục kiểm tra trong giao tranh thật, không mặc định sửa lại toàn bộ phần đã đạt test.
4. **Vòng đời trận đấu:** death, pause, shop, retry, finisher, skip, mất focus và load scene có các đường xử lý riêng. Cần xác minh không còn coroutine, projectile, DOT, clone, trail hoặc loot từ lượt trước tác động lượt mới.
5. **Save/checkpoint:** retry hồi đầy HP/MP và khôi phục wave/objective là hành vi đang được mô tả, không phải tự thân là lỗi. Cần quyết định phần thưởng từ quái được lặp khi retry và tính chất rương một lần mỗi profile hay mỗi lượt.
6. **Hình ảnh:** trong ảnh `Standalone_Sasuke_Play`, nhãn HP quái chồng khi tụ gần và hướng dẫn trên nền trời có độ tương phản thấp. Ảnh chương 7 khá tối, bề mặt lặp và vùng đi lại rộng trống; cần kiểm tra thêm khi di chuyển và trên cấu hình chuẩn trước khi chỉnh ánh sáng/layout.

## 4. Lộ trình thực hiện có cổng nghiệm thu

Ước lượng cho một người có kinh nghiệm làm gần toàn thời gian; mỗi ngày công khoảng 6 giờ tập trung. Tổng **54–75 ngày công**, cộng khoảng 20% dự phòng tương đương **13–18 tuần**. Nếu chỉ dành 15 giờ/tuần, riêng khối lượng cơ sở tương đương khoảng 22–30 tuần, chưa tính dự phòng. Đây là dải lập kế hoạch; cập nhật sau baseline và sau mốc combat.

| Mốc | Ngày công | Công việc và sản phẩm bàn giao | Cổng nghiệm thu |
|---|---:|---|---|
| M0 — Baseline và kiểm soát thay đổi | 3–4 | Git/snapshot, inventory scene–skill–asset, build manifest, bug register, cấu hình máy test | Có bản tham chiếu khôi phục được; nguồn/build/report đối chiếu; lỗi được tái hiện và phân mức |
| M1 — Bộ test đáng tin cậy | 5–7 | Sửa QA-01…04; profile test hoàn chỉnh; cập nhật campaign tests 7 chương; phân suite | Không test nào làm đổi profile thật; toàn bộ 7 chương được reset; fixture trang bị và kỹ năng cố định |
| M2 — Save và vòng đời game | 7–9 | Save schema/migration/backup; session transitions; run ownership; death/retry/load regression | Không mất/lặp thưởng ngoài hợp đồng; continue đúng sau mở lại app; không đối tượng lượt cũ tác động lượt mới |
| M3 — Combat, animation và AI | 10–14 | Hợp đồng kỹ năng, input/camera, hit/dodge/cancel, AI/navigation, boss recovery/phase | Ma trận combat đạt; đòn báo hiệu có thể né; không kẹt AI/target/camera trên tuyến bắt buộc |
| M4 — Bảy chương và progression | 10–14 | Pacing/encounter, objective guidance, kinh tế, tutorial, playtest người mới | 21 tổ hợp hero×chapter có luồng hoàn thành; người mới hiểu mục tiêu; progression không có nâng cấp vô tác dụng |
| M5 — Hình ảnh, UI và âm thanh | 7–10 | Lighting chuẩn, đọc tình huống combat, typography, health labels, VFX/audio mix, accessibility | HUD rõ ở độ phân giải mục tiêu; hiệu ứng không che đòn; trạng thái đồ/skill/quest khớp runtime |
| M6 — Hiệu năng và độ bền | 7–10 | CPU/GPU/GC/memory traces, sửa bottleneck, cache/pool, soak và vòng chuyển scene | Đạt ngân sách trên máy đã chọn; không tăng object/memory vô hạn; không có exception trong tuyến nghiệm thu |
| M7 — Đóng gói và hồ sơ bảo vệ | 5–7 | Release candidate, test máy sạch, tài liệu kiến trúc, kết quả, video demo, danh mục asset | Build phát hành khớp hash/report; không P0/P1 tồn đọng trong scope; demo độc lập chạy được |

Đường phụ thuộc: **M0 → M1 → M2 → M3 → M4 → M6 → M7**. Chuẩn bị art/UI của M5 có thể làm xen kẽ sau khi khóa tỉ lệ nhân vật, camera và hành vi kỹ năng; nghiệm thu cuối cần baseline đồ họa đã cố định. Mobile chỉ bắt đầu sau M6 nếu vẫn thuộc mục tiêu đồ án.

## 5. Thiết kế sửa nền tảng

### 5.1. Save và profile test

- Tạo `SaveData` gồm `schemaVersion`, campaign unlock/completion, checkpoint theo chương/hero, objective state, chest claims, inventory, equipment và skill loadouts. Dùng ID ổn định, tách khỏi tên hiển thị/scene index ở ranh giới dữ liệu mới.
- Tách preferences khỏi tiến trình chơi. Quyết định rõ thông số nào lưu theo profile, theo máy, hoặc chỉ theo run.
- Dùng `ISaveRepository` hoặc abstraction nhỏ tương đương: file repository cho người chơi, in-memory repository cho tests. Mọi đọc/ghi phải đi qua cùng đường nghiệp vụ; tránh chặn Buy/Drink trong test khiến không thể test tính năng thật.
- Import PlayerPrefs cũ một lần theo migration có version. Không đổi company/product ID trong quá trình chuyển. Giữ bản dữ liệu cũ và backup cho tới khi bản mới đọc thành công qua lần khởi động kế tiếp.
- Ghi snapshot vào file tạm cùng thư mục, validate và thay thế file chính theo cơ chế được kiểm thử trên Windows; giữ bản tốt gần nhất. Chốt chính sách khi ghi thất bại, thiếu dung lượng hoặc schema mới hơn phiên bản game.
- Nhận rương là một transaction trạng thái + phần thưởng. Dùng ID thưởng để ngăn nhận trùng khi load/retry; kiểm thử thao tác đóng app ở các ranh giới quan trọng.
- Checksum dùng để phát hiện dữ liệu lỗi, không coi là bảo vệ chống sửa save. Chọn mức giải pháp phù hợp game offline và đồ án.

Ca nghiệm thu tối thiểu: profile mới; save ba chương cũ; save bảy chương; thiếu field; chỉ số âm/quá lớn; file hỏng/cắt ngắn; backup hợp lệ; đóng app khi ghi; nhận rương rồi retry; tiếp tục chương 4–7 giữa các mục tiêu; hoàn thành chương cuối; hai lần chạy test liên tiếp.

### 5.2. Session và vòng đời đối tượng

Trước hết viết bảng transition hợp lệ cho Menu/Chapters/Select/Loading/Play/Pause/Settings/Help/Skills/Inventory/Shop/Finisher/Win/Lost. Với mỗi trạng thái ghi rõ input được nhận, mô phỏng có dừng, cursor, camera, audio và nơi quay về.

Tách dần `SessionController`, `SceneTransitionService`, `PlayerCombat` và `EncounterDirector` khỏi `DungeonGame`; tên lớp có thể điều chỉnh khi triển khai. Giữ `DungeonGame` làm facade trong giai đoạn chuyển để không phá serialized references của bảy scene. Mỗi thay đổi chỉ tách một trách nhiệm và chạy lại regression liên quan.

Mỗi run có `runId` hoặc owner context. Projectile, clone, DOT, loot và VFX dài hạn phải kết thúc khi owner/run không còn hợp lệ. Tập trung reset cooldown, combo buffer, hitstop, target, touch input, coroutine và time scale vào vòng đời bắt đầu/kết thúc đã định nghĩa; không dựa hoàn toàn vào thứ tự Destroy cuối frame.

Không ép một state machine khổng lồ cho cả UI và hành động combat. Trạng thái session và trạng thái hành động nhân vật có vòng đời riêng, trao đổi qua giao diện nhỏ.

### 5.3. Dữ liệu và khả năng bảo trì

- Định dạng C# để mỗi nhánh và side effect đọc được; tách commit định dạng khỏi sửa hành vi.
- Tạo catalog chapter thống nhất scene ID, objective type, enemy roster, boss và save rules; giữ migration cho các index cũ.
- Validate catalog skill ở Editor: ID không trùng, icon/clip tồn tại, chi phí không âm, timeline hợp lệ, cancel/interrupt nằm trong khoảng thiết kế, unlockChapter hợp lệ.
- Đổi chuỗi product tùy ý thành ID/enum được validate ở ranh giới shop; từ chối item không tồn tại và không ghi khóa PlayerPrefs tùy ý.
- Thêm asmdef khi ranh giới module đã rõ và có lợi cho build/test. Không biến refactor thành công việc viết lại toàn game.

## 6. Combat và AI: phạm vi sửa cụ thể

### 6.1. Hợp đồng cho toàn bộ kỹ năng

Lập bảng cho mỗi skill trong catalog thực: hero/ID, unlock, slot mặc định, MP, cooldown, windup–active–recovery, cancel/interrupt, hit count, damage/heal/buff, projectile/DOT/clone lifetime, target rule và animation/VFX/SFX.

Ma trận hành vi:

- Chạy được ở khoảng cách gần/xa, mục tiêu thấp/cao, có/không khóa, có/không vật cản, trúng/hụt.
- MP trừ một lần khi nhận cast; cooldown bắt đầu theo hợp đồng; bấm dồn không nhân đôi cast; đổi loadout không né cooldown ngoài thiết kế.
- Combo buffer, cancel và dodge có cửa sổ định nghĩa rõ; pause/hitstop không làm sai thời điểm tiếp xúc; interruption không phát damage muộn trái thiết kế.
- Ném bom/projectile/DOT/phân thân tiếp tục hay bị hủy sau khi chủ bị đánh phải có chính sách riêng, không gộp mọi loại thành một hành vi.
- Kiếm/cung/hiệu ứng bám tay giữ tỉ lệ; chân không trượt quá mức; recovery trở về tự nhiên; không tích lũy lệch pose qua nhiều lần cast.
- Có test frame step 30/60/120 FPS và frame bị trễ để phát hiện bỏ lỡ active window hoặc giảm số lần phát multi-hit ngoài ý muốn.

0.4.1 đã giải quyết nhiều vấn đề clip kiếm, timeline, IK và scale attachment. Giữ phần đạt yêu cầu, ưu tiên phần còn lộ lỗi trong giao tranh động. Chỉ thay animator/retarget pipeline nếu profiling và visual review chứng minh cần thiết.

### 6.2. Input và camera

Một lớp action chung phục vụ PC và touch. Bindings hiển thị trong HUD/help lấy từ cùng nguồn. Ưu tiên mouse look, Alt cursor, nhảy, dodge, tương tác, pause và chọn skill; remap/gamepad triển khai sau khi hành vi cơ bản ổn định nếu chọn vào scope.

Kiểm thử camera sát tường/góc hẹp, lên dốc, sau vật thể, khóa quái cao/thấp, mục tiêu chết hoặc khuất, đổi chương, finisher/skip và mất focus. Dùng camera collision và mục tiêu nhìn nhất quán để giảm giật; thêm tùy chọn giảm rung và giảm chớp.

### 6.3. Enemy và boss

- Phân vai quái cận chiến, tầm xa, elite; kiểm thử khoảng cách dừng, cooldown, khoảng quay người và đám đông.
- Thêm đo tiến triển di chuyển; nếu mắc kẹt thì chọn đường thay thế/quay về hợp lệ. Không teleport quái vào người chơi để che lỗi navigation.
- Kiểm tra boss charge trước tường, khoảng né, hit volume, phản ứng sau trúng/hụt; tránh damage xuyên tầng hoặc sai chiều cao.
- Boss hiện dùng ba pattern chung qua `BossStyle` và khác thông số/hiệu ứng. Thiết kế thêm khác biệt có giá trị chơi: một phase hoặc quy tắc áp lực riêng cho mỗi nhóm boss trước khi thêm nhiều đòn mới.
- Các đòn nguy hiểm cần windup đọc được qua cơ thể/âm thanh/hiệu ứng, recovery đủ phản công. Việc né thành công phải kiểm chứng được bằng HP thực.

## 7. Nội dung, kinh tế và chất lượng hình ảnh

### 7.1. Vai trò đề xuất cho bảy chương

Đây là mục tiêu thiết kế cần thử nghiệm, chưa phải mô tả tất cả hành vi đã có.

| Chương | Trọng tâm chỉnh sửa |
|---|---|
| 1 — Ngôi Làng Sụp Đổ | Tutorial qua hành động: đánh, né, skill, lock; encounter dễ đọc; giới thiệu checkpoint |
| 2 — Thành Phố Vọng Âm | Áp lực vị trí, né projectile và thay đổi tuyến ngắn; giảm cảm giác lặp của hai wave |
| 3 — Trạm Tinh Giới | Kết hợp vai trò enemy và nhịp boss; kiểm tra lần đầu người chơi cần quản lý MP |
| 4 — Sơn Lộ Khe Nứt | Chuyển sang objective, địa hình và chỉ dẫn cổng; làm rõ thời điểm tương tác |
| 5 — Cổ Thành Bị Chiếm | Không gian chiến đấu quanh mục tiêu, lựa chọn tiếp cận và rương phụ |
| 6 — Làng Tuyết Tắt Lửa | Dùng đèn đã thắp làm mốc tiến trình nhìn thấy; tạo nhịp nghỉ giữa các encounter |
| 7 — Hầm Ngục Phong Ấn | Kiểm tra kỹ năng đã học, khả năng đọc đường và cao trào; kết thúc rõ và tương xứng |

Đo thời lượng từ playtest trước khi đặt tổng thời gian chiến dịch. Mỗi chapter cần tuyến bắt buộc, tuyến phụ, điểm dễ lạc, checkpoint và kịch bản cứu kẹt. Hoàn thành 21 tổ hợp không đồng nghĩa phải thực hiện 21 lượt campaign dài: cần 21 ca hero×chapter và ít nhất một lượt campaign liên tục cho từng hero trên profile sạch.

### 7.2. Kinh tế

Lập bảng thưởng bắt buộc/phụ, giá bình, chi phí cấp vũ khí/giáp, mức tăng thực, trạng thái tối đa và nguồn tinh chất. Chốt chính sách farm/retry để không làm lệch progression ngoài ý muốn.

Thử ba kiểu người chơi: chỉ làm tuyến chính; thu phần lớn rương/phụ; chết/retry nhiều lần. Từng kiểu đều phải có phương án hoàn thành hợp lý. Nếu tinh chất chưa có vòng sử dụng hữu ích, bỏ khỏi UI trước rồi bổ sung khi đã có thiết kế, không duy trì tiền tệ chỉ để tăng số hệ thống.

### 7.3. Hình ảnh, UI và âm thanh

- Chọn một chuẩn ánh sáng/toon–stylized để gắn model anime, quái và môi trường; khóa exposure/contrast trước khi chỉnh từng map.
- Ưu tiên silhouette nhân vật/quái, hướng nhìn, hit flash và telegraph. VFX mạnh cần phân tầng độ sáng để vẫn thấy đòn đối thủ.
- Health labels có cơ chế giảm chồng, giới hạn khoảng cách, ưu tiên mục tiêu đang khóa/đang đánh; kiểm tra quái đứng thành cụm.
- Hướng dẫn HUD có nền/độ tương phản phù hợp; tooltip đủ lớn; pause/settings/help/skillbook không cắt chữ ở các độ phân giải nghiệm thu.
- Trạng thái “đang trang bị”, khóa skill, MP/cooldown, objective và phần thưởng dùng cùng dữ liệu gameplay, tránh chuỗi mô tả sai.
- Kiểm tra tiếng vung/va chạm, âm báo đòn boss và âm lượng nhiều nguồn đồng thời. Dùng mixer/giới hạn voice nếu phép đo và nghe thử cho thấy chồng tiếng.
- Ghi nguồn asset/font/audio/icon và điều kiện sử dụng trong danh mục đồ án; xác minh riêng các tài nguyên chưa có hồ sơ nguồn khi chuẩn bị bàn giao.

## 8. Chiến lược kiểm thử và ngân sách hiệu năng

### 8.1. Phân bộ kiểm tra

| Bộ | Phương pháp | Tiêu chí |
|---|---|---|
| Data/EditMode | Save migration/validation, shop, loadout, catalog | Kết quả xác định, chạy nhanh, không đọc/ghi profile thật |
| PlayMode logic | Session transitions, combat contract, objective/gate/chest, cleanup | Ghi rõ fixture, seed và mọi can thiệp test |
| Navigation | Controller đi theo tuyến bắt buộc với collision thật | Đạt tất cả mục tiêu; bổ sung trường hợp có enemy động |
| Standalone smoke | Menu, chọn hero, tải 7 scene, pause/settings, cast | Chạy trên đúng gói định phát hành; log/report khớp manifest |
| Gameplay | 21 hero×chapter, 3 lượt campaign xuyên suốt, HP thật | Không teleport/ép damage/bảo vệ HP trong lượt đánh giá khả năng hoàn thành |
| Người mới | 3–5 người chưa biết game, quan sát độc lập | Ghi chỗ không hiểu mục tiêu, thao tác, chết, lạc và bỏ cuộc; thử lại sau sửa |
| Soak/regression | 60 phút chơi hỗn hợp, 20 vòng retry/chuyển scene | Không exception, không mất save/softlock; object/memory sau ổn định không tăng không giới hạn |

Test có teleport, mục tiêu đứng yên hoặc bảo vệ HP vẫn hữu ích cho kiểm tra luồng/presentation. Report phải ghi phạm vi đó và không dùng kết quả thay cho gameplay test.

Ma trận save/session bắt buộc: pause→settings/help→back; skills/inventory/shop→back; mất focus/Alt-Tab; chết giữa cast/projectile/DOT; retry tại wave/objective/boss; return menu; quit/relaunch; finisher xem hết/skip; chuyển tiếp 1→7; replay sau hoàn thành. Lặp các trường hợp chính trên build Windows.

### 8.2. Hiệu năng

Chọn ít nhất một máy nghiệm thu chính và một máy yếu hơn, ghi CPU/GPU/RAM/driver/OS/resolution/quality. Dùng Development Build để tìm nguyên nhân và release build để xác nhận kết quả. Khóa preset, tuyến đi và số enemy trước mỗi phép so sánh.

Mục tiêu đề xuất cần chốt sau baseline:

- 1080p trên máy chính: phần lớn thời gian 60 FPS, P95 frame time ≤16,7 ms, P99 ≤33,3 ms trên tuyến gameplay đã warm-up; báo cáo loading riêng.
- Máy yếu hơn: preset được chọn đạt P95 ≤33,3 ms. Không tuyên bố cấu hình tối thiểu trước khi thử phần cứng đại diện.
- Không cấp phát GC do vòng update nền của code game sau warm-up; allocations do burst skill/UI được đo và có ngân sách riêng. Không dùng “0 GC toàn game” làm mục tiêu thiếu cơ sở.
- Memory/object counts ghi tại đầu, sau các lần load và sau warm-up. Phân biệt cache hữu hạn, độ trễ GC và leak thực tế trước khi đặt ngưỡng MB.

Theo dữ liệu profile, xem xét lần lượt: retarget/sampler theo actor; vòng lặp enemy và hit query; VFX/particle/line; realtime lights/shadows; UI rebuild/font/layout; texture/mipmap; synchronous Resources load. Chỉ pool/cache thứ có tác động đo được và test reset trạng thái pooled object.

## 9. Sprint đầu tiên: 10 ngày làm việc

| Ngày | Việc cụ thể | Kết quả kiểm tra được |
|---|---|---|
| 1 | Tạo baseline khôi phục, Git/ignore/meta policy, inventory 7 scene và build hiện tại | Mã và asset cần thiết phục hồi được; hash build tham chiếu |
| 2 | Định nghĩa fixtures, ma trận test và bug template; chạy baseline an toàn sau khi cách ly profile | Từng test ghi can thiệp, cấu hình, phiên bản và giới hạn |
| 3 | Sửa reset 7 chương, reset test context tập trung | Test lặp BeginTest không còn state rò |
| 4–5 | Tách repository tối thiểu cho inventory/loadout/preferences; bảo toàn dữ liệu thật | Mua/uống/tháo đồ/đổi chiêu chạy trong sandbox; snapshot dữ liệu thật trước/sau giống nhau |
| 6 | Cập nhật CampaignVerify và phân suite wave/objective | Không còn giả định campaign kết thúc ở chương 3 |
| 7 | Chạy regression có mục tiêu trên 7 scene và 3 hero | Danh sách pass/fail kèm nguồn/build ID; lỗi mới có bước tái hiện |
| 8 | Chơi baseline HP thật, kiểm tra death/retry/menu/load, ưu tiên lỗi chặn | Bug register được xếp theo ảnh hưởng và độ tái hiện |
| 9 | Sửa vấn đề armor cap/UI trạng thái nếu không còn P0; dựng fixture save cũ | Cửa hàng và chỉ số hiệu lực khớp; có input migration để dùng ở M2 |
| 10 | Build có manifest, smoke gói mới, rà kết quả và ước lượng M2 | Bản nhỏ kiểm chứng được; backlog save/session đã rõ |

Nếu cách ly profile hoặc P0 tốn hơn dự kiến, dời armor/UI sang sprint kế tiếp. Không đánh dấu xong việc kiểm thử bằng cách bật bảo vệ HP cho lượt nghiệm thu gameplay.

## 10. Hồ sơ bàn giao và điều kiện kết thúc

Mỗi lỗi có ID, build/version, bước tái hiện, expected/actual, ảnh hoặc log, mức ưu tiên, người xử lý và ca hồi quy. Mỗi hạng mục chỉ đóng khi đáp ứng tiêu chí hành vi, không thêm exception liên quan, save tương thích nếu bị tác động và có kiểm tra trên build khi cần.

Gói hồ sơ đồ án nên gồm:

1. Mô tả yêu cầu, phạm vi và sơ đồ kiến trúc thực tế sau sửa.
2. Sơ đồ session, schema save/migration, cấu trúc chapter/skill và lý do chọn cách triển khai.
3. Test matrix, bug history, ví dụ lỗi được tái hiện và bằng chứng trước/sau.
4. Bảng profiling có cấu hình máy, tuyến thử, biểu đồ frame time/memory và thay đổi đo được.
5. Hướng dẫn build/chạy/điều khiển, danh mục nguồn asset và giới hạn còn lại.
6. Demo 8–12 phút: menu→combat→objective→boss→checkpoint/continue; có bản save/demo riêng để trình bày mà không sửa profile chính.

Release candidate đạt khi không còn P0/P1 trong phạm vi đã chốt; ba hero hoàn thành ma trận chương; save cũ migration và save mới khôi phục đúng; hiệu năng đạt preset/cấu hình đã công bố; gói staging sạch chạy trên máy khác; report/hash khớp file bàn giao.

Tạm hoãn nhân vật thứ tư, multiplayer, thế giới mở, thêm tiền tệ và thêm chương cho đến khi các mốc nền tảng và gameplay đạt nghiệm thu. Đánh giá lại phạm vi ở cuối M0, M3 và M4 bằng kết quả thực tế.

## 11. Danh sách nguồn nội bộ đã đối chiếu

- `ProjectSettings/ProjectVersion.txt`, `EditorBuildSettings.asset`, `Packages/manifest.json`.
- `Documentation/README.md`, `DEVELOPMENT_PLAN.md`, `COMBAT_PRESENTATION_041.md`, `CombatAnimationAudit_20261026.md`.
- `Documentation/ReleaseBuildReport.json`, `StandaloneSmoke/Combat041/StandaloneSmokeReport.json`, `CombatPresentation/VisualReport.txt`, `CombatPresentation/RuntimeReport.txt`.
- `Documentation/ExpansionReviewReport.txt`, `ExpansionNavigationReport.txt`, các báo cáo CampaignPlaytest đã lưu.
- Runtime: `DungeonGame`, `DungeonSession`, `DungeonCampaign`, `CampaignProgress`, `ExpansionSave`, `ExpansionStage`, `CombatInventory`, `SkillLoadout`, `GamePreferences`, `TouchPresentation`.
- Combat/UI: `HeroSkillCatalog`, `HeroSkillRuntime`, `DungeonSkills`, `CombatHit`, `CombatEnergy`, `CombatBuffs`, ba lớp Abilities, `DungeonEnemies`, `DungeonEnemyBehavior`, `DungeonCinematics`, các partial `DungeonUI`.
- Editor/build: `BuildRelease`, `CampaignVerify`, `ExpansionReview`, `ExpansionPlaytest`, `CombatPresentationReview`; log `Combat041Build` và `Combat041Standalone`.
- Ảnh đã xem: `Standalone_Sasuke_Play.png`, `Standalone_Chapter7.png` trong `StandaloneSmoke/Combat041`, và `CombatPresentation/Sasuke_Phases.png`.

Chỉ tài liệu kế hoạch được thêm trong lần làm việc này; mã nguồn gameplay, scene, save và bản build không được sửa.
