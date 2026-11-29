# Kế hoạch phát triển toàn diện — Huyền Vực: Khe Nứt Thời Không

Ngày lập: 25/10/2026. Cơ sở: khảo sát mã nguồn, cấu hình Unity, tài liệu và báo cáo được lưu trong dự án. Đây là kế hoạch đề xuất; chưa chạy Unity, build mới, chơi thử hay đo hiệu năng trong lần khảo sát này.

## 1. Mục tiêu sản phẩm và phạm vi

Hoàn thiện một game hành động nhập vai góc nhìn thứ ba, chơi đơn, có chiến dịch ba chương. Trọng tâm là cảm giác chiến đấu, sự khác biệt giữa ba nhân vật, boss có thể quan sát và học cách đối phó, tiến trình mở kỹ năng rõ ràng, khả năng chơi lại và độ ổn định của bản Windows.

Giả định để lập kế hoạch: đội nhỏ 1–2 lập trình viên có hỗ trợ art/QA bán thời gian; Windows là nền tảng nghiệm thu đầu tiên. Android là nhánh tiếp theo sau kiểm chứng thiết bị; iOS phụ thuộc thiết bị và môi trường build. Lịch dưới đây là ước lượng theo năng lực, không phải cam kết ngày phát hành.

Phạm vi bản 1.0 đề xuất: giữ ba chương và ba nhân vật hiện có; hoàn thiện 21 kỹ năng đã được tài liệu mô tả, bốn ô trang bị kỹ năng, ba boss, trang bị/cửa hàng hiện có, lưu tiến trình, hướng dẫn và cài đặt. Chưa đưa multiplayer, thế giới mở, gacha, dịch vụ tài khoản hoặc nhân vật thứ tư vào đường găng.

Quyết định cần chốt ở đầu dự án: làm bản fan game hay sản phẩm thương mại có nhân vật/tài nguyên phù hợp mục đích phát hành; Windows hay đồng thời mobile; thời lượng chơi mục tiêu; nhân lực và ngân sách art. Có thể tiến hành ổn định kỹ thuật trước khi chốt toàn bộ các quyết định này.

## 2. Hiện trạng có bằng chứng

| Mảng | Điều quan sát được | Ý nghĩa với kế hoạch |
|---|---|---|
| Nền tảng | Unity 6000.3.26f1; URP 17.3.0; Input System 1.20.0; Test Framework 1.6.0 | Giữ phiên bản trong giai đoạn ổn định; không nâng hàng loạt package |
| Chiến dịch | Build Settings có MainMenu, DowntownCity, AstralStation; MainMenu đồng thời phục vụ chương đầu qua cấu trúc campaign | Kiểm thử đủ cả ba scene, cả luồng menu và luồng vào trận |
| Gameplay | Có combo, nhảy, né, khóa mục tiêu, kỹ năng, AI, boss, finisher, loot | Hoàn thiện và kiểm chứng trước khi mở rộng số lượng hệ thống |
| Nhân vật | Naruto, Sasuke, Reze; catalog kỹ năng dùng ScriptableObject | Tận dụng cấu trúc dữ liệu sẵn có; kiểm kê 21 kỹ năng với runtime và UI |
| Tiến trình | CampaignProgress, SkillLoadout, CombatInventory dùng PlayerPrefs | Cần kiểm thử save/migration và tách dữ liệu tiến trình khỏi cài đặt |
| RPG | Vàng, tinh chất, bình hồi phục, nâng vũ khí/giáp, bật/tắt trang bị | Có nền móng; cần xác minh đường sử dụng từng loại tiền và cân bằng |
| UI/input | Có touch, Safe Area, chất lượng mobile; PC đọc phím trực tiếp trong DungeonGame | Có ý định đa nền tảng nhưng chưa đủ bằng chứng chất lượng thiết bị thật |
| Build | Báo cáo lưu: Windows Succeeded, 0 errors, 2 warnings, khoảng 247 MB | Cần tạo build và báo cáo mới để xác nhận trạng thái hiện tại |
| QA | Có nhiều công cụ review trong Editor và báo cáo cũ | Tái sử dụng; không xem kết quả cũ là bằng chứng cho mã hiện tại |
| Quản lý mã | git status tại thư mục gốc trả về “not a git repository”; có nhiều bản sao trong Documentation/Backups | Thiết lập quản lý phiên bản và mốc khôi phục trước các thay đổi lớn |

