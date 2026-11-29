using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace AnimeDungeon {
// Model-agnostic extension point. Gear Fourth/Fifth forms require explicitly supplied meshes/clips.
public class ElasticFighterModule:MonoBehaviour {
 public DungeonGame game;public GameObject baseModel;public ElasticLimb left,right;public GameObject gearFourthModel,gearFifthModel;public AnimationClip gearFourthClip,gearFifthClip;
 public float SecondSpeed{get;private set;}=1;public float Power{get;private set;}=1;float secondUntil,formUntil;GameObject activeForm;AnimationClip activeClip;float formStart;readonly HashSet<DungeonGame.Foe> hit=new();
 public bool Pistol(Vector3 target){if(!right||!game)return false;hit.Clear();game.CombatSound("RubberStretch",.5f);right.activeSweep=(a,b)=>CombatHit.Sweep(game,a,b,.45f,35*Power,4,.25f,hit);return right.Punch(target,.55f/SecondSpeed);}
 public void Gatling(Vector3 target){if(game&&left&&right)StartCoroutine(Punches(target));}
 IEnumerator Punches(Vector3 target){for(int i=0;i<8;i++){if(!game.IsPlaying)yield break;var limb=i%2==0?left:right;var strikes=new HashSet<DungeonGame.Foe>();limb.activeSweep=(a,b)=>CombatHit.Sweep(game,a,b,.4f,12*Power,1,.1f,strikes);limb.Punch(target,.32f);yield return new WaitForSeconds(.16f/SecondSpeed);}}
 public bool Bazooka(Vector3 target){if(!left||!right||!game)return false;var hits=new HashSet<DungeonGame.Foe>();left.activeSweep=(a,b)=>CombatHit.Sweep(game,a,b,.8f,90*Power,8,.5f,hits);right.activeSweep=left.activeSweep;bool cast=left.Punch(target,.7f);right.Punch(target,.7f);if(cast)game.CombatShake(.2f);return cast;}
 public void GearSecond(float duration=10){SecondSpeed=1.4f;secondUntil=Time.time+duration;if(game)SkillVFX.Smoke(transform.position+Vector3.up,Color.white);}
 public bool TransformGear(bool fifth,float duration=12){var prefab=fifth?gearFifthModel:gearFourthModel;var clip=fifth?gearFifthClip:gearFourthClip;if(!prefab||!clip)return false;if(activeForm)Destroy(activeForm);activeForm=Instantiate(prefab,transform);activeClip=clip;formStart=Time.time;if(baseModel)baseModel.SetActive(false);formUntil=Time.time+duration;Power=fifth?2:1.6f;var animator=activeForm.GetComponent<Animator>();if(!animator)animator=activeForm.AddComponent<Animator>();clip.SampleAnimation(activeForm,0);return true;}
 void Update(){if(activeForm&&activeClip)activeClip.SampleAnimation(activeForm,Mathf.Repeat(Time.time-formStart,Mathf.Max(.01f,activeClip.length)));if(Time.time>secondUntil)SecondSpeed=1;if(activeForm&&Time.time>formUntil){Destroy(activeForm);if(baseModel)baseModel.SetActive(true);Power=1;}}
 void OnDisable(){StopAllCoroutines();if(activeForm)Destroy(activeForm);if(baseModel)baseModel.SetActive(true);SecondSpeed=Power=1;}
}
}
