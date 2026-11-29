using System.Collections.Generic;
using UnityEngine;

namespace AnimeDungeon {
// Tactical destructible elemental crystal placed in combat arenas.
// Striking it triggers a chain-lightning / crimson shockwave that damages and staggers nearby foes.
public class RiftCrystal:MonoBehaviour {
 public static readonly List<RiftCrystal> All=new();
 public DungeonGame game;
 public bool volatileCrimson;
 float hp=32f,age,flashUntil;
 Renderer crystalRenderer;
 Light pointLight;
 Material matInstance;
 Color baseColor;

 public static void SpawnArenaSet(DungeonGame owner){
  ClearAll();
  if(!owner||(CampaignProgress.TestMode&&!StandaloneSmoke.Active)||(owner.testing&&!StandaloneSmoke.Active))return;
  if(owner.Expansion){
   var exp=owner.Expansion;
   for(int i=0;i<exp.objectives.Length;i++){
    if(exp.objectives[i].marker)Create(owner,exp.objectives[i].marker.position+new Vector3(i%2==0?3.4f:-3.4f,0,-2.6f),i%2==1);
   }
   Create(owner,owner.layout.bossPosition+new Vector3(-4.2f,0,-5.5f),false);
   Create(owner,owner.layout.bossPosition+new Vector3(4.2f,0,-5.5f),true);
  }else{
   Vector3 w1=owner.layout?owner.layout.firstWave:new Vector3(0,.12f,18);
   Vector3 w2=owner.layout?owner.layout.secondWave:new Vector3(0,.12f,33);
   Vector3 bp=owner.layout?owner.layout.bossPosition:new Vector3(0,.12f,53);
   Create(owner,w1+new Vector3(3.6f,0,-2.2f),false);
   Create(owner,w2+new Vector3(-3.8f,0,-2.0f),true);
   Create(owner,bp+new Vector3(4.0f,0,-5.0f),true);
  }
 }

 public static void ClearAll(){
  for(int i=All.Count-1;i>=0;i--)if(All[i])Destroy(All[i].gameObject);
  All.Clear();
 }

 static void Create(DungeonGame owner,Vector3 groundPos,bool crimson){
  if(Physics.Raycast(groundPos+Vector3.up*3f,Vector3.down,out var hit,8f,1<<0,QueryTriggerInteraction.Ignore))groundPos.y=hit.point.y;
  var go=new GameObject(crimson?"Tinh Thể Hỏa Bộc":"Tinh Thể Lôi Chấn");
  go.transform.position=groundPos;
  var rc=go.AddComponent<RiftCrystal>();
  rc.game=owner;rc.volatileCrimson=crimson;rc.BuildVisual();
 }

 static Material sharedPlinthMat;
 static Mesh sharedOctahedronMesh;
 void BuildVisual(){
  baseColor=volatileCrimson?new Color(1f,.28f,.42f):new Color(.22f,.84f,1f);
  var plinth=GameObject.CreatePrimitive(PrimitiveType.Cylinder);
  plinth.name="Crystal plinth";plinth.transform.SetParent(transform,false);
  plinth.transform.localPosition=new Vector3(0,.10f,0);plinth.transform.localScale=new Vector3(.78f,.10f,.78f);
  Destroy(plinth.GetComponent<Collider>());
  if(!sharedPlinthMat){
   var lit=Shader.Find("Universal Render Pipeline/Lit");
   sharedPlinthMat=lit?new Material(lit){color=new Color(.16f,.18f,.26f),hideFlags=HideFlags.HideAndDontSave}:new Material(SkillVFX.Energy){color=new Color(.16f,.18f,.26f),hideFlags=HideFlags.HideAndDontSave};
  }
  plinth.GetComponent<Renderer>().sharedMaterial=sharedPlinthMat;

  var shard=new GameObject("Crystal prism",typeof(MeshFilter),typeof(MeshRenderer));
  shard.transform.SetParent(transform,false);shard.transform.localPosition=new Vector3(0,.92f,0);
  if(!sharedOctahedronMesh){
   sharedOctahedronMesh=new Mesh{name="Rift octahedron",hideFlags=HideFlags.HideAndDontSave};
   sharedOctahedronMesh.vertices=new[]{Vector3.up*.78f,Vector3.down*.58f,Vector3.left*.34f,Vector3.right*.34f,Vector3.forward*.34f,Vector3.back*.34f};
   sharedOctahedronMesh.triangles=new[]{0,2,4,0,4,3,0,3,5,0,5,2,1,4,2,1,3,4,1,5,3,1,2,5};
   sharedOctahedronMesh.RecalculateNormals();
  }
  shard.GetComponent<MeshFilter>().sharedMesh=sharedOctahedronMesh;
  matInstance=new Material(SkillVFX.Energy){color=baseColor};
  if(matInstance.HasProperty("_BaseColor"))matInstance.SetColor("_BaseColor",baseColor);
  crystalRenderer=shard.GetComponent<Renderer>();crystalRenderer.sharedMaterial=matInstance;

  pointLight=new GameObject("Crystal glow").AddComponent<Light>();
  pointLight.transform.SetParent(transform,false);pointLight.transform.localPosition=new Vector3(0,1.05f,0);
  pointLight.type=LightType.Point;pointLight.color=baseColor;pointLight.intensity=2.4f;pointLight.range=5.2f;pointLight.shadows=LightShadows.None;
 }