Nguồn chính: README.md; Packages/manifest.json; ProjectSettings/EditorBuildSettings.asset; Scripts/DungeonGame.cs, DungeonCampaign.cs, DungeonSession.cs, CampaignProgress.cs, CombatInventory.cs, SkillLoadout.cs, HeroSkillCatalog.cs; Editor/BuildRelease.cs; ReleaseBuildReport.json.

Lưu ý về độ tin cậy: README ghi rõ gameplay chưa được kiểm thử sau đợt đại tu và mobile chưa được build. SkillReviewReport.txt còn mô tả Sasuke F hồi máu, trong khi README hiện mô tả né bằng lôi thuật. Đây là bằng chứng cần làm mới bộ kiểm thử, chưa phải kết luận runtime hiện tại sai.

## 3. Nguyên tắc triển khai

1. Mỗi mốc phải có build chơi được, checklist và bằng chứng gắn phiên bản mã.
2. Tách thay đổi cấu trúc khỏi thay đổi cân bằng để dễ tìm nguyên nhân hồi quy.
3. Giữ dữ liệu lưu cũ bằng migration có kiểm thử; không đổi tùy tiện product/company ID và khóa lưu.
4. Đo trên máy/thiết bị thật trước khi tối ưu. Render WARP trong báo cáo cũ không xác nhận FPS GPU thật.
5. Chỉ thêm nội dung khi vòng chơi hiện có vượt tiêu chí nghiệm thu.

## 4. Roadmap theo mốc

| Mốc | Thời lượng dự kiến | Kết quả bàn giao | Điều kiện qua mốc |
|---|---|---|---|
| M0 — Baseline | 3–5 ngày làm việc | Bản build tham chiếu, danh sách lỗi tái hiện, ma trận test, quản lý phiên bản | Build mới chạy được; lỗi/warnings được phân loại; biết đường đi từ đầu tới cuối |
| M1 — Nền tảng ổn định | 2–3 tuần | Save an toàn, chuyển trạng thái đúng, regression tests quan trọng, input thống nhất bước đầu | Không mất tiến trình ở các ca test; không kẹt pause/load/retry; không lỗi chặn hoàn thành |
| M2 — Combat hoàn chỉnh | 3–4 tuần | Ba bộ kỹ năng được nghiệm thu, boss/AI rõ phản hồi, camera và animation ổn định | Đạt ma trận 3 nhân vật × 3 chương; toàn bộ kỹ năng có test hợp đồng |
| M3 — Trải nghiệm chiến dịch | 2–3 tuần | Ba chương có nhịp chơi, tutorial, progression/cửa hàng cân bằng, UI nhất quán | Người chơi mới hiểu mục tiêu và hoàn thành một lượt không cần người hướng dẫn |
| M4 — Hiệu năng và mobile thử nghiệm | 2–3 tuần | Báo cáo profiling Windows; Android prototype nếu chọn mobile | Windows đạt ngân sách đã chốt; mobile chỉ công bố hỗ trợ khi đạt test thiết bị |
| M5 — Beta và phát hành | 2–3 tuần | Release candidate, tài liệu, giấy phép tài nguyên, gói phát hành và regression report | Không còn blocker/critical; build phát hành vượt checklist trên máy sạch |

Tổng tuần tự: khoảng 12–17 tuần và 3–5 ngày baseline cho giả định nhân lực trên. Nhóm một người kiêm art/QA cần dự phòng thêm. Mobile đầy đủ, thay model hoặc thay thiết kế nhân vật cần ước lượng riêng sau audit. Sau M0 và M2 phải cập nhật lại lịch theo dữ liệu thực tế.

Đường găng: baseline → trạng thái/save → combat → progression/nội dung → profiling → beta → release. Art có thể chuẩn bị song song sau khi khóa kích thước rig, hitbox và yêu cầu animation.

## 5. Backlog ưu tiên có tiêu chí hoàn thành

P0: chặn chơi, mất dữ liệu hoặc chặn kiểm chứng. P1: cần cho chất lượng bản 1.0. P2: mở rộng sau khi nền tảng đạt chuẩn.

