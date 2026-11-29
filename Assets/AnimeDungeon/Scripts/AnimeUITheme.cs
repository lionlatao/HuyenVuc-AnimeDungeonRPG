using UnityEngine;
using UnityEngine.UI;

namespace AnimeDungeon {
public static class AnimeUITheme {
 public static readonly Color Ink=new(.03f,.04f,.08f),White=new(.96f,.97f,1f),Muted=new(.64f,.72f,.86f),Primary=new(1f,.82f,.32f),Violet=new(.52f,.32f,.96f),Pink=new(.96f,.28f,.58f),Cyan=new(.15f,.82f,.98f),Surface=new(.06f,.08f,.14f,.92f);
 static Sprite button;
 public static Sprite ButtonSprite {get{
  if(button)return button;const int w=256,h=96;var texture=new Texture2D(w,h,TextureFormat.RGBA32,false){name="Anime violet rose button",wrapMode=TextureWrapMode.Clamp,hideFlags=HideFlags.HideAndDontSave};
  Color left=new(.34f,.20f,.88f),mid=new(.58f,.20f,.78f),right=new(.86f,.24f,.56f),rim=new(1f,.86f,.52f);
  for(int y=0;y<h;y++)for(int x=0;x<w;x++){
   float tx=x/(float)(w-1),ty=y/(float)(h-1);
   var color=tx<.5f?Color.Lerp(left,mid,tx*2f):Color.Lerp(mid,right,(tx-.5f)*2f);
   color=Color.Lerp(color,Color.white,Mathf.Pow(ty,3f)*.14f);
   if(y>=h-3)color=Color.Lerp(color,rim,.48f);
   else if(y<3)color=Color.Lerp(color,new Color(.10f,.05f,.24f),.50f);
   float dx=Mathf.Max(9-x,x-(w-10)),dy=Mathf.Max(9-y,y-(h-10));
   float distance=new Vector2(Mathf.Max(0,dx),Mathf.Max(0,dy)).magnitude;
   if(distance>7.2f&&distance<=9f)color=Color.Lerp(color,rim,.62f);
   color.a=Mathf.Clamp01(9f-distance);
   texture.SetPixel(x,y,color);
  }
  texture.Apply();
  button=Sprite.Create(texture,new Rect(0,0,w,h),Vector2.one*.5f,100,0,SpriteMeshType.FullRect,new Vector4(14,14,14,14));button.name="Anime primary gradient";button.hideFlags=HideFlags.HideAndDontSave;return button;
 }}
 public static Color Panel(string name,Color original){
  if(original.a<.02f)return original;
  string lower=name.ToLowerInvariant();
  if(lower.Contains("track"))return new Color(.08f,.10f,.16f,Mathf.Max(.88f,original.a));
  if(original.r>.85f&&original.g>.85f&&original.b>.85f)return new Color(.055f,.075f,.13f,Mathf.Clamp(original.a,.84f,.95f));
  return original;
 }
 public static Color Text(Color requested,Transform parent){
  if(requested.a<.02f)return requested;
  if(requested.r<.2f&&requested.g<.2f&&requested.b<.35f){
   if(parent){
    var bg=parent.GetComponent<Graphic>();
    if(bg&&(bg.color.r*.299f+bg.color.g*.587f+bg.color.b*.114f)>.42f)return requested;
   }
   return new Color(White.r,White.g,White.b,requested.a);
  }
  return requested;
 }
}

// Vector gradient, ribbons and sparkles keep the whole UI scalable at runtime.
[RequireComponent(typeof(CanvasRenderer))]
public class AnimeBackdrop:MaskableGraphic {
 public bool revealWorld;
 float nextFrame;
 void Update(){if(Time.unscaledTime<nextFrame)return;nextFrame=Time.unscaledTime+1f/30;SetVerticesDirty();}
 protected override void OnPopulateMesh(VertexHelper vh){
  vh.Clear();var r=rectTransform.rect;
  Color left=new(.025f,.035f,.075f,revealWorld?.88f:1f),right=new(.065f,.045f,.13f,1f);
  if(revealWorld){
   float a=r.xMin+r.width*.34f,b=r.xMin+r.width*.58f;
   var mid=new Color(.03f,.04f,.085f,.52f);
   var clear=new Color(.03f,.04f,.085f,0);
   Quad(vh,new(r.xMin,r.yMin),new(a,r.yMin),new(a,r.yMax),new(r.xMin,r.yMax),left,mid,mid,left);
   Quad(vh,new(a,r.yMin),new(b,r.yMin),new(b,r.yMax),new(a,r.yMax),mid,clear,clear,mid);
  }
  else Quad(vh,new(r.xMin,r.yMin),new(r.xMax,r.yMin),new(r.xMax,r.yMax),new(r.xMin,r.yMax),left,right,right,left);
  var pink=new Color(.95f,.28f,.62f,revealWorld?.05f:.08f);var cyan=new Color(.12f,.78f,1f,revealWorld?.06f:.08f);
  Quad(vh,new(r.xMax-580,r.yMin),new(r.xMax-330,r.yMin),new(r.xMax+140,r.yMax),new(r.xMax-120,r.yMax),pink,pink,pink,pink);
  Quad(vh,new(r.xMin,r.yMin+40),new(r.xMin+400,r.yMin+40),new(r.xMin+120,r.yMax),new(r.xMin-160,r.yMax),cyan,cyan,cyan,cyan);
  for(int i=0;i<18;i++){float x=r.xMin+60+(i*197)%Mathf.Max(1,r.width-80),y=r.yMin+35+Mathf.Repeat(i*113+Time.unscaledTime*(5+i%3),Mathf.Max(1,r.height-65));float size=i%3==0?7:3.5f;var c=i%2==0?new Color(1f,.84f,.38f,.12f+.05f*Mathf.Sin(Time.unscaledTime+i)):new Color(.45f,.75f,1f,.12f+.05f*Mathf.Cos(Time.unscaledTime+i));int n=vh.currentVertCount;vh.AddVert(new Vector3(x,y+size),c,Vector2.zero);vh.AddVert(new Vector3(x+size*.55f,y),c,Vector2.zero);vh.AddVert(new Vector3(x,y-size),c,Vector2.zero);vh.AddVert(new Vector3(x-size*.55f,y),c,Vector2.zero);vh.AddTriangle(n,n+1,n+2);vh.AddTriangle(n,n+2,n+3);}
 }
 static void Quad(VertexHelper vh,Vector2 a,Vector2 b,Vector2 c,Vector2 d,Color ca,Color cb,Color cc,Color cd){int n=vh.currentVertCount;vh.AddVert(a,ca,Vector2.zero);vh.AddVert(b,cb,Vector2.zero);vh.AddVert(c,cc,Vector2.zero);vh.AddVert(d,cd,Vector2.zero);vh.AddTriangle(n,n+1,n+2);vh.AddTriangle(n,n+2,n+3);}
}
}
