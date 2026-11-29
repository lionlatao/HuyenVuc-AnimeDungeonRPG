using UnityEngine;
using UnityEngine.UI;
namespace AnimeDungeon {
public partial class DungeonUI {
 void BuildPlaytestBadge(){
  if(!PlaytestProfile.Active)return;
  var background=Box("Playtest build badge",430,3,420,32,new Color(.12f,.055f,.02f,.94f));
  var text=Label("BẢN KIỂM TRA · 7 MAP · F8 NẠP TÀI NGUYÊN",8,7,406,23,12,new Color(1,.84f,.4f),true,background.transform);text.alignment=TextAnchor.MiddleCenter;
 }
}
}