| ID | Ưu tiên | Công việc | Phụ thuộc | Nghiệm thu |
|---|---|---|---|---|
| F01 | P0 | Thiết lập Git, .gitignore Unity, chính sách file lớn và baseline tag | Không | Clone/khôi phục được mã và tài nguyên cần thiết; Library/Temp/Logs không vào lịch sử |
| F02 | P0 | Build mới và phân loại hai warnings trong báo cáo cũ | F01 | Báo cáo mới ghi mã phiên bản, Unity, cấu hình, thời điểm, warnings/errors |
| Q01 | P0 | Chạy lại campaign và release flow trên mã hiện tại | F02 | Báo cáo từng ca pass/fail; phân biệt test có bảo vệ HP với test sát thương thật |
| S01 | P0 | Kiểm thử checkpoint/continue xuyên scene | Q01 | Wave 1/2/boss đều khôi phục đúng theo hợp đồng; thoát mở lại không lùi tiến trình |
| S02 | P0 | Thiết kế SaveData có schemaVersion, backup và migration PlayerPrefs | S01 | Save cũ đọc được; dữ liệu thiếu/hỏng được xử lý; ghi file thay thế an toàn trên nền tảng đích |
| T01 | P0 | Tách chuyển trạng thái session khỏi UI và logic combat theo từng bước | Q01 | Pause/help/settings/skills/inventory/shop/load/finisher không làm sai thời gian hoặc input |
| C01 | P0 | Kiểm toán 21 kỹ năng: dữ liệu, runtime, mô tả, unlock, loadout | Q01 | Có bảng hợp đồng từng kỹ năng; UI và hành vi khớp; không áp damage lặp ngoài thiết kế |
| C02 | P1 | Combo, cancel, dodge, hit reaction, projectile và DOT | C01 | Test buffer/cancel/invulnerability rõ ràng; projectile/DOT dọn đúng khi retry/chuyển scene |
| C03 | P1 | Camera, khóa mục tiêu và di chuyển trên địa hình | T01 | Không kẹt tường, mất khóa sai hoặc giật camera trong các tuyến kiểm thử |
| A01 | P1 | AI theo vai trò, phát hiện/đuổi/rút lui/quay về | C02 | Không đánh qua địa hình ngoài thiết kế; không kẹt vĩnh viễn; optional encounter không chặn clear |
| B01 | P1 | Ba boss có bộ hành vi và nhịp mở sơ hở riêng | C02, A01 | Đòn có tín hiệu nhìn/nghe được; né đúng tránh damage; phase/finisher không softlock |
| R01 | P1 | Cân bằng vàng/tinh chất/nâng cấp/bình hồi phục | S02, C01 | Mỗi tài nguyên có công dụng hoặc được bỏ khỏi UI; không có vòng farm phá tiến trình đã thiết kế |
| L01 | P1 | Nâng nhịp ba chương: giới thiệu, biến thể giao tranh, điểm nghỉ, boss | B01, R01 | Mỗi chương có khác biệt gameplay đo được; luôn thấy mục tiêu tiếp theo |
| U01 | P1 | Tutorial tương tác và UI nhất quán Việt/Anh | C01, T01 | Người mới học move/attack/dodge/skill/lock/checkpoint trong chương đầu; phím hiển thị đúng binding |
| I01 | P1 | Input Actions cho PC/touch; tùy chọn remap/gamepad theo phạm vi | T01 | Các thiết bị dùng cùng ý nghĩa hành động; UI chặn thao tác gameplay đúng |
| P01 | P1 | Profiling CPU/GPU/GC/memory và xử lý điểm nghẽn | M2 | Có trace trước/sau trên cùng phần cứng và tuyến test; đạt ngân sách đã thống nhất |
| P02 | P1 | Pool VFX/projectile/damage UI và tái sử dụng panel khi có lợi | P01 | Giảm allocations/spikes được đo; reset đối tượng đúng sau pause/retry/chuyển cảnh |
| M01 | P2 | Build Android và kiểm tra touch/thermal/memory | I01, P01 | Có danh sách máy được hỗ trợ, test tối thiểu 30 phút và lỗi lifecycle đã xử lý |
| X01 | P1 | Kiểm kê nguồn và quyền sử dụng asset theo mục đích phát hành | M0 | Mỗi model/animation/audio/font/icon có nguồn, điều kiện và bằng chứng; mục chưa rõ được xử lý trước release |
| D01 | P1 | Release pipeline và gói bàn giao | F02, Q01 | Build sạch, licenses, hướng dẫn, version, checksum và báo cáo cùng phiên bản |
| E01 | P2 | Challenge/boss rush, biến thể encounter, độ khó | M3 | Chỉ chọn sau playtest cho thấy vòng chơi cốt lõi đạt yêu cầu |
| E02 | P2 | Luffy và model biến hình đầy đủ | C01, X01 | Có asset phù hợp, rig/animation hoàn chỉnh và chi phí kiểm thử riêng được duyệt |

