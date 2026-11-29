using System.Collections.Generic;
using UnityEngine;
namespace AnimeDungeon {
// Original vector-style symbols for extra skills without a suitable supplied icon.
public static class SkillIconFactory {
 static readonly Dictionary<SkillMechanic,Sprite> cache=new();
 public static Sprite Get(SkillMechanic mechanic,Color accent){if(cache.TryGetValue(mechanic,out var sprite))return sprite;const int size=128;var tex=new Texture2D(size,size,TextureFormat.RGBA32,false);tex.name="Skill symbol / "+mechanic;var pixels=new Color[size*size];
  for(int y=0;y<size;y++)for(int x=0;x<size;x++){var p=new Vector2(x-63.5f,y-63.5f);float r=p.magnitude,angle=Mathf.Atan2(p.y,p.x);float glow=Mathf.Exp(-r*r/1500);Color color=Color.Lerp(new Color(.025f,.035f,.075f),accent,glow*.22f);bool mark=false;int id=(int)mechanic;
   if(mechanic==SkillMechanic.IndraArrow)mark=CombatHit.SegmentDistance(new Vector3(x,y),new Vector3(30,30),new Vector3(99,99))<2||Mathf.Abs(r-38)<2&&p.x<0||x>82&&y>82&&Mathf.Abs(x-y)<13;
   else if(mechanic==SkillMechanic.Susanoo)mark=Mathf.Abs(p.y%13)<2&&Mathf.Abs(p.x)<30&&Mathf.Abs(p.y)<35||Mathf.Abs(Mathf.Abs(p.x)-36)<3&&p.y<35&&p.y>-35;
   else if(mechanic==SkillMechanic.Amaterasu||mechanic==SkillMechanic.Fireball)mark=r<31+Mathf.Sin(angle*5+id)*8&&r>17+Mathf.Sin(angle*5+id)*6||p.y>0&&Mathf.Abs(p.x)<12-p.y*.15f&&p.y<48;
   else if(mechanic==SkillMechanic.BombRain)mark=(new Vector2(p.x+26,p.y+19).magnitude<12)||(new Vector2(p.x,p.y-22).magnitude<14)||(new Vector2(p.x-27,p.y+15).magnitude<11);
   else if(mechanic==SkillMechanic.BombForm)mark=Mathf.Abs(r-31)<4||Mathf.Abs(p.y)<3&&Mathf.Abs(p.x)<29||p.y>31&&Mathf.Abs(p.x)<4;
   else if(mechanic==SkillMechanic.ChainBomb)mark=Mathf.Abs(r-26)<5&&Mathf.Sin(angle*4)>-.2f||Mathf.Abs(p.x)<3&&Mathf.Abs(p.y)<44;
   else if(mechanic==SkillMechanic.Sage)mark=Mathf.Abs(p.y-p.x*.45f)<3&&Mathf.Abs(p.x)<35||r<14||Mathf.Abs(p.y+22)<3&&Mathf.Abs(p.x)<27;
   else mark=Mathf.Abs(r-(26+Mathf.Sin(angle*(3+id%4))*8))<4||Mathf.Abs(p.x)<3&&Mathf.Abs(p.y)<42;
   if(mark)color=Color.Lerp(accent,Color.white,.7f);if(Mathf.Abs(r-58)<1.5f)color=Color.Lerp(accent,new Color(1,.8f,.4f),.5f);if(r>62)color.a=0;pixels[y*size+x]=color;
  }tex.SetPixels(pixels);tex.Apply();sprite=Sprite.Create(tex,new Rect(0,0,size,size),Vector2.one*.5f);cache[mechanic]=sprite;return sprite;
 }
}
}
