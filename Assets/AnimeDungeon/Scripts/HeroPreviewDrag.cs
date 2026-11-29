using UnityEngine;
using UnityEngine.EventSystems;
namespace AnimeDungeon {
public class HeroPreviewDrag:MonoBehaviour,IDragHandler {
 public DungeonGame game;
 public void OnDrag(PointerEventData data){
   if(game&&(data.button==PointerEventData.InputButton.Left||data.button==PointerEventData.InputButton.Right))game.RotatePreview(data.delta.x);
 }
}
}
