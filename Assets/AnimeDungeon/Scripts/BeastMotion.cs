using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace AnimeDungeon {
// Keep controller translation separate from animation, including clips with baked root motion.
[DefaultExecutionOrder(60)]
public class BeastMotion : MonoBehaviour {
 public string state="idleBreathe";public float rate=1;public bool boss;
 public float moveSpeed;public float poseDuration=1;
 public string ActiveClip=>clip?clip.name:retarget?retarget.state:"procedural";
 public bool HasNativeClip=>clip;
 AnimationClip clip,nativeLoop;string current;float clock,gait,blend;
 GameObject model;RigMotion retarget;CreatureDeformer creature;EnemySkin skin;bool spider;
 Vector3 position,scale;Quaternion rotation;
 Transform[] joints;Vector3[] previousPosition;Quaternion[] previousRotation,restRotation;Vector3[] restPosition;
 readonly Dictionary<string,AnimationClip> clips=new();readonly List<Transform> legs=new();
 void Awake(){
  model=transform.childCount>0?transform.GetChild(0).gameObject:gameObject;
  position=model.transform.localPosition;rotation=model.transform.localRotation;scale=model.transform.localScale;
  foreach(var a in model.GetComponentsInChildren<Animator>())a.enabled=false;
  skin=GetComponent<EnemySkin>();spider=model.name.Contains("Ragno");
  if(skin&&skin.proceduralCreature){creature=model.AddComponent<CreatureDeformer>();return;}
  if(skin){retarget=model.AddComponent<RigMotion>();retarget.enabled=false;if(skin.zombieMotion)retarget.EnableZombieSet();return;}
  RigMotion.EnableRuntimeSampler(model);
  joints=model.GetComponentsInChildren<Transform>().Where(t=>t!=model.transform).ToArray();
  previousPosition=new Vector3[joints.Length];previousRotation=new Quaternion[joints.Length];
  restPosition=joints.Select(t=>t.localPosition).ToArray();restRotation=joints.Select(t=>t.localRotation).ToArray();
  nativeLoop=Resources.LoadAll<AnimationClip>(spider?"Models/ragno-monster/source/Ragno monster":"Models/dog-monster/source/Doggy").Where(c=>!c.name.StartsWith("__")&&!c.name.Contains("Camera")).OrderByDescending(c=>c.length).FirstOrDefault();
  string[] legNames=spider?new[]{"Bone.005","Bone.011","Bone.017","Bone.023"}:new[]{"DEF-front_thigh.L","DEF-front_thigh.R","DEF-thigh.L","DEF-thigh.R"};
  foreach(var name in legNames){var bone=joints.FirstOrDefault(t=>t.name==name);if(bone)legs.Add(bone);}
 }
 public void Play(string value){if(state==value)return;state=value;clock=0;current=null;blend=0;}
 public void AttackPose(string value,float duration){poseDuration=Mathf.Max(.15f,duration);Play(value);}
 void LateUpdate(){
  float dt=Time.deltaTime;if(dt<=0)return;if(creature){creature.state=state;creature.speed=moveSpeed;return;}clock+=dt*rate;gait+=dt*Mathf.Max(.15f,moveSpeed)*5.2f;
  string lower=state.ToLowerInvariant();bool death=lower.Contains("death"),hit=lower.Contains("hit"),moving=state=="walk"||state=="run",attack=lower.Contains("attack")||lower.Contains("bite")||lower.Contains("fire");
  if(retarget){
   string pose=death?"Death01":hit?"Hit_Chest":moving?(skin.zombieMotion?"Zombie_Walk_Fwd_Loop":"Jog_Fwd_Loop"):attack?(skin.zombieMotion?"Zombie_Scratch":"Punch_Cross"):(skin.zombieMotion?"Zombie_Idle_Loop":"Idle_Loop");
   if(current!=state){current=state;retarget.Play(pose);}
   float rateScale=attack?(skin.zombieMotion?1.8f:.55f)/poseDuration:moving?Mathf.Clamp(moveSpeed/(skin.zombieMotion?1.8f:2.8f),.35f,2):death?1.2f:1;
   float sampleTime=clock*rateScale;
   if(death||hit||attack)sampleTime=Mathf.Min(sampleTime,Mathf.Max(.001f,retarget.ClipDuration(pose)-.001f));
   retarget.Pose(pose,sampleTime,1-Mathf.Exp(-dt*18));return;
  }
  Vector3 oldPosition=model.transform.localPosition;Quaternion oldRotation=model.transform.localRotation;
  for(int i=0;i<joints.Length;i++){previousPosition[i]=joints[i].localPosition;previousRotation[i]=joints[i].localRotation;}
  if(current!=state){current=state;
   if(boss){if(!clips.TryGetValue(state,out clip)){clip=Resources.LoadAll<AnimationClip>("Models/cerberus/Extracted/Animations/CERBERUS@"+state).FirstOrDefault(c=>!c.name.StartsWith("__"));clips[state]=clip;}}
   else clip=nativeLoop;
  }
  // CameraAction clips on Doggy are not skeletal animation. Use the actual rigAction.
  if(clip){float t=clock;
   if(boss){if(attack)t=clock*clip.length/poseDuration;else if(moving)t=clock*Mathf.Clamp(moveSpeed/2.6f,.35f,2);t=death||hit||attack?Mathf.Min(t,clip.length-.001f):t%clip.length;}
   else t=moving?gait*.12f%clip.length:.2f+Mathf.Sin(clock*1.4f)*.025f;
   clip.SampleAnimation(model,t);
  }else for(int i=0;i<joints.Length;i++){joints[i].localPosition=restPosition[i];joints[i].localRotation=restRotation[i];}
  model.transform.SetLocalPositionAndRotation(position,rotation);model.transform.localScale=scale;
  if(!boss){
   // The supplied animals each have one unnamed take, with no separate attack clips.
   // Layer a small alternating gait and body anticipation over their real skin rig.
   if(moving)for(int i=0;i<legs.Count;i++){float phase=gait+(i==0||i==3?0:Mathf.PI);var axis=spider?transform.forward:transform.right;legs[i].rotation=Quaternion.AngleAxis(Mathf.Sin(phase)*(spider?9:16)*Mathf.Clamp01(moveSpeed),axis)*legs[i].rotation;}
   float anticipation=attack?Mathf.Sin(Mathf.Clamp01(clock/poseDuration)*Mathf.PI*2)*9:hit?-8*Mathf.Exp(-clock*8):0;
   model.transform.localRotation=rotation*Quaternion.Euler(anticipation,0,moving?Mathf.Sin(gait)*1.4f:0);
   model.transform.localPosition=position+Vector3.up*(moving?Mathf.Abs(Mathf.Sin(gait))*.035f:attack?Mathf.Sin(Mathf.Clamp01(clock/poseDuration)*Mathf.PI)*.08f:0);
   if(death){model.transform.localRotation=rotation*Quaternion.Euler(0,0,Mathf.SmoothStep(0,80,clock/.65f));model.transform.localPosition=position-Vector3.up*Mathf.SmoothStep(0,.18f,clock);}
  }
  blend=Mathf.Min(1,blend+dt*7);float weight=1-Mathf.Exp(-dt*(blend<1?14:25));
  model.transform.localPosition=Vector3.Lerp(oldPosition,model.transform.localPosition,weight);model.transform.localRotation=Quaternion.Slerp(oldRotation,model.transform.localRotation,weight);
  for(int i=0;i<joints.Length;i++){joints[i].localPosition=Vector3.Lerp(previousPosition[i],joints[i].localPosition,weight);joints[i].localRotation=Quaternion.Slerp(previousRotation[i],joints[i].localRotation,weight);}
 }
}
}
