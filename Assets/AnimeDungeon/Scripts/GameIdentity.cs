namespace AnimeDungeon {
// Display copy only. Scene paths, serialized boss identifiers, PlayerPrefs keys and
// Unity's product/company identifiers remain unchanged so existing saves still load.
public static class GameIdentity {
 public const string Title="Huyền Vực";
 public const string Subtitle="Khe Nứt Thời Không";
 public const string MainTagline="Bảy miền đất rạn vỡ.\nMột ý chí thay đổi số phận.";
 public const string HeroTagline="Chọn người sẽ viết nên truyền thuyết.";
 public const string CampaignTagline="Băng qua khe nứt. Giành lại từng miền đất.";
 static readonly string[] bossNames={"Xích Nha","Dạ Chu","Hư Lôi","Sơn Nha","Thành Vệ","Băng Nha","Vực Chủ"};
 static readonly string[] bossTitles={"Khuyển Vương Hỏa Ngục","Nữ Hoàng Độc Tơ","Bạo Chúa Hư Không","Kẻ Giữ Sơn Lộ","Thủ Lĩnh Chiếm Thành","Kẻ Nuốt Ánh Lửa","Nguồn Tàn Dư Khe Nứt"};
 static readonly string[] objectives={"Tiến đến cổng làng, nơi Xích Nha trấn giữ.","Tìm Dạ Chu tại quảng trường bên kia giao lộ.","Tiến vào lõi trạm để đối mặt Hư Lôi.","Phá hai phong ấn rồi tiến lên đỉnh núi.","Thu hai ấn lệnh để mở cổng quảng trường.","Thắp ba đèn phong ấn quanh làng.","Tìm hai mảnh ấn để mở cửa phòng lõi."};
 static readonly string[] victories={
  "Xích Nha đã gục ngã. Làng được giải vây, nhưng khe nứt vẫn còn mở.",
  "Tơ độc của Dạ Chu đã đứt. Phía bên kia khe nứt, Hư Lôi đang chờ.",
  "Hư Lôi đã tan biến, nhưng tàn dư khe nứt vẫn lan qua những miền đất khác.",
  "Sơn lộ đã thông. Dấu vết khe nứt dẫn về cổ thành bị chiếm.",
  "Cổng thành đã mở. Một ánh lửa yếu ớt gọi từ ngôi làng tuyết.",
  "Ánh lửa trở lại ngôi làng. Nguồn bóng tối nằm sâu dưới hầm ngục.",
  "Vực Chủ đã gục ngã. Nguồn khe nứt được phong ấn. Bảy miền đất đón bình minh."
 };
 static int Index(int chapter)=>chapter<0?0:chapter>=bossNames.Length?bossNames.Length-1:chapter;
 public static string BossName(int chapter)=>bossNames[Index(chapter)];
 public static string BossTitle(int chapter)=>bossTitles[Index(chapter)];
 public static string BossDisplayName(int chapter)=>BossName(chapter)+" · "+BossTitle(chapter);
 public static string BossObjective(int chapter)=>objectives[Index(chapter)];
 public static string Victory(int chapter)=>victories[Index(chapter)];
}
}
