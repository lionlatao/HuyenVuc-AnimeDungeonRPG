using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Rendering.Universal;

namespace AnimeDungeon {
// The cut-in renders the selected, supplied hero model rather than a generic silhouette.
public class HeroCutIn : MonoBehaviour {
 public DungeonGame game;public bool finisher;HeroSkill featured;float born;
 public float Age {get;private set;}
 public Camera PortraitCamera=>portraitCamera;
 CanvasGroup group;RectTransform content,portrait,aura;AnimeBurstGraphic burst;
 GameObject stage;Camera portraitCamera;RenderTexture texture;RigMotion pose;float duration;
 RectTransform Rect(string name,float x,float y,float w,float h,Transform parent){var go=new GameObject(name,typeof(RectTransform));go.layer=5;var r=go.GetComponent<RectTransform>();r.SetParent(parent,false);r.anchorMin=r.anchorMax=r.pivot=new Vector2(0,1);r.anchoredPosition=new Vector2(x,-y);r.sizeDelta=new Vector2(w,h);return r;}
 Text Text(string value,float x,float y,float w,float h,int size,Color tint,bool title=false){var t=Rect(value,x,y,w,h,content).gameObject.AddComponent<Text>();t.font=GameTypography.Choose(size,title);t.fontSize=size;t.color=tint;t.text=value;t.raycastTarget=false;t.horizontalOverflow=HorizontalWrapMode.Wrap;t.verticalOverflow=VerticalWrapMode.Truncate;var shadow=t.gameObject.AddComponent<Shadow>();shadow.effectColor=new Color(.015f,.01f,.03f,.9f);shadow.effectDistance=new Vector2(2,-2);return t;}
 public void Initialize(DungeonGame owner,bool finalBlow,HeroSkill skill=null){
  game=owner;featured=skill??owner.Skill(2);born=Time.realtimeSinceStartup;finisher=finalBlow;duration=finisher?1.05f:1.35f;
  owner.CombatSound("Ultimate_CutIn",finalBlow?.52f:.62f);
  group=gameObject.AddComponent<CanvasGroup>();group.blocksRaycasts=group.interactable=false;
  content=Rect("Cut-in composition",0,0,1280,720,transform);
  burst=Rect("Anime energy and speed lines",0,0,1280,720,content).gameObject.AddComponent<AnimeBurstGraphic>();burst.hero=game.selected;burst.accent=game.HeroColor;burst.raycastTarget=false;
  aura=Rect("CC0 energy corona",8,90,640,640,content);aura.pivot=new Vector2(.5f,.5f);aura.anchoredPosition=new Vector2(328,-366);
  var glow=aura.gameObject.AddComponent<RawImage>();glow.texture=Resources.Load<Texture2D>("VFX/"+(game.selected==2?"screen_smoke":game.selected==1?"screen_light":"screen_magic"));glow.color=new Color(game.HeroColor.r,game.HeroColor.g,game.HeroColor.b,.4f);glow.raycastTarget=false;
  portrait=Rect("Live hero close-up",40,84,586,586,content);var raw=portrait.gameObject.AddComponent<RawImage>();raw.raycastTarget=false;
  if(SystemInfo.graphicsDeviceType!=UnityEngine.Rendering.GraphicsDeviceType.Null){BuildPortrait();raw.texture=texture;}else raw.gameObject.SetActive(false);
  Text(finisher?"KẾT LIỄU":"TUYỆT KỸ",53,147,470,35,22,new Color(1,.89f,.6f));
  var name=Text(game.names[game.selected].ToUpperInvariant(),56,452,550,65,46,Color.white,true);name.transform.SetAsLastSibling();
  Text(featured.title,58,518,570,80,30,Color.Lerp(game.HeroColor,Color.white,.65f),true);
  Text(finisher?"MỘT ĐÒN • KHÉP LẠI TRẬN CHIẾN":"GIẢI PHÓNG SỨC MẠNH",60,604,550,24,13,new Color(.9f,.86f,.8f));
 }
 void BuildPortrait(){
  stage=new GameObject("Temporary ultimate portrait stage");stage.transform.position=new Vector3(2500,500,0);
  var actor=Instantiate(game.heroes[game.selected],stage.transform);actor.transform.localPosition=Vector3.zero;actor.transform.localRotation=Quaternion.Euler(0,165,0);foreach(var t in actor.GetComponentsInChildren<Transform>(true))t.gameObject.layer=8;
  AnimeStylizer.ApplyHero(actor,game.selected,1.15f);
  pose=actor.AddComponent<RigMotion>();pose.enabled=false;if(game.selected==2)pose.EnableThrowSet();
  int resolution=TouchPresentation.Enabled?(TouchPresentation.Quality==0?512:768):1024;texture=new RenderTexture(resolution,resolution,24,RenderTextureFormat.ARGB32);texture.name="Ultimate hero portrait";texture.Create();
  portraitCamera=new GameObject("Ultimate portrait camera").AddComponent<Camera>();portraitCamera.transform.SetParent(stage.transform,false);portraitCamera.transform.localPosition=new Vector3(0,1.12f,-2.9f);portraitCamera.transform.localRotation=Quaternion.identity;portraitCamera.fieldOfView=29;portraitCamera.nearClipPlane=.1f;portraitCamera.farClipPlane=12;portraitCamera.cullingMask=1<<8;portraitCamera.clearFlags=CameraClearFlags.SolidColor;portraitCamera.backgroundColor=Color.clear;portraitCamera.targetTexture=texture;portraitCamera.allowHDR=false;
  var data=portraitCamera.GetUniversalAdditionalCameraData();data.renderPostProcessing=false;data.volumeLayerMask=0;data.renderShadows=false;
  Light("Cut-in key",new Vector3(-1,2,-2),new Color(.8f,.88f,1),4.5f);Light("Cut-in rim",new Vector3(1,1.8f,.4f),game.HeroColor,5.5f);
 }
 void Light(string name,Vector3 p,Color tint,float strength){var l=new GameObject(name).AddComponent<Light>();l.transform.SetParent(stage.transform,false);l.transform.localPosition=p;l.type=LightType.Point;l.range=7;l.intensity=strength;l.color=tint;l.cullingMask=1<<8;}
 void Update(){
  if(!game||!(game.IsPlaying||game.IsFinishing)){Destroy(gameObject);return;}
  Age+=Mathf.Min(Time.unscaledDeltaTime,.05f);float enter=1-Mathf.Pow(1-Mathf.Clamp01(Age/.18f),3),exit=Mathf.SmoothStep(0,1,(Age-duration+.28f)/.28f);
  group.alpha=enter*(1-exit);content.anchoredPosition=new Vector2(-170*(1-enter)-70*exit,0);portrait.localScale=Vector3.one*(1+.025f*Age);
  aura.localRotation=Quaternion.Euler(0,0,Age*(game.selected==1?-17:9));aura.localScale=Vector3.one*(1+.035f*Mathf.Sin(Age*8));
  burst.age=Age;burst.SetVerticesDirty();
  if(pose){float time=game.selected==2?.23f+Age*.11f:.12f+Age*.09f;pose.Pose(featured.animation,time,1);}
  if(Age>=duration||Time.realtimeSinceStartup-born>2)Destroy(gameObject);
 }
 void OnDisable(){if(stage)stage.SetActive(false);}
 void OnDestroy(){if(stage){stage.SetActive(false);Destroy(stage);}if(texture){texture.Release();Destroy(texture);}}
}

// Animated, vector-drawn manga streaks retain sharp edges at 1080p and 1440p.
[RequireComponent(typeof(CanvasRenderer))]
public class AnimeBurstGraphic : MaskableGraphic {
 public int hero;public Color accent;public float age;
 Vector2 Point(float x,float y)=>new Vector2(rectTransform.rect.xMin+x,rectTransform.rect.yMax-y);
 void Quad(VertexHelper v,Vector2 a,Vector2 b,Vector2 c,Vector2 d,Color tint){int n=v.currentVertCount;foreach(var p in new[]{a,b,c,d}){var vertex=UIVertex.simpleVert;vertex.position=Point(p.x,p.y);vertex.color=tint;v.AddVert(vertex);}v.AddTriangle(n,n+1,n+2);v.AddTriangle(n,n+2,n+3);}
 void Line(VertexHelper v,Vector2 a,Vector2 b,float width,Color tint){var dir=(b-a).normalized;var n=new Vector2(-dir.y,dir.x)*width*.5f;Quad(v,a+n,b+n,b-n,a-n,tint);}
 static float Hash(int i)=>Mathf.Repeat(Mathf.Sin(i*37.31f+4.7f)*7182.17f,1);
 protected override void OnPopulateMesh(VertexHelper v){
  v.Clear();Quad(v,new Vector2(0,126),new Vector2(709,151),new Vector2(620,641),new Vector2(0,674),new Color(.015f,.015f,.045f,.84f));
  Quad(v,new Vector2(0,145),new Vector2(690,160),new Vector2(596,619),new Vector2(0,655),new Color(accent.r*.25f,accent.g*.25f,accent.b*.25f,.6f));
  Line(v,new Vector2(0,127),new Vector2(707,151),3,Color.Lerp(accent,Color.white,.4f));Line(v,new Vector2(0,674),new Vector2(622,641),3,accent);
  Vector2 center=new Vector2(330,365);
  for(int i=0;i<42;i++){
   float angle=Hash(i)*Mathf.PI*2,radius=240+Mathf.Repeat(Hash(i+80)*340+age*(120+Hash(i+130)*200),340);var d=new Vector2(Mathf.Cos(angle),Mathf.Sin(angle));var a=center+d*radius;var b=a+d*(24+Hash(i+70)*110);
   if(a.y<125||a.y>660||a.x>1000||b.y<120||b.y>675)continue;
   var c=Color.Lerp(accent,Color.white,Hash(i+15)*.65f);c.a=.3f+Hash(i+32)*.45f;Line(v,a,b,1+Hash(i+22)*4,c);
  }
  for(int j=0;j<6;j++){
   Vector2 p=new Vector2(j%2==0?50:590,170+j*67);for(int k=1;k<=7;k++){
    float pulse=Mathf.Sin(age*(hero==1?33:12)+j*4+k*2);var next=p+new Vector2((j%2==0?1:-1)*(16+Hash(j*18+k)*28),pulse*(hero==1?25:13)+13);
    var c=accent;c.a=.25f;Line(v,p,next,hero==1?9:15,c);c.a=.9f;Line(v,p,next,hero==1?2:4,c);if(hero==1)Line(v,p,next,.8f,new Color(.8f,.92f,1,.9f));p=next;
   }
  }
  if(hero==2)for(int i=0;i<18;i++){float x=40+Hash(i+51)*580,y=180+Mathf.Repeat(Hash(i+93)*430-age*65,430);float size=7+Hash(i+25)*24;Quad(v,new Vector2(x,y-size),new Vector2(x+size*.5f,y),new Vector2(x,y+size),new Vector2(x-size*.5f,y),new Color(.9f,.17f,.07f,.4f));}
 }
}
}
