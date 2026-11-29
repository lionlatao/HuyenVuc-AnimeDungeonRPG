using UnityEngine;
using UnityEngine.UI;
namespace AnimeDungeon {
public partial class DungeonUI {
 GameObject saveStatus;
 void UpdateSaveStatus(){
  bool failed=!string.IsNullOrEmpty(ProfileStore.ProgressError);
  if(!failed){if(saveStatus)saveStatus.SetActive(false);return;}
  if(!saveStatus){
   saveStatus=Box("Save status",350,8,580,60,new Color(.18f,.035f,.04f,.97f)).gameObject;
   Label("Chưa thể lưu tiến trình. Bản lưu cũ được giữ lại.",12,8,555,45,16,new Color(1,.85f,.75f),true,saveStatus.transform);
  }
  saveStatus.SetActive(true);saveStatus.transform.SetAsLastSibling();
 }
}
}