## 6. Hướng kiến trúc và dữ liệu

DungeonGame hiện dùng nhiều partial class nhưng vẫn chia sẻ trạng thái gameplay, UI, chuyển scene, nhân vật và combat. Chia file chưa tạo ranh giới trách nhiệm. Refactor theo luồng đang cần sửa, giữ facade DungeonGame trong giai đoạn chuyển tiếp.

- SessionController: vòng đời run, pause, win/lost, retry, chuyển chương; trạng thái chuyển hợp lệ được kiểm thử.
- PlayerMotor và CameraController: movement, collision, dodge motion, camera/lock-on.
- CombatResolver: hit detection, damage, invulnerability, interrupt và chính sách mỗi hit/target.
- SkillRuntime: tận dụng HeroSkillRuntime và catalog hiện có; tách tuning khỏi xử lý riêng từng nhân vật.
- EnemyController/EncounterDirector: tách hành vi từng địch khỏi điều kiện spawn/clear/chuyển wave.
- SaveService: một snapshot cho campaign/inventory/loadout, migration và lỗi ghi; PlayerPrefs giữ cài đặt đơn giản nếu phù hợp.
- UI presenters: phản ánh trạng thái, phát lệnh; giảm rebuild cả cây UI ở các chỗ profiling chứng minh có chi phí.

Mở rộng dữ liệu StageDefinition, EncounterDefinition, EnemyDefinition, ItemDefinition khi có nhu cầu chỉnh nội dung. CampaignProgress hiện cố định nhiều giới hạn theo ba chương/ba nhân vật; bỏ giả định này trước khi tăng roster/chapter. Không cần đưa Addressables hoặc NavMesh vào chỉ vì package có sẵn: quyết định dựa trên tải bộ nhớ và nhu cầu điều hướng thực tế.

## 7. Thiết kế gameplay và nội dung

### Chiến đấu và nhân vật

Lập bảng cho từng kỹ năng: ID ổn định, nhân vật, điều kiện mở, MP, cooldown, startup/active/recovery, hitbox, số hit, interrupt/cancel, VFX/audio, tác dụng khi không có mục tiêu. Quy định rõ thời điểm trừ MP, bắt cooldown và hoàn trả khi bị hủy. Thử cả cast sát lúc chết, hết wave, pause, finisher, thoát scene.

Đề xuất vai trò để playtest: Naruto thiên về phân thân/áp lực nhiều mục tiêu; Sasuke thiên về cơ động và phản công; Reze thiên về sát thương vùng và kiểm soát vị trí. Đây là hướng thiết kế cần đối chiếu bộ kỹ năng hiện có, chưa phải kết luận về cân bằng runtime.

Ưu tiên feedback trúng/hụt, âm thanh, pose, phản ứng địch và camera vừa phải. Không để VFX che tín hiệu boss. Thêm tùy chọn giảm rung, flash và bỏ qua cinematic. Model biến hình hoàn chỉnh là phần art riêng, không dùng khung tạm để tuyên bố đã hoàn thiện tính năng.

### AI, boss và màn chơi

Mỗi chương cần ít nhất một quyết định chiến thuật khác: ưu tiên mục tiêu, vị trí an toàn, hoặc xử lý biến thể địch. Giữ cấu trúc hai wave + boss để hoàn thiện trước; thêm tuyến phụ/mini-event sau khi pacing cơ bản đạt chuẩn.

