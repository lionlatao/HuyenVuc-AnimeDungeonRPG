using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
namespace AnimeDungeon {
public static class UIArt {
 static readonly System.Collections.Generic.Dictionary<string,Sprite> fantasyCache=new();
 public static Sprite Sprite(string name)=>Resources.Load<Sprite>("UI/"+name);
 public static Sprite Fantasy(string name){
  if(string.IsNullOrEmpty(name))return null;
  if(fantasyCache.TryGetValue(name,out var cached)&&cached)return cached;
  bool sliced=name=="ui_panel_frame";
  var sp=Resources.Load<Sprite>("UI/Fantasy/"+name);
  if(sp&&(!sliced||sp.border.sqrMagnitude>1f)){fantasyCache[name]=sp;return sp;}
  var tex=sp?sp.texture:Resources.Load<Texture2D>("UI/Fantasy/"+name);
  if(!tex)return sp;
  var border=sliced?new Vector4(120,120,120,120):Vector4.zero;
  sp=UnityEngine.Sprite.Create(tex,new Rect(0,0,tex.width,tex.height),Vector2.one*.5f,100f,0,SpriteMeshType.FullRect,border);
  sp.name=name;sp.hideFlags=HideFlags.HideAndDontSave;
  fantasyCache[name]=sp;
  return sp;
 }
 static Sprite disc;
 public static Sprite Disc {get{if(!disc){var tex=new Texture2D(64,64,TextureFormat.RGBA32,false);tex.name="UI cooldown disc";tex.hideFlags=HideFlags.HideAndDontSave;tex.wrapMode=TextureWrapMode.Clamp;for(int y=0;y<64;y++)for(int x=0;x<64;x++){float distance=Vector2.Distance(new Vector2(x+.5f,y+.5f),Vector2.one*32);tex.SetPixel(x,y,new Color(1,1,1,Mathf.Clamp01(32-distance)));}tex.Apply();disc=UnityEngine.Sprite.Create(tex,new Rect(0,0,64,64),Vector2.one*.5f,100);disc.hideFlags=HideFlags.HideAndDontSave;}return disc;}}
 public static void Round(Image image,bool border=false){image.sprite=Sprite(border?"Border":"Rounded");image.type=Image.Type.Sliced;if(border)image.pixelsPerUnitMultiplier=2;}
}
public class UIHoverFeedback:MonoBehaviour,IPointerEnterHandler,IPointerExitHandler,ISelectHandler,IDeselectHandler {
 public Selectable control;public Image outline;public float lift=2;Vector3 origin,scale;float blend;bool pointer,focus;
 void Start(){origin=((RectTransform)transform).anchoredPosition3D;scale=transform.localScale;}
 void Highlight(bool value){bool previous=pointer||focus;if(value&&!previous&&control&&control.IsInteractable())MenuAudio.Play("Hover");}
 public void OnPointerEnter(PointerEventData data){Highlight(true);pointer=true;if(control&&control.IsInteractable()&&EventSystem.current)EventSystem.current.SetSelectedGameObject(control.gameObject);}
 public void OnPointerExit(PointerEventData data){pointer=false;}
 public void OnSelect(BaseEventData data){Highlight(true);focus=true;}
 public void OnDeselect(BaseEventData data){focus=false;}
 void Update(){bool active=control&&control.IsInteractable()&&(pointer||focus||(EventSystem.current&&EventSystem.current.currentSelectedGameObject==control.gameObject));blend=Mathf.Lerp(blend,active?1:0,1-Mathf.Exp(-14*Time.unscaledDeltaTime));((RectTransform)transform).anchoredPosition3D=origin+Vector3.up*(lift*blend);transform.localScale=scale*(1+.012f*blend);if(outline){var c=outline.color;c.a=Mathf.Lerp(.15f,.8f,blend);outline.color=c;}}
}
public class UIReveal:MonoBehaviour {
 public CanvasGroup group;public float duration=.23f;float time;
 void Update(){time+=Time.unscaledDeltaTime;float t=Mathf.SmoothStep(0,1,time/duration);group.alpha=t;group.interactable=group.blocksRaycasts=t>.92f;if(t>=1)Destroy(this);}
}
public class SceneVeil:MonoBehaviour {
 public Image image;public float duration=.38f;float time;
 void Update(){time+=Time.unscaledDeltaTime;var c=image.color;c.a=1-Mathf.SmoothStep(0,1,time/duration);image.color=c;if(time>=duration)Destroy(gameObject);}
}
public class UIRotate:MonoBehaviour {public float speed=30;void Update(){transform.Rotate(0,0,speed*Time.unscaledDeltaTime);}}
}

