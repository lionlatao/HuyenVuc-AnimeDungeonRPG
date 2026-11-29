using UnityEngine;
using System.Collections.Generic;
namespace AnimeDungeon {
// Applied after retargeting and before impact resolution. Authored hand targets
// are solved as two linked bones; all positions and lengths use world metres.
[DefaultExecutionOrder(80)] public class HeroCombatPose:MonoBehaviour {
 public RigMotion motion;public DungeonGame game;
 float age,length,windup,releaseBlend;int basic;bool active,driven;SkillMechanic mechanic;Transform sword;TrailRenderer trail;
 Transform actor;Vector3 chest;float layerWeight;readonly List<Transform> overlayBones=new();Quaternion[] baseRotations,releaseOffsets;
 struct Finger {public Transform bone;public Quaternion rest;public bool right,thumb;}
 readonly List<Finger> fingers=new();
 public bool SwordStowed=>sword&&active&&basic==0;
 public float PoseAge=>age;
 void Start(){Setup();}
 void Setup(){if(!motion||overlayBones.Count>0)return;
  actor=motion.transform.parent?motion.transform.parent:motion.transform;
  foreach(string key in new[]{"pelvis","spine_01","spine_02","spine_03","neck_01","Head","clavicle_l","upperarm_l","lowerarm_l","hand_l","clavicle_r","upperarm_r","lowerarm_r","hand_r","thigh_l","calf_l","foot_l","thigh_r","calf_r","foot_r"}){var bone=motion.Bone(key);if(bone!=motion.transform&&!overlayBones.Contains(bone))overlayBones.Add(bone);}
  baseRotations=new Quaternion[overlayBones.Count];releaseOffsets=new Quaternion[overlayBones.Count];for(int i=0;i<releaseOffsets.Length;i++)releaseOffsets[i]=Quaternion.identity;
  var seen=new HashSet<Transform>();foreach(var skin in GetComponentsInChildren<SkinnedMeshRenderer>())foreach(var bone in skin.bones){if(!bone||!seen.Add(bone))continue;string n=bone.name;if(!(n.StartsWith("DEF-f_")||n.StartsWith("DEF-thumb")||n.Contains("HandIndex")||n.Contains("HandMiddle")||n.Contains("HandRing")||n.Contains("HandPinky")||n.Contains("HandThumb")))continue;fingers.Add(new Finger{bone=bone,rest=bone.localRotation,right=n.EndsWith(".R")||n.Contains("RightHand"),thumb=n.ToLowerInvariant().Contains("thumb")});}
 }
 public void Begin(SkillMechanic kind,float seconds,float preparation){Setup();mechanic=kind;length=seconds;windup=preparation;age=0;basic=0;active=true;driven=false;releaseBlend=0;}
 public void BeginBasic(int step,float seconds){Setup();basic=step;age=0;length=seconds;windup=seconds*(step==3?.22f:step==2?.18f:.16f)/.54f;active=true;driven=false;releaseBlend=0;if(trail)trail.Clear();}
 public void SetActionTime(float elapsed){driven=true;age=Mathf.Max(0,elapsed);}
 public Transform Limb(int step)=>motion.Bone(game.selected==1||step>=2?"hand_r":"hand_l");
 public Vector3 SwordTip=>sword?sword.TransformPoint(Vector3.up*1.15f):motion.Bone("hand_r").position;
 public void End(bool clearTrail=false){if(active)releaseBlend=1;active=false;driven=false;if(trail){trail.emitting=false;if(clearTrail)trail.Clear();}}
 public void CreateSword(){
  sword=new GameObject("Kusanagi / hand-mounted blade").transform;sword.SetParent(game.player.transform,false);SyncSword();
  var mesh=new Mesh();mesh.name="Forged katana";mesh.vertices=new[]{new Vector3(-.025f,-.22f,0),new Vector3(.025f,-.22f,0),new Vector3(-.035f,0,0),new Vector3(.035f,0,0),new Vector3(-.03f,1,0),new Vector3(.025f,1,0),new Vector3(.01f,1.16f,0),new Vector3(0,.05f,.025f),new Vector3(0,1,.02f)};
  mesh.triangles=new[]{0,2,1,1,2,3,2,7,4,7,8,4,4,8,6,8,5,6,7,3,8,3,5,8,4,5,2,2,5,3};mesh.RecalculateNormals();sword.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;var renderer=sword.gameObject.AddComponent<MeshRenderer>();var mat=new Material(Shader.Find("Universal Render Pipeline/Lit"));mat.color=new Color(.67f,.77f,.87f);mat.SetFloat("_Metallic",.85f);mat.SetFloat("_Smoothness",.8f);renderer.sharedMaterial=mat;
  var tip=new GameObject("Blade trail");tip.transform.SetParent(sword,false);tip.transform.localPosition=Vector3.up*.8f;trail=tip.AddComponent<TrailRenderer>();trail.sharedMaterial=SkillVFX.Energy;trail.startWidth=.2f;trail.endWidth=0;trail.time=.16f;trail.startColor=new Color(.56f,.4f,1,.7f);trail.endColor=Color.clear;trail.emitting=false;
 }
 // Follow in world space: FBX hand bones carry non-uniform scale around 28x.
 void SyncSword(){if(!sword||!motion)return;var hand=motion.Bone("hand_r");sword.localScale=Vector3.one;
  if(SwordStowed){var owner=game.player.transform;sword.position=owner.position-owner.forward*.12f-owner.right*.20f+Vector3.up*.82f;sword.rotation=Quaternion.LookRotation(-owner.forward,(-owner.right*.25f+Vector3.up*.95f).normalized);}
  else{sword.position=hand.position+hand.rotation*(Vector3.up*.02f);sword.rotation=hand.rotation*Quaternion.Euler(90,0,0);}
 }
 static float Ease(float value)=>Mathf.SmoothStep(0,1,Mathf.Clamp01(value));
 Vector3 P(float x,float y,float z)=>chest+actor.right*x+Vector3.up*y+actor.forward*z;
 void FingerPose(){foreach(var finger in fingers){float curl=0;if(sword&&!SwordStowed&&finger.right)curl=55;
  if(active){if(basic>0)curl=basic==3?45:finger.right==(basic==2||game.selected==1)?62:30;
   else if(mechanic==SkillMechanic.Fireball||mechanic==SkillMechanic.ShadowClones||mechanic==SkillMechanic.Sage||mechanic==SkillMechanic.Kurama||mechanic==SkillMechanic.Susanoo)curl=finger.thumb?15:25;
   else curl=finger.right?35:18;}
  finger.bone.localRotation=Quaternion.Slerp(finger.bone.localRotation,finger.rest*Quaternion.AngleAxis(finger.thumb?curl*.45f:curl,Vector3.right),1-Mathf.Exp(-Time.deltaTime*22));}
 }
 void Solve(string upper,string lower,string end,Vector3 target,Vector3 pole,float weight){
  var a=motion.Bone(upper);var b=motion.Bone(lower);var c=motion.Bone(end);if(a==motion.transform||b==motion.transform||c==motion.transform)return;
  Vector3 start=a.position;float first=Vector3.Distance(start,b.position),second=Vector3.Distance(b.position,c.position);var delta=target-start;float distance=delta.magnitude;if(first<.01f||second<.01f||distance<.001f)return;
  distance=Mathf.Clamp(distance,Mathf.Abs(first-second)+.005f,(first+second)*.975f);var direction=delta.normalized;target=start+direction*distance;
  var bend=Vector3.ProjectOnPlane(pole,direction);if(bend.sqrMagnitude<.001f)bend=Vector3.ProjectOnPlane(actor.right,direction);bend.Normalize();
  float along=Mathf.Clamp((first*first+distance*distance-second*second)/(2*distance),-first,first);float perpendicular=Mathf.Sqrt(Mathf.Max(0,first*first-along*along));var elbow=start+direction*along+bend*perpendicular;
  var rotation=Quaternion.FromToRotation(b.position-start,elbow-start)*a.rotation;a.rotation=Quaternion.Slerp(a.rotation,rotation,weight);
  rotation=Quaternion.FromToRotation(c.position-b.position,target-b.position)*b.rotation;b.rotation=Quaternion.Slerp(b.rotation,rotation,weight);
 }
 void Arm(bool right,Vector3 target,float weight=1){string s=right?"_r":"_l";Solve("upperarm"+s,"lowerarm"+s,"hand"+s,target,actor.right*(right?.8f:-.8f)+actor.forward*.2f-Vector3.up*.5f,layerWeight*weight);}
 void LateUpdate(){
  if(!motion||!game)return;Setup();if(!game.IsPlaying||driven&&game.motion==motion&&game.SkillRuntime&&game.SkillRuntime.Frozen){SyncSword();return;}
  FingerPose();if(!active){if(releaseBlend>0){releaseBlend=Mathf.Max(0,releaseBlend-Time.deltaTime/.14f);for(int i=0;i<overlayBones.Count;i++)baseRotations[i]=overlayBones[i].rotation;for(int i=0;i<overlayBones.Count;i++)overlayBones[i].rotation=baseRotations[i]*Quaternion.Slerp(Quaternion.identity,releaseOffsets[i],releaseBlend);}SyncSword();return;}
  if(!driven)age+=Time.deltaTime;
  for(int i=0;i<overlayBones.Count;i++)baseRotations[i]=overlayBones[i].rotation;
  float preparation=Ease(age/Mathf.Max(.01f,windup));float recoveryStart=basic>0?windup+length*(basic==3?.18f:.16f)/.54f:length-(game.SkillRuntime&&game.SkillRuntime.Cast!=null?game.SkillRuntime.Cast.data.recovery:.3f);
  float recovery=Ease((age-recoveryStart)/Mathf.Max(.01f,length-recoveryStart));layerWeight=Ease(age/.075f)*(1-recovery);float release=Ease((age-windup)/.12f);
  // Preserve the sampled torso and legs; layer hand aiming only.
  chest=motion.Bone("spine_03").position;
  if(basic>0)BasicPose(preparation,release);
  else SkillPose(preparation,release);
  for(int i=0;i<overlayBones.Count;i++)releaseOffsets[i]=Quaternion.Inverse(baseRotations[i])*overlayBones[i].rotation;
  SyncSword();if(trail)trail.emitting=basic>0&&age>=windup&&age<recoveryStart;
  if(!driven&&age>=length)End();
 }
 DungeonGame.Foe PoseTarget(){DungeonGame.Foe best=null;float closest=2.7f;foreach(var foe in game.foes){if(foe.dead||!foe.go)continue;var delta=foe.go.transform.position-actor.position;float distance=delta.magnitude;if(distance<closest&&Vector3.Dot(actor.forward,delta.normalized)>0){closest=distance;best=foe;}}return best;}
 void BasicPose(float preparation,float release){
  if(game.selected==1){
   // Real sword clips provide wrist arcs and edge alignment. Preserve their grip
   // rather than forcing the same straight punch target onto every slash.
   return;
  }
  float hit=Ease((age-windup)/.09f),follow=Ease((age-windup-.09f)/.14f);
  if(basic==3){Arm(false,P(-.3f,.02f,.12f),.25f);return;}
  bool right=basic==2;float side=right?1:-1;float reach=Mathf.Lerp(.06f,.64f,hit);reach=Mathf.Lerp(reach,.18f,follow);var strike=P(side*.16f,.02f,reach);var victim=PoseTarget();if(victim!=null)strike.y=Mathf.Lerp(strike.y,Mathf.Clamp(CombatHit.Center(victim).y,chest.y-.42f,chest.y+.2f),hit);Arm(right,strike,.38f);Arm(!right,P(-side*.3f,-.06f,.12f),.25f);
 }
 void SkillPose(float preparation,float release){
  switch(mechanic){
   case SkillMechanic.Rasengan:case SkillMechanic.Chidori:
    Arm(true,Vector3.Lerp(P(.28f,mechanic==SkillMechanic.Chidori?-.22f:.02f,-.22f),P(.14f,-.02f,.69f),release));Arm(false,Vector3.Lerp(P(.08f,.02f,.08f),P(-.4f,-.08f,-.15f),release));break;
   case SkillMechanic.Rocket:Arm(true,Vector3.Lerp(P(.26f,-.12f,.02f),P(.34f,-.24f,-.28f),release),.8f);Arm(false,Vector3.Lerp(P(-.24f,-.1f,.1f),P(-.35f,-.24f,-.25f),release),.8f);break;
   case SkillMechanic.ShadowStep:Arm(true,P(.2f,-.18f,-.12f));Arm(false,P(-.3f,-.1f,-.18f));break;
   case SkillMechanic.Fireball:
    Arm(true,P(.065f,.22f,.24f));Arm(false,P(-.065f,.18f,.23f));break;
   case SkillMechanic.Rasenshuriken:case SkillMechanic.Bomb:
    float high=mechanic==SkillMechanic.Rasenshuriken?.68f:.37f;Arm(true,Vector3.Lerp(P(.24f,high,-.08f),P(.17f,.05f,.7f),release));Arm(false,Vector3.Lerp(P(-.25f,.1f,.25f),P(-.4f,-.16f,-.14f),release));break;
   case SkillMechanic.IndraArrow:
    Arm(false,P(-.2f,.18f,.68f));Arm(true,motion.Bone("hand_l").position-actor.forward*(.5f*preparation+.08f*release)+actor.right*.025f);break;
   case SkillMechanic.Kirin:
    Arm(true,Vector3.Lerp(P(.22f,.66f,.05f),P(.18f,.38f,.6f),release));Arm(false,P(-.3f,-.12f,.1f));break;
   case SkillMechanic.Amaterasu:Arm(true,P(.12f,.22f,.15f));Arm(false,P(-.27f,-.2f,.06f));break;
   case SkillMechanic.Nagashi:
    Arm(true,Vector3.Lerp(P(.08f,.03f,.22f),P(.6f,-.04f,.18f),release));Arm(false,Vector3.Lerp(P(-.08f,.03f,.22f),P(-.6f,-.04f,.18f),release));break;
   case SkillMechanic.ChakraNova:case SkillMechanic.GrandExplosion:
    Arm(true,Vector3.Lerp(P(.12f,-.16f,.2f),P(.5f,.12f,.55f),release));Arm(false,Vector3.Lerp(P(-.12f,-.16f,.2f),P(-.5f,.12f,.55f),release));break;
   case SkillMechanic.BombRain:Arm(true,P(.44f,.6f,.15f));Arm(false,P(-.44f,.55f,.15f));break;
   case SkillMechanic.ChainBomb:
    float pulse=age<windup?0:Mathf.Sin(Mathf.Repeat((age-windup)/.2f,1)*Mathf.PI);Arm(true,P(.26f,.05f,.1f+pulse*.55f));Arm(false,P(-.3f,-.14f,.05f));break;
   case SkillMechanic.BombForm:Arm(true,P(.1f,.2f,.05f));Arm(false,P(-.16f,-.23f,.06f));break;
   case SkillMechanic.BloodRecovery:Arm(true,P(.02f,-.13f,.13f));Arm(false,P(-.12f,-.22f,.1f));break;
   default:
    float gesture=Mathf.Sin(preparation*Mathf.PI*3)*.025f;Arm(true,P(.055f,.04f+gesture,.25f));Arm(false,P(-.055f,.02f-gesture,.23f));break;
  }
 }
 void OnDestroy(){if(sword){var renderer=sword.GetComponent<MeshRenderer>();if(renderer)Destroy(renderer.sharedMaterial);var filter=sword.GetComponent<MeshFilter>();if(filter)Destroy(filter.sharedMesh);Destroy(sword.gameObject);}}
}
}
