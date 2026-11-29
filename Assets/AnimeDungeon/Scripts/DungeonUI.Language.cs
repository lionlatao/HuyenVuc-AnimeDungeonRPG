using System.Collections.Generic;
namespace AnimeDungeon {
public partial class DungeonUI {
 static readonly Dictionary<string,string> Vietnamese=new(){
 {"CHOOSE YOUR HERO","CHỌN NHÂN VẬT"},{"Your journey begins with one choice.","Chọn người sẽ viết nên truyền thuyết."},{"C H A R A C T E R   S E L E C T","N H Â N   V Ậ T"},{"SELECTED","ĐÃ CHỌN"},{"VIEW CHARACTER","CHỌN NHÂN VẬT"},{"PREVIEW ONLY","CHỈ XEM TRƯỚC"},{"←  MAIN MENU","←  TRANG CHỦ"},{"DRAG THE MODEL TO ROTATE","KÉO CHUỘT ĐỂ XOAY NHÂN VẬT"},{"START GAME    →","VÀO TRẬN    →"},
 {"A fearless shinobi driven by loyalty and an unbreakable will.","Nhẫn giả quả cảm với ý chí kiên cường, luôn bảo vệ đồng đội bằng sức mạnh chakra."},
 {"A focused warrior with a quiet resolve and precise movements.","Kiếm sĩ trầm lặng, làm chủ lôi thuật với những đòn đánh sắc bén và chính xác."},
 {"A quiet drifter with a sharp instinct and a mysterious past.","Cô gái bí ẩn mang sức mạnh bộc phá, biến chiến trường thành những đợt nổ liên hoàn."},
 {"ATTACK","TẤN CÔNG"},{"DEFENSE","PHÒNG THỦ"},{"SPEED","TỐC ĐỘ"},{"PAUSED","TẠM DỪNG"},{"Take a breath. The village can wait.","Lấy lại hơi thở. Hành trình qua Huyền Vực vẫn đang chờ."},{"CONTINUE","TIẾP TỤC"},{"HERO ROSTER","CHỌN NHÂN VẬT"},{"THE FLAME FADES","Ý CHÍ CHƯA TẮT"},{"Watch enemy windups. Dodge, recover, strike.","Lùi một bước, trở lại mạnh hơn. Né đòn, hồi phục rồi phản công."},{"TRY AGAIN","THỬ LẠI"},{"CHAPTER CLEARED","MỘT MIỀN ĐẤT HỒI SINH"},{"THE RIFT IS SEALED","BÌNH MINH TRỞ LẠI"},{"NEXT CHAPTER  →","CHƯƠNG TIẾP    →"},{"PLAY AGAIN","CHƠI LẠI"},{"REPLAY THIS CHAPTER","CHƠI LẠI CHƯƠNG NÀY"},
 {"DODGE / RUN  SHIFT","SHIFT  NÉ / CHẠY"},{"ATTACK  J / LMB","J / CHUỘT TRÁI  ĐÁNH"},{"WASD MOVE   SPACE JUMP   MOUSE LOOK   HOLD ALT CURSOR","WASD DI CHUYỂN   SPACE NHẢY   CHUỘT XOAY GÓC NHÌN   GIỮ ALT HIỆN CON TRỎ"}
 };
 static string Localize(string text)=>Vietnamese.TryGetValue(text,out var translated)?translated:text;
}
}