Boss cần tín hiệu chuẩn bị, khoảng active rõ, khoảng recovery có thể phản công, và xử lý mất mục tiêu/ra khỏi arena. Tôn trọng chủ đích hiện tại không dùng vòng báo phạm vi dưới đất; trước tiên cải thiện pose, âm thanh và hiệu ứng theo hướng đánh. Chỉ thay đổi quy ước telegraph sau playtest.

### Tiến trình và kinh tế

Lập bảng nguồn/tiêu vàng và tinh chất qua một lượt ba chương. Định nghĩa trần nâng cấp, giá, sức mạnh kỳ vọng và chính sách farm lại checkpoint. Kiểm tra nguy cơ giữ tiền/loot nhưng reset encounter tạo vòng farm không giới hạn; xác minh runtime trước khi gọi đó là lỗi. Kiểm tra boss loot vẫn được trao khi chuyển sang finisher/win.

Trước khi thêm rarity/crafting/cây thiên phú, chứng minh trang bị hiện tại tạo được lựa chọn. Không tăng chỉ số để che vấn đề hitbox, animation hoặc nhịp boss.

## 8. QA và ngân sách chất lượng

Ma trận cơ sở: 3 nhân vật × 3 chương = 9 lượt hoàn thành bằng HP thật; thêm ca chủ động chết/retry, tiếp tục sau mở lại app và kỹ năng ngoài loadout mặc định. Chín lượt này chưa thay thế kiểm thử toàn bộ kỹ năng/thiết bị.

EditMode: migration và dữ liệu hỏng, unlock/loadout, giá nâng cấp, quy tắc damage/buff/cooldown. PlayMode: hit một lần, nhiều hit đúng hợp đồng, cancel, pause, wave progression, checkpoint, finisher, cleanup. Standalone: khởi động, menu, input/cursor/focus, audio, graphics, hoàn thành campaign và mở lại save.

Mọi báo cáo mới ghi version/commit hoặc mã snapshot, thời gian chạy, nền tảng/phần cứng, cấu hình, ca test, có/không bất tử, pass/fail và đường dẫn log. Test không được thay đổi save người dùng; cần sandbox cho cả inventory/loadout, vì cờ TestMode hiện không bao phủ đồng đều mọi thao tác PlayerPrefs.

Ngân sách đề xuất, chốt sau baseline phần cứng:

| Chỉ số | Mục tiêu nghiệm thu đề xuất |
|---|---|
| Windows | 1080p/Medium, p95 frame time ≤16,7 ms trên máy tham chiếu đã công bố |
| Mobile nếu triển khai | 30 FPS ổn định, p95 ≤33,3 ms trên máy tối thiểu đã chọn sau 30 phút |
| Bộ nhớ | Không tăng liên tục qua 10 vòng retry/chuyển scene; giới hạn tuyệt đối đặt sau profiling |
| GC | Không allocation lặp có thể tránh trong combat loop đã profiling; đo frame spikes thực tế |
| Độ ổn định | Không crash/softlock/mất save trong regression và phiên chơi dài |
| Người chơi mới | Ít nhất 4/5 người thử hiểu mục tiêu và tự tới boss chương đầu; ghi nguyên nhân thất bại |

Mục tiêu trên là yêu cầu tương lai, không phải số đo hiện có. Chọn máy tham chiếu trước khi cam kết FPS. Ưu tiên texture/mesh/shadow/light/overdraw và lượng VFX theo trace; không tối ưu hàng loạt theo phỏng đoán.

## 9. Art, âm thanh, UX và phát hành

Art: thống nhất palette, tỷ lệ nhân vật/môi trường, silhouette địch, icon và độ đọc VFX giữa village/city/station. Audit rig/retarget trước khi mua hoặc làm animation mới. Có checklist animation cho idle/run/jump/land/attack/skill/hit/death và chuyển trạng thái.

Audio: cân bằng âm lượng kỹ năng, cảnh báo boss, hit và UI; tách nhóm Music/SFX/UI/Ambience; tránh stacking âm thanh gây quá tải. Kiểm tra loop, pause, chuyển cảnh và bản build.

