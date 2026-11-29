using System.Collections.Generic;
using UnityEngine;
namespace AnimeDungeon {
public static class CombatHit {
 public static Vector3 Center(DungeonGame.Foe foe)=>foe.go.transform.TransformPoint(foe.controller?foe.controller.center:Vector3.up);
 public static float SegmentDistance(Vector3 p,Vector3 a,Vector3 b){var d=b-a;return Vector3.Distance(p,a+d*(d.sqrMagnitude>.0001f?Mathf.Clamp01(Vector3.Dot(p-a,d)/d.sqrMagnitude):0));}
 public static bool FirstSphereContact(Vector3 from,Vector3 to,Vector3 center,float radius,out float fraction){
  fraction=0;var offset=from-center;float c=offset.sqrMagnitude-radius*radius;if(c<=0)return true;
  var delta=to-from;float a=delta.sqrMagnitude;if(a<.000001f)return false;
  float b=Vector3.Dot(offset,delta),discriminant=b*b-a*c;if(discriminant<0)return false;
  float t=(-b-Mathf.Sqrt(discriminant))/a;if(t<0||t>1)return false;fraction=t;return true;
 }
 static readonly List<DungeonGame.Foe> sweepSnapshot=new(32);
 public static int Sweep(DungeonGame game,Vector3 a,Vector3 b,float radius,float damage,float knock,float stun,HashSet<DungeonGame.Foe> hit=null){
  if(!game||!game.IsPlaying)return 0;int count=0;
  RiftCrystal.CheckSweep(game,a,b,radius,damage);
  sweepSnapshot.Clear();
  for(int i=0;i<game.foes.Count;i++)sweepSnapshot.Add(game.foes[i]);
  for(int i=0;i<sweepSnapshot.Count;i++){
   var f=sweepSnapshot[i];
   if(f==null||f.dead||!f.go||hit!=null&&hit.Contains(f))continue;
   var center=Center(f);float body=f.boss?1.2f:f.controller?f.controller.radius:.45f;
   if(SegmentDistance(center,a,b)>radius+body||Physics.Linecast(a,center,1<<0,QueryTriggerInteraction.Ignore))continue;
   hit?.Add(f);game.ApplyCombatHit(f,damage,knock,stun);count++;
  }
  return count;
 }
 public static int Area(DungeonGame game,Vector3 p,float radius,float damage,float knock=2,float stun=.2f,HashSet<DungeonGame.Foe> hit=null)=>Sweep(game,p,p,radius,damage,knock,stun,hit);
}
}
