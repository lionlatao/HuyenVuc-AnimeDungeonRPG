using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace AnimeDungeon {
// Retargets the supplied Universal Animation Library onto the actual imported skin bones.
// World-space bind compensation preserves each model's bone axes; actor translation stays controller-owned.
public class RigMotion : MonoBehaviour {
 public string state="Idle_Loop"; public float speed=1; public float movement; public bool isRigged;public float freezeUntil;
 Transform sample,pelvis;Vector3 pelvisRest,bindArmAxis;GameObject secondarySource;Vector3 secondaryPosition;Quaternion secondaryRotation,secondaryAlignment;readonly List<RetargetBone> secondaryBones=new();readonly HashSet<string> secondaryClips=new(); GameObject source; AnimationClip clip; float clock; string current;
 struct RetargetBone {public Transform src,dst;public Quaternion sourceBind,targetBind;}
 readonly List<RetargetBone> bones=new(); readonly Dictionary<string,AnimationClip> clips=new();
 Quaternion initialRoot,alignment=Quaternion.identity; Vector3 basePosition;float baseFoot,footOffset,footVelocity,locomotionRate=1;Transform leftFoot,rightFoot; Vector3 sourcePos; Quaternion sourceRot;Quaternion[] displayedPose,lowerGaitPose;bool[] lowerBoneMask;int pelvisIndex=-1;
 bool actionDriven,phasedAction;public bool ActionFrozen,SwordStance;float actionAge,actionWindup,actionActive,actionRecovery,actionContact=.3f,actionEnd=1;string actionClip,activeClip,recoveryClip;
 float combatMoveSpeed,gaitClock;bool combatSprint;
 public float ActionSampleTime{get;private set;}
 Quaternion[] transitionPose;float transitionTime,transitionLength=.12f;bool newAction;
 Quaternion[] idlePose;bool settleToIdle;
 void Awake(){Initialize();}
 public void Initialize(){if(source)return;var skin=GetComponentsInChildren<SkinnedMeshRenderer>().OrderByDescending(s=>s.bones.Length).FirstOrDefault();if(!skin){isRigged=false;return;}isRigged=true;
 var model=Resources.Load<GameObject>("Animations/UAL1_Standard");if(!model)return;
 source=Instantiate(model);source.name="Animation sampler";source.hideFlags=HideFlags.HideAndDontSave;foreach(var r in source.GetComponentsInChildren<Renderer>())r.enabled=false;foreach(var a in source.GetComponentsInChildren<Animator>())a.enabled=false;EnableRuntimeSampler(source);
 foreach(var c in Resources.LoadAll<AnimationClip>("Animations/UAL1_Standard"))if(!c.name.StartsWith("__"))clips[c.name.Split('|').Last()]=c;
 if(clips.TryGetValue("A_TPose",out var tp))tp.SampleAnimation(source,0);sourcePos=source.transform.position;sourceRot=source.transform.rotation;
 var src=source.GetComponentsInChildren<Transform>().GroupBy(t=>t.name).ToDictionary(g=>g.Key,g=>g.First());
 var dst=skin.bones.Where(t=>t!=null).GroupBy(t=>t.name).ToDictionary(g=>g.Key,g=>g.First());
 // Include non-weighted parents, but stay within this skin's own rig (Naruto and Sasuke are separate rigs).
 foreach(var b in skin.bones){for(var t=b;t!=null&&t!=transform;t=t.parent)if(!dst.ContainsKey(t.name))dst[t.name]=t;}
 var maps=new[]{("pelvis","DEF-spine","Hips"),("spine_01","DEF-spine.001","Spine"),("spine_02","DEF-spine.002","Spine1"),("spine_03","DEF-spine.003","Spine2"),("neck_01","DEF-spine.005","Neck"),("Head","DEF-spine.006","Head"),("clavicle_l","DEF-shoulder.L","LeftShoulder"),("upperarm_l","DEF-upper_arm.L","LeftArm"),("lowerarm_l","DEF-forearm.L","LeftForeArm"),("hand_l","DEF-hand.L","LeftHand"),("clavicle_r","DEF-shoulder.R","RightShoulder"),("upperarm_r","DEF-upper_arm.R","RightArm"),("lowerarm_r","DEF-forearm.R","RightForeArm"),("hand_r","DEF-hand.R","RightHand"),("thigh_l","DEF-thigh.L","LeftUpLeg"),("calf_l","DEF-shin.L","LeftLeg"),("foot_l","DEF-foot.L","LeftFoot"),("thigh_r","DEF-thigh.R","RightUpLeg"),("calf_r","DEF-shin.R","RightLeg"),("foot_r","DEF-foot.R","RightFoot")};
 initialRoot=transform.rotation;basePosition=transform.localPosition;
 foreach(var (s,rig,mix) in maps){if(!src.TryGetValue(s,out var st))continue;Transform dt=null;if(!dst.TryGetValue(rig,out dt))dst.TryGetValue("mixamorig:"+mix,out dt);if(!dt)dst.TryGetValue(rig.Replace("DEF-",""),out dt);if(!dt)continue;bones.Add(new RetargetBone{src=st,dst=dt,sourceBind=st.rotation,targetBind=Quaternion.Inverse(initialRoot)*dt.rotation});}
 var left=bones.Find(b=>b.src.name=="upperarm_l");var right=bones.Find(b=>b.src.name=="upperarm_r");if(left.dst&&right.dst){var from=left.src.position-right.src.position;var to=Quaternion.Inverse(transform.rotation)*(left.dst.position-right.dst.position);from.y=to.y=0;bindArmAxis=to;alignment=Quaternion.AngleAxis(Vector3.SignedAngle(from,to,Vector3.up),Vector3.up);}Calibrate();leftFoot=bones.Find(b=>b.src.name=="foot_l").dst;rightFoot=bones.Find(b=>b.src.name=="foot_r").dst;if(leftFoot&&rightFoot)baseFoot=Mathf.Min(transform.InverseTransformPoint(leftFoot.position).y,transform.InverseTransformPoint(rightFoot.position).y);pelvis=Bone("pelvis");pelvisRest=pelvis.localPosition;
 lowerBoneMask=new bool[bones.Count];lowerGaitPose=new Quaternion[bones.Count];
 for(int i=0;i<bones.Count;i++){
  string bn=bones[i].src.name;
  if(bn=="pelvis")pelvisIndex=i;
  if(bn=="thigh_l"||bn=="calf_l"||bn=="foot_l"||bn=="thigh_r"||bn=="calf_r"||bn=="foot_r")lowerBoneMask[i]=true;
 }
 foreach(var a in GetComponentsInChildren<Animator>())a.enabled=false;Pose("Idle_Loop",0,1);
 }
 public void EnableZombieSet(){foreach(var c in Resources.LoadAll<AnimationClip>("Animations/UAL2_Standard")){var key=c.name.Split('|').Last();if(!c.name.StartsWith("__")&&key.StartsWith("Zombie_"))clips[key]=c;}}
 public void EnableThrowSet(){foreach(var c in Resources.LoadAll<AnimationClip>("Animations/UAL2_Standard")){var key=c.name.Split('|').Last();if(!c.name.StartsWith("__")&&key.Contains("Throw"))clips[key]=c;}}
 void PrepareSecondarySampler(){if(secondarySource)return;var prefab=Resources.Load<GameObject>("Animations/UAL2_Standard");if(!prefab)return;secondarySource=Instantiate(prefab);secondarySource.name="Combat animation sampler / UAL2";secondarySource.hideFlags=HideFlags.HideAndDontSave;foreach(var renderer in secondarySource.GetComponentsInChildren<Renderer>())renderer.enabled=false;foreach(var animator in secondarySource.GetComponentsInChildren<Animator>())animator.enabled=false;EnableRuntimeSampler(secondarySource);var tpose=Resources.LoadAll<AnimationClip>("Animations/UAL2_Standard").FirstOrDefault(c=>!c.name.StartsWith("__")&&c.name.EndsWith("|A_TPose"));if(tpose)tpose.SampleAnimation(secondarySource,0);secondaryPosition=secondarySource.transform.position;secondaryRotation=secondarySource.transform.rotation;var named=secondarySource.GetComponentsInChildren<Transform>().GroupBy(t=>t.name).ToDictionary(g=>g.Key,g=>g.First());
  if(named.TryGetValue("upperarm_l",out var left)&&named.TryGetValue("upperarm_r",out var right)){var from=left.position-right.position;from.y=0;secondaryAlignment=Quaternion.AngleAxis(Vector3.SignedAngle(from,bindArmAxis,Vector3.up),Vector3.up);}else secondaryAlignment=alignment;
  foreach(var original in bones){var src=named.TryGetValue(original.src.name,out var mapped)?mapped:original.src;secondaryBones.Add(new RetargetBone{src=src,dst=original.dst,sourceBind=src.rotation,targetBind=original.targetBind});}
 }
 public void EnableCombatSet(){PrepareSecondarySampler();foreach(var c in Resources.LoadAll<AnimationClip>("Animations/UAL2_Standard")){var key=c.name.Split('|').Last();if(!c.name.StartsWith("__")&&(key.StartsWith("Sword_")||key.StartsWith("Melee_")||key.StartsWith("Slide_")||key.Contains("Throw"))){clips[key]=c;secondaryClips.Add(key);}}}
 public void PlayAction(string name,float preparation,float active,float recovery,float contact=.3f,float end=1,bool settle=false){newAction=true;settleToIdle=settle;actionDriven=true;phasedAction=false;actionAge=0;actionClip=HasClip(name)?name:"Punch_Cross";actionWindup=Mathf.Max(.01f,preparation);actionActive=Mathf.Max(.01f,active);actionRecovery=Mathf.Max(.01f,recovery);actionContact=contact;actionEnd=Mathf.Max(contact+.05f,end);state=actionClip;clock=0;}
 public void PlayPhasedAction(string preparationClip,string releaseClip,string returnClip,float preparation,float active,float recovery){PlayAction(preparationClip,preparation,active,recovery);phasedAction=true;activeClip=HasClip(releaseClip)?releaseClip:actionClip;recoveryClip=HasClip(returnClip)?returnClip:"Idle_Loop";}
 public void SetActionTime(float elapsed){actionAge=Mathf.Max(0,elapsed);if(actionClip!=null)actionDriven=true;}
 public void ClearAction(){actionDriven=false;ActionFrozen=false;Play("Idle_Loop");}
 void ActionSample(out string name,out float time){
  name=actionClip;float fraction;
  if(phasedAction){if(actionAge<actionWindup)fraction=actionAge/actionWindup;else if(actionAge<actionWindup+actionActive){name=activeClip;float elapsed=actionAge-actionWindup;if(Gait(name)||name=="Slide_Loop"){time=elapsed*(name=="Slide_Loop"?1:1.35f);return;}fraction=elapsed/actionActive;}else{name=recoveryClip;fraction=(actionAge-actionWindup-actionActive)/actionRecovery;}time=Mathf.Clamp01(fraction)*Mathf.Max(.001f,ClipDuration(name)-.001f);return;}
  float afterContact=Mathf.Lerp(actionContact,actionEnd,.43f);
  if(actionAge<actionWindup){float u=actionAge/actionWindup;fraction=Mathf.Lerp(0,actionContact,u*u);}
  else if(actionAge<actionWindup+actionActive){float u=(actionAge-actionWindup)/actionActive;fraction=Mathf.Lerp(actionContact,afterContact,1-(1-u)*(1-u));}
  else fraction=Mathf.Lerp(afterContact,actionEnd,Mathf.SmoothStep(0,1,(actionAge-actionWindup-actionActive)/actionRecovery));
  time=Mathf.Clamp01(fraction)*Mathf.Max(.001f,ClipDuration(name)-.001f);
 }
 public bool HasClip(string name)=>clips.ContainsKey(name);
 public static void EnableRuntimeSampler(GameObject target){var animator=target.GetComponent<Animator>();if(!animator)animator=target.AddComponent<Animator>();animator.runtimeAnimatorController=null;animator.applyRootMotion=false;animator.cullingMode=AnimatorCullingMode.AlwaysAnimate;animator.enabled=true;}
 public void SetCombatMoveState(float metresPerSecond,bool sprint){combatMoveSpeed=metresPerSecond;combatSprint=sprint;}
 public void Locomotion(float metresPerSecond,bool sprint){
  if(metresPerSecond<.25f){Play("Idle_Loop");return;}
  string next=sprint?"Sprint_Loop":"Jog_Fwd_Loop";float desired=Mathf.Clamp(metresPerSecond/(sprint?6:3),.55f,1.65f);
  locomotionRate=Mathf.MoveTowards(locomotionRate,desired,Time.deltaTime*4);Play(next,locomotionRate);
 }
 public float ClipDuration(string name)=>clips.TryGetValue(name,out var found)?found.length:1;
 public Transform Bone(string sourceName){var bone=bones.Find(b=>b.src.name==sourceName);return bone.dst?bone.dst:transform;}
 void Calibrate(){
 foreach(var pair in new[]{("upperarm_l","lowerarm_l"),("lowerarm_l","hand_l"),("upperarm_r","lowerarm_r"),("lowerarm_r","hand_r"),("thigh_l","calf_l"),("calf_l","foot_l"),("thigh_r","calf_r"),("calf_r","foot_r")}){var a=bones.Find(b=>b.src.name==pair.Item1);var b=bones.Find(v=>v.src.name==pair.Item2);if(!a.dst||!b.dst)continue;Vector3 from=b.dst.position-a.dst.position;Vector3 to=transform.rotation*alignment*(b.src.position-a.src.position);if(from.sqrMagnitude>.00001f&&to.sqrMagnitude>.00001f)a.dst.rotation=Quaternion.FromToRotation(from,to)*a.dst.rotation;}
 for(int i=0;i<bones.Count;i++){var b=bones[i];b.targetBind=Quaternion.Inverse(transform.rotation)*b.dst.rotation;bones[i]=b;}
 }
 static bool Gait(string name)=>name=="Jog_Fwd_Loop"||name=="Sprint_Loop"||name=="Walk_Loop";
 public void Play(string name,float rate=1){if(name=="Idle_Loop"&&SwordStance&&HasClip("Sword_Idle"))name="Sword_Idle";actionDriven=false;speed=rate;if(state==name)return;float phase=Gait(state)&&Gait(name)?clock/Mathf.Max(.01f,ClipDuration(state)):0;state=name;clock=phase*ClipDuration(name);}
 void LateUpdate(){
  if(ActionFrozen||Time.unscaledTime<freezeUntil)return;
  if(combatMoveSpeed>.35f){
   float gaitRate=Mathf.Clamp(combatMoveSpeed/(combatSprint?6f:3.2f),.6f,1.6f);
   gaitClock+=Time.deltaTime*gaitRate;
  }
  if(actionDriven){ActionSample(out var name,out var time);state=name;ActionSampleTime=time;Pose(name,time,1-Mathf.Exp(-Time.deltaTime*24));}
  else{clock+=Time.deltaTime*speed;Pose(state,clock,1-Mathf.Exp(-Time.deltaTime*20));}
 }
 public void Pose(string name,float time,float blend=1){if(!source)return;
 if(current!=name||newAction){
  transitionPose=new Quaternion[bones.Count];for(int i=0;i<bones.Count;i++)transitionPose[i]=Quaternion.Inverse(transform.rotation)*bones[i].dst.rotation;
  transitionLength=actionDriven?(phasedAction?.10f:.065f):.15f;transitionTime=0;newAction=false;current=name;clips.TryGetValue(name,out clip);
 }if(!clip)return;
 float lowerBlend=0f;
 if(actionDriven&&combatMoveSpeed>.42f&&name!="Sprint_Loop"&&name!="Slide_Loop"&&lowerBoneMask!=null&&lowerBoneMask.Length==bones.Count){
  string gaitName=combatSprint&&clips.ContainsKey("Sprint_Loop")?"Sprint_Loop":"Jog_Fwd_Loop";
  if(clips.TryGetValue(gaitName,out var gaitClip)&&gaitClip){
   float gt=Mathf.Repeat(gaitClock,Mathf.Max(.01f,gaitClip.length));
   gaitClip.SampleAnimation(source,gt);
   source.transform.SetPositionAndRotation(sourcePos,sourceRot);
   for(int i=0;i<bones.Count;i++){
    if(lowerBoneMask[i]||i==pelvisIndex){
     var gb=bones[i];
     lowerGaitPose[i]=alignment*(gb.src.rotation*Quaternion.Inverse(gb.sourceBind))*Quaternion.Inverse(alignment)*gb.targetBind;
    }
   }
   lowerBlend=Mathf.Clamp01((combatMoveSpeed-.42f)/1.35f);
  }
 }
 bool looping=name.Contains("Loop")||name=="A_TPose"||name=="Sword_Idle";float sampleTime=looping?Mathf.Repeat(time,Mathf.Max(.01f,clip.length)):Mathf.Clamp(time,0,Mathf.Max(.001f,clip.length-.001f));bool secondary=secondarySource&&secondaryClips.Contains(name);var sampled=secondary?secondarySource:source;var mappedBones=secondary?secondaryBones:bones;var axis=secondary?secondaryAlignment:alignment;clip.SampleAnimation(sampled,sampleTime);sampled.transform.SetPositionAndRotation(secondary?secondaryPosition:sourcePos,secondary?secondaryRotation:sourceRot);
 if(displayedPose==null||displayedPose.Length!=bones.Count){displayedPose=new Quaternion[bones.Count];for(int i=0;i<bones.Count;i++)displayedPose[i]=Quaternion.Inverse(transform.rotation)*bones[i].dst.rotation;}
 transform.localPosition=basePosition;if(pelvis)pelvis.localPosition=pelvisRest;
 transitionTime=blend>=.999f?transitionLength:transitionTime+Time.deltaTime;float cross=Mathf.SmoothStep(0,1,Mathf.Clamp01(transitionTime/transitionLength));
 float settle=actionDriven&&settleToIdle?Mathf.SmoothStep(0,1,Mathf.Clamp01((actionAge-actionWindup-actionActive)/actionRecovery)):0;
 for(int i=0;i<bones.Count;i++){
  var b=mappedBones[i];
  var desired=axis*(b.src.rotation*Quaternion.Inverse(b.sourceBind))*Quaternion.Inverse(axis)*b.targetBind;
  if(lowerBlend>.001f){
   if(lowerBoneMask[i])desired=Quaternion.Slerp(desired,lowerGaitPose[i],lowerBlend);
   else if(i==pelvisIndex)desired=Quaternion.Slerp(desired,lowerGaitPose[i],lowerBlend*.58f);
  }
  if(settle>0&&idlePose!=null)desired=Quaternion.Slerp(desired,idlePose[i],settle);
  displayedPose[i]=transitionPose!=null&&cross<1?Quaternion.Slerp(transitionPose[i],desired,cross):desired;
  b.dst.rotation=transform.rotation*displayedPose[i];
 }
 if(idlePose==null&&name=="Idle_Loop")idlePose=(Quaternion[])displayedPose.Clone();
 if(actionDriven)ConstrainCombatTorso();
 if(leftFoot&&rightFoot){float currentFoot=Mathf.Min(transform.InverseTransformPoint(leftFoot.position).y,transform.InverseTransformPoint(rightFoot.position).y);float desired=Mathf.Clamp(baseFoot-currentFoot,-.2f,.4f);footOffset=blend>=.999f?desired:Mathf.SmoothDamp(footOffset,desired,ref footVelocity,.065f,10,Time.deltaTime);transform.localPosition=basePosition+Vector3.up*footOffset;}}
 void ConstrainCombatTorso(){
  // Retargeted packs contain very deep bends/spins. Correct the whole upper
  // chain once, preserving its child rotations and the imported skin lengths.
  var spine=Bone("spine_01");var neck=Bone("neck_01");if(spine==transform||neck==transform)return;
  var direction=neck.position-spine.position;float lean=Vector3.Angle(Vector3.up,direction);const float maxLean=32;
  if(lean>maxLean&&direction.sqrMagnitude>.0001f){var bounded=Vector3.RotateTowards(Vector3.up,direction.normalized,maxLean*Mathf.Deg2Rad,0);spine.rotation=Quaternion.FromToRotation(direction,bounded)*spine.rotation;}
  var hipAxis=Vector3.ProjectOnPlane(Bone("thigh_r").position-Bone("thigh_l").position,Vector3.up);var shoulders=Vector3.ProjectOnPlane(Bone("clavicle_r").position-Bone("clavicle_l").position,Vector3.up);
  if(hipAxis.sqrMagnitude>.0001f&&shoulders.sqrMagnitude>.0001f){float twist=Vector3.SignedAngle(hipAxis,shoulders,Vector3.up);float limited=Mathf.Clamp(twist,-48,48);spine.rotation=Quaternion.AngleAxis(limited-twist,Vector3.up)*spine.rotation;}
 }
 void OnDestroy(){if(secondarySource){if(Application.isPlaying)Destroy(secondarySource);else DestroyImmediate(secondarySource);}if(source){if(Application.isPlaying)Destroy(source);else DestroyImmediate(source);}}
}
}