 void OnEnable(){All.Add(this);}
 void OnDisable(){All.Remove(this);}
 void OnDestroy(){if(matInstance)Destroy(matInstance);}

 void Update(){
  if(!game||!game.CombatSession){Destroy(gameObject);return;}
  if(!game.IsPlaying)return;
  age+=Time.deltaTime;
  if(crystalRenderer){
   var t=crystalRenderer.transform;
   t.localPosition=new Vector3(0,.92f+Mathf.Sin(age*2.8f)*.09f,0);
   t.localRotation=Quaternion.Euler(8f*Mathf.Sin(age*1.9f),age*68f,6f);
   Color c=Time.time<flashUntil?Color.white:Color.Lerp(baseColor,Color.white,.2f+.15f*Mathf.Sin(age*5f));
   if(matInstance.HasProperty("_BaseColor"))matInstance.SetColor("_BaseColor",c);
   matInstance.color=c;
  }
 }

 public static void CheckSweep(DungeonGame game,Vector3 a,Vector3 b,float radius,float damage){
  if(!game||All.Count==0)return;
  for(int i=All.Count-1;i>=0;i--){
   var c=All[i];if(!c)continue;
   Vector3 center=c.transform.position+Vector3.up*.9f;
   if(CombatHit.SegmentDistance(center,a,b)<=radius+.48f)c.TakeHit(Mathf.Max(18f,damage));
  }
 }

 void TakeHit(float amount){
  hp-=amount;flashUntil=Time.time+.12f;
  SkillVFX.Sparks(transform.position+Vector3.up*.9f,baseColor,10,4);
  if(hp<=0f)Detonate();
 }

 void Detonate(){
  Vector3 pos=transform.position+Vector3.up*.75f;
  PixelFX.SpawnFlipbook(volatileCrimson?"big-explosion":"thunderclap",pos,baseColor,2.8f,.65f);
  PixelFX.SpawnFlipbook("fire-ring",transform.position+Vector3.up*.1f,baseColor,3.2f,.65f,ground:true);
  CombatFX.Ring(transform.position,4.6f,baseColor,.45f);
  game.CombatSound(volatileCrimson?"Crimson_Burst":"Lightning_Burst",.7f);
  game.CombatShake(.20f);
  int hitCount=0;
  foreach(var f in game.foes.ToArray()){
   if(!f.go||f.dead)continue;
   if(Vector3.Distance(f.go.transform.position,transform.position)<=4.8f){
    if(f.boss&&Time.time>=f.brokenUntil)f.staggerMeter=Mathf.Min(f.staggerMax,f.staggerMeter+34f);
    game.ApplyCombatHit(f,85f+game.LevelIndex*12f,5.5f,.45f);
    hitCount++;
   }
  }
  if(hitCount>0)game.Notify((volatileCrimson?"💥 TINH THỂ HỎA BỘC":"⚡ TINH THỂ LÔI CHẤN")+" PHÁT NỔ · Sát thương lan "+hitCount+" mục tiêu!");
  Destroy(gameObject);
 }
}
}
