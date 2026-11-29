using UnityEngine;
using UnityEngine.UI;

namespace AnimeDungeon {
// Resolution-independent ornamentation; no stretched bitmap frames.
[RequireComponent(typeof(CanvasRenderer))]
public class CombatOrnament : MaskableGraphic {
 public enum Shape { Plate, Medallion, Heart, Gem }
 public Shape shape;
 public Color accent=new Color(.98f,.68f,.18f);
 static readonly Color goldLight=new Color(1,.9f,.57f),goldDark=new Color(.38f,.17f,.055f);
 protected override void OnPopulateMesh(VertexHelper vh){
  vh.Clear();var r=rectTransform.rect;
  if(shape==Shape.Medallion){
   Disc(vh,r,.5f,new Color(.08f,.035f,.03f,.96f));Ring(vh,r,.49f,.445f,goldLight,goldDark);Ring(vh,r,.435f,.416f,accent,goldLight);
   for(int i=0;i<8;i++){float a=i*Mathf.PI/4;Vector2 p=new Vector2(Mathf.Cos(a)*.462f,Mathf.Sin(a)*.462f);Diamond(vh,r,p,.025f,goldLight,goldDark);}
  }else if(shape==Shape.Heart){
   Heart(vh,r,1,goldDark);Heart(vh,r,.9f,goldLight);Heart(vh,r,.73f,new Color(.8f,.025f,.055f));
   Diamond(vh,r,new Vector2(-.14f,.17f),.09f,new Color(1,.62f,.53f),new Color(.9f,.14f,.18f));
  }else if(shape==Shape.Gem){Diamond(vh,r,Vector2.zero,.49f,goldLight,goldDark);Diamond(vh,r,Vector2.zero,.34f,Color.Lerp(accent,Color.white,.5f),accent);}
  else{
   Plate(vh,r,0,new Color(.11f,.045f,.035f,.96f),goldDark);
   Plate(vh,r,2,goldLight,goldDark);Plate(vh,r,5,new Color(.18f,.10f,.095f,.97f),new Color(.045f,.025f,.05f,.97f));
   for(int i=0;i<2;i++){float x=i==0?-.47f:.47f;Diamond(vh,r,new Vector2(x,0),.045f,goldLight,goldDark);}
  }
 }
 void Polygon(VertexHelper vh,Vector2[] points,Rect r,Color top,Color bottom){
  int start=vh.currentVertCount;Vector2 center=Vector2.zero;foreach(var p in points)center+=p;center/=points.Length;
  Vertex(vh,center,Color.Lerp(bottom,top,Mathf.InverseLerp(r.yMin,r.yMax,center.y)));
  foreach(var p in points)Vertex(vh,p,Color.Lerp(bottom,top,Mathf.InverseLerp(r.yMin,r.yMax,p.y)));
  for(int i=0;i<points.Length;i++)vh.AddTriangle(start,start+1+i,start+1+(i+1)%points.Length);
 }
 void Vertex(VertexHelper vh,Vector2 p,Color c){var v=UIVertex.simpleVert;v.position=p;v.color=c*color;vh.AddVert(v);}
 void Plate(VertexHelper vh,Rect r,float inset,Color top,Color bottom){
  float l=r.xMin+inset,t=r.yMax-inset,b=r.yMin+inset,rr=r.xMax-inset,bevel=Mathf.Min(13,(t-b)*.3f);
  Polygon(vh,new[]{new Vector2(l+bevel,t),new Vector2(rr-bevel,t),new Vector2(rr,(t+b)*.5f),new Vector2(rr-bevel,b),new Vector2(l+bevel,b),new Vector2(l,(t+b)*.5f)},r,top,bottom);
 }
 void Disc(VertexHelper vh,Rect r,float radius,Color tint){var pts=new Vector2[64];for(int i=0;i<64;i++){float a=i*Mathf.PI*2/64;pts[i]=r.center+new Vector2(Mathf.Cos(a)*r.width,Mathf.Sin(a)*r.height)*radius;}Polygon(vh,pts,r,tint,tint);}
 void Ring(VertexHelper vh,Rect r,float outer,float inner,Color top,Color bottom){
  int start=vh.currentVertCount;for(int i=0;i<=64;i++){float a=i*Mathf.PI*2/64;var p=new Vector2(Mathf.Cos(a)*r.width,Mathf.Sin(a)*r.height);var c=Color.Lerp(bottom,top,(Mathf.Sin(a)+1)*.5f);Vertex(vh,r.center+p*outer,c);Vertex(vh,r.center+p*inner,c);if(i>0){int n=start+i*2;vh.AddTriangle(n-2,n,n-1);vh.AddTriangle(n,n+1,n-1);}}
 }
 void Diamond(VertexHelper vh,Rect r,Vector2 center,float size,Color top,Color bottom){var c=r.center+Vector2.Scale(center,r.size);float w=Mathf.Min(r.width,r.height)*size;Polygon(vh,new[]{c+Vector2.up*w,c+Vector2.right*w*.7f,c-Vector2.up*w,c-Vector2.right*w*.7f},r,top,bottom);}
 void Heart(VertexHelper vh,Rect r,float scale,Color tint){var pts=new Vector2[64];for(int i=0;i<64;i++){float t=i*Mathf.PI*2/64;float x=16*Mathf.Pow(Mathf.Sin(t),3),y=13*Mathf.Cos(t)-5*Mathf.Cos(2*t)-2*Mathf.Cos(3*t)-Mathf.Cos(4*t);pts[i]=r.center+new Vector2(x*r.width/34,(y+2)*r.height/34)*scale;}Polygon(vh,pts,r,Color.Lerp(tint,Color.white,.12f),tint);}
}
}