UX: tooltip và thông báo thống nhất ngôn ngữ; giải thích kỹ năng bị khóa, thiếu MP, cooldown; tùy chọn sensitivity, âm lượng, chất lượng và rung camera. Safe Area cần thử thực tế với nhiều tỷ lệ và notch. Nếu hỗ trợ remap, hướng dẫn phải đọc binding mới.

Release: thiết lập version từ cấu hình thay vì cố định 0.3.0 trong BuildRelease; báo cáo warnings có nội dung xử lý; chạy build ngoài Editor; đóng gói nguồn giấy phép đầy đủ; thử trên máy sạch và save cũ. CI ban đầu có thể là script chạy tại máy phát triển; chỉ chuyển lên runner sau khi chốt môi trường Unity và chi phí.

## 10. Sprint khởi động 10 ngày làm việc

| Ngày | Công việc chính | Đầu ra |
|---|---|---|
| 1 | Khóa scope tạm thời, tạo baseline/backup và Git | Snapshot khôi phục được, cấu hình version control |
| 2 | Build Windows hiện tại, đọc warnings/errors | Build baseline và báo cáo đúng phiên bản |
| 3–4 | Chạy 9 tổ hợp nhân vật/chương, test sát thương thật | Danh sách lỗi có bước tái hiện và mức ưu tiên |
| 5 | Test save/continue/retry/pause/load/cursor/focus | Ma trận release flow và save |
| 6 | Đối chiếu 21 kỹ năng giữa catalog/runtime/UI | Bảng hợp đồng kỹ năng và lệch dữ liệu |
| 7 | Ghi profile mẫu, kiểm kê asset/animation cần thay | Trace baseline và danh sách chi phí art |
| 8–9 | Sửa P0 được xác nhận, thêm regression tại điểm lỗi | Bản sửa nhỏ có bằng chứng trước/sau |
| 10 | Build lại, test vùng ảnh hưởng, cập nhật estimate | Demo baseline ổn định và backlog Sprint 2 |

Nếu P0 nhiều hơn năng lực sprint, ưu tiên crash/mất save/softlock trước; dời profiling chi tiết và art. Không ép hoàn thành toàn bộ kế hoạch 10 ngày bằng cách bỏ kiểm thử.

## 11. Rủi ro và điểm quyết định

| Rủi ro | Cách kiểm soát |
|---|---|
| Báo cáo cũ không khớp mã mới | Tạo baseline mới, gắn báo cáo với version, loại kết quả cũ khỏi điều kiện release |
| Refactor rộng gây hồi quy | Chia theo luồng nhỏ; giữ facade; regression trước/sau từng phần |
| Save phân tán và dữ liệu test chạm dữ liệu thật | Snapshot/version/migration; sandbox test độc lập |
| Quá nhiều kỹ năng và nhân vật mới | Khóa ba nhân vật đến khi M2 đạt; estimate riêng nội dung mới |
| Hiệu năng VFX/UI trên máy yếu | Profile thiết bị thật; pool và quality tiers theo số đo |
| Chất lượng mobile chưa được xác minh | Android thử nghiệm sau input/profile; không gộp với cam kết Windows |
| Nguồn model/nhân vật chưa đủ cho mục đích phát hành | Asset register và quyết định hướng sản phẩm trước đầu tư nội dung lớn |
| Pacing ba chương lặp lại | Playtest người mới, đo chỗ chết/bỏ cuộc, đổi encounter trước khi tăng số map |

Quyết định sau M0: có đủ nền tảng để sửa tiếp hay cần giảm phạm vi. Sau M2: khóa combat và chọn nội dung ưu tiên. Sau M3: xác nhận chất lượng vòng chơi và khả năng triển khai mobile. Trước M5: khóa tính năng, chỉ sửa lỗi và tối ưu có bằng chứng.

Definition of Done cho từng hạng mục: đáp ứng tiêu chí gameplay, không thêm lỗi console liên quan, dữ liệu lưu tương thích khi bị ảnh hưởng, kiểm tra trong build khi liên quan runtime, cập nhật tài liệu và bằng chứng cùng phiên bản. Hoàn thành 1.0 chỉ khi toàn bộ P0/P1 trong phạm vi đã chốt đạt nghiệm thu; công việc chưa đạt phải được ghi rõ, không đánh dấu xong vì build thành công.
