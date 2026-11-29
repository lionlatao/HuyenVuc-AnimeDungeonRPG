# Huyền Vực: Khe Nứt Thời Không (AnimeDungeonRPG)

Đồ án môn học: **Đồ án tương tác giữa các đối tượng trong môi trường ảo**  
Trường: **Đại học Kinh doanh và Công nghệ Hà Nội (HUBT)**  
Sinh viên thực hiện: **Nguyễn Trọng Quỳnh** — Mã sinh viên: **2924112382** — Lớp: **TH29.01**

---

## Tổng quan
**Huyền Vực: Khe Nứt Thời Không** là trò chơi nhập vai hành động 3D góc nhìn thứ ba (3D Anime Action RPG) phát triển trên **Unity 6 (`6000.3.26f1`)** sử dụng **Universal Render Pipeline (URP 17)**, shader hoạt hình **Anime Cel-Shading (`AnimeCel.shader`)** và động cơ hiệu ứng hoạt họa **PixelFX**.

### Tính năng nổi bật (Phiên bản v0.9.4)
- **Hệ thống Tam Anh Hợp Kích (`1` · `2` · `3`):** Chuyển đổi tức thì giữa **Naruto**, **Sasuke** và **Reze** trong trận với thanh MP, hồi chiêu độc lập và Đòn Hợp Kích Xuất Trận (`Chain Switch Assist`).
- **21 kỹ năng chiến đấu & Combo 3 đòn:** Hệ thống chuẩn bị – phát chiêu – thu chiêu (`Windup / Active / Recovery`), hitbox theo xương thực tế (`RigMotion.cs`).
- **Chiều sâu chiến đấu ARPG:** Né Hoàn Hảo (`Perfect Dodge`), Thanh Phá Giáp Thủ Lĩnh (`Boss Stagger`), Thủ Lĩnh 2 pha Cuồng Nộ kèm vòng cảnh báo mặt đất, Tinh Thể Hỗn Mang (`RiftCrystal`).
- **Chiến dịch 7 chương & 7 Thủ Lĩnh:** Làng Cổ Phong Ấn (`Xích Nha`), Đô Thị Hoang Tàn (`Dạ Chu`), Trạm Hư Không (`Hư Lôi`), Sơn Lộ Khe Nứt (`Sơn Nha`), Cổ Thành Bị Chiếm (`Thành Vệ`), Làng Tuyết Tắt Lửa (`Băng Nha`), Hầm Ngục Phong Ấn (`Vực Chủ`).
- **Tiến trình RPG & Roguelite:** Lò rèn vũ khí/giáp, Thức tỉnh Tinh hoa, 6 Cổ Vật Ấn Văn (`CombatRelics`), 8 Chúc Phúc Dị Biến Khe Nứt (`RiftBlessings`), chấm hạng `S/A/B/C`.
- **Lưu tiến trình an toàn (`ProgressRepository`):** Snapshot JSON có phiên bản, kiểm tra toàn vẹn `SHA-256`, ghi nguyên tử và bản sao lưu `.bak`.

---

## Cấu trúc thư mục chính
```text
AnimeDungeonRPG/
├── Assets/AnimeDungeon/
│   ├── Scenes/          # 7 Scene chiến dịch (MainMenu -> SealedDungeon)
│   ├── Scripts/         # ~60 tệp mã nguồn C# & HLSL Shader (AnimeCel, PixelFX, RigMotion, DungeonGame...)
│   └── Resources/       # Audio, Animations, HeroSkills.asset, PixelFX, UI, VFX
├── Builds/HuyenVuc/     # Bản build Windows hoàn chỉnh (HuyenVuc.exe v0.9.4)
├── Documentation/       # Tài liệu kỹ thuật, báo cáo kiểm thử và ảnh chụp màn hình
├── Packages/            # Cấu hình gói Unity (URP 17, Input System...)
└── ProjectSettings/     # Cấu hình Unity 6000.3.26f1
```

## Hướng dẫn chạy
1. **Chơi trực tiếp bản Windows:** Mở `Builds/HuyenVuc/HuyenVuc.exe` (giữ nguyên thư mục `HuyenVuc_Data` đi kèm).
2. **Mở bằng Unity Editor:** Mở dự án bằng **Unity 6 (`6000.3.26f1`)**, nạp scene `Assets/AnimeDungeon/Scenes/MainMenu.unity` và nhấn **Play**.
