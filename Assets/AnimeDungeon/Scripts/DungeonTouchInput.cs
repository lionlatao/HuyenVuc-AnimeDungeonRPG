using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
namespace AnimeDungeon {
public partial class DungeonGame {
 public Vector2 TouchMove;
 public Foe LockedTarget{get;private set;}
 public void ToggleTargetLock(){if(!IsPlaying)return;LockedTarget=LockedTarget==null?FindCombatTarget(28):null;}
 void UpdateTargetLock(float dt){if(LockedTarget==null)return;if(LockedTarget.dead||!LockedTarget.go||Vector3.Distance(player.transform.position,LockedTarget.go.transform.position)>32){LockedTarget=null;return;}var d=LockedTarget.go.transform.position-player.transform.position;d.y=0;if(d.sqrMagnitude>.01f)yaw=Mathf.LerpAngle(yaw,Quaternion.LookRotation(d).eulerAngles.y,1-Mathf.Exp(-dt*8));}
 public void TouchLook(Vector2 delta){if(IsPlaying)ApplyLook(delta);}
 Vector3 CombatCameraFocus(Vector3 normal){if(LockedTarget==null||LockedTarget.dead||!LockedTarget.go)return normal;var target=CombatHit.Center(LockedTarget);return Vector3.Lerp(normal,target,.25f);}
}
public class VirtualJoystick:MonoBehaviour,IPointerDownHandler,IDragHandler,IPointerUpHandler {
 public DungeonGame game;public RectTransform knob;int pointer=int.MinValue;RectTransform area;
 void Awake(){area=(RectTransform)transform;}
 public void OnPointerDown(PointerEventData e){if(pointer!=int.MinValue)return;pointer=e.pointerId;OnDrag(e);}
 public void OnDrag(PointerEventData e){if(e.pointerId!=pointer)return;RectTransformUtility.ScreenPointToLocalPointInRectangle(area,e.position,e.pressEventCamera,out var p);Vector2 value=Vector2.ClampMagnitude(p/(area.rect.width*.34f),1);game.TouchMove=value;knob.anchoredPosition=value*(area.rect.width*.25f);}
 public void OnPointerUp(PointerEventData e){if(e.pointerId==pointer)Reset();}
 void Reset(){pointer=int.MinValue;if(game)game.TouchMove=Vector2.zero;if(knob)knob.anchoredPosition=Vector2.zero;}
 void OnDisable()=>Reset();
}
public class TouchLookRegion:MonoBehaviour,IPointerDownHandler,IDragHandler,IPointerUpHandler {
 public DungeonGame game;int pointer=int.MinValue;
 public void OnPointerDown(PointerEventData e){if(pointer==int.MinValue)pointer=e.pointerId;}
 public void OnDrag(PointerEventData e){if(pointer==e.pointerId)game.TouchLook(e.delta*.55f);}
 public void OnPointerUp(PointerEventData e){if(pointer==e.pointerId)pointer=int.MinValue;}
 void OnDisable(){pointer=int.MinValue;}
}
public class HoldAttackButton:MonoBehaviour,IPointerDownHandler,IPointerUpHandler {
 public DungeonGame game;public Image graphic;bool held;float next;
 public void OnPointerDown(PointerEventData e){held=true;next=0;}
 public void OnPointerUp(PointerEventData e){held=false;if(graphic)graphic.color=new Color(.2f,.14f,.08f,.88f);}
 void Update(){if(!held||!game.IsPlaying)return;if(graphic)graphic.color=new Color(.65f,.4f,.1f,.95f);if(Time.unscaledTime>=next){next=Time.unscaledTime+.16f;game.Attack();}}
 void OnDisable(){held=false;}
}
public class TouchSkillHold:MonoBehaviour,IPointerDownHandler,IPointerUpHandler,IPointerExitHandler {
 public DungeonUI ui;public int slot;bool held;float age;public bool SuppressClick{get;private set;}
 public void OnPointerDown(PointerEventData e){held=true;age=0;SuppressClick=false;}
 public void OnPointerUp(PointerEventData e){held=false;ui.HideSkillTooltip(slot);}
 public void OnPointerExit(PointerEventData e){held=false;SuppressClick=true;ui.HideSkillTooltip(slot);}
 void Update(){if(!held)return;age+=Time.unscaledDeltaTime;if(age>.45f&&!SuppressClick){SuppressClick=true;ui.ShowSkillTooltip(slot);}}
 void OnDisable(){held=false;if(ui)ui.HideSkillTooltip(slot);}
}
}
