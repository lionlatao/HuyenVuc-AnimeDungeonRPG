using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEditor;
using UnityEditor.SceneManagement;
using Object=UnityEngine.Object;
namespace AnimeDungeon {
public static class CampaignBuilder {
 const string Root="Assets/AnimeDungeon/",Env=Root+"Environments/";
 static readonly Dictionary<string,Material> materials=new();
 static Transform environment;
 [MenuItem("Anime Dungeon/Build chapters 2 and 3")]
 public static void Build(){
  materials.Clear();
  var village=EditorSceneManager.OpenScene(CampaignProgress.Scenes[0]);var original=Object.FindFirstObjectByType<DungeonGame>();
  var dog=AssetDatabase.LoadAssetAtPath<GameObject>(Root+"Prefabs/Beast.prefab")??original.dog;
  var spider=AssetDatabase.LoadAssetAtPath<GameObject>(Root+"Prefabs/Ragno.prefab")??original.enemyTypes.First(p=>p.name.Contains("Ragno"));
  var zombie=AssetDatabase.LoadAssetAtPath<GameObject>(Root+"Prefabs/RiftSlasher.prefab")??dog;
  var tribal=AssetDatabase.LoadAssetAtPath<GameObject>(Root+"Prefabs/TribalGuard.prefab")??dog;
  var riftBoss=AssetDatabase.LoadAssetAtPath<GameObject>(Root+"Prefabs/RiftCerberus.prefab")??original.cerberus;
  if(!original.layout)original.layout=original.gameObject.AddComponent<StageLayout>();
  original.layout.chapter=0;original.layout.bossPrefab=original.cerberus;original.layout.mobs=new[]{dog};original.enemyTypes=original.layout.mobs;
  var villageSky=MaterialAsset("Sky_0","AnimeDungeon/AnimeSky");villageSky.shader=Shader.Find("AnimeDungeon/AnimeSky")??Shader.Find("Skybox/Procedural");AnimeSkySystem.ConfigureMaterial(villageSky,0);RenderSettings.skybox=villageSky;if(original.view)original.view.clearFlags=CameraClearFlags.Skybox;EditorUtility.SetDirty(villageSky);
  EnhanceVillage(original.layout);
  EditorUtility.SetDirty(original);EditorUtility.SetDirty(original.layout);EditorSceneManager.SaveScene(village);

  Directory.CreateDirectory(Env+"Materials");
  for(int index=1;index<=2;index++){
   var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Additive);SceneManager.SetActiveScene(scene);
   var camObject=Object.Instantiate(original.view.gameObject);SceneManager.MoveGameObjectToScene(camObject,scene);camObject.name="Main Camera";
   var camera=camObject.GetComponent<Camera>();camera.targetTexture=null;camera.transform.position=new Vector3(16,13,-8);camera.transform.LookAt(new Vector3(0,3,28));
   var game=new GameObject("Anime Dungeon RPG - Chapter "+(index+1)).AddComponent<DungeonGame>();EditorUtility.CopySerialized(original,game);game.view=camera;
   var layout=game.gameObject.AddComponent<StageLayout>();layout.chapter=index;layout.title=CampaignProgress.Titles[index];game.layout=layout;
   game.spawn=new GameObject("Chapter entrance").transform;game.spawn.position=new Vector3(0,.14f,0);game.spawn.SetParent(game.transform);
   layout.firstWave=new Vector3(0,.12f,18);layout.secondWave=new Vector3(0,.12f,index==1?43:40);layout.bossPosition=new Vector3(0,.12f,index==1?76:70);layout.bossGate=index==1?58:54;
   layout.limits=index==1?new Vector4(-9.8f,9.8f,-5,88):new Vector4(-11.1f,11.1f,-5,81);
   layout.spiderBoss=index==1;
   layout.bossPrefab=index==1?spider:riftBoss;
   layout.mobs=index==1?new[]{spider}:new[]{zombie,tribal};
   game.enemyTypes=layout.mobs;
   layout.bossName=index==1?"BROOD MATRIARCH":"CERBERUS / RIFTBOUND";
   layout.bossObjective=index==1?"Reach the rift plaza beyond the crossroads":"Reach the reactor chamber";
   layout.clearMessage=index==1?"The Matriarch has fallen. Enter the rift and shut down the astral reactor.":"The reactor is sealed. All three chapters are complete.";
   environment=new GameObject(index==1?"Downtown City environment":"Astral Station environment").transform;
   Atmosphere(index);if(index==1)City(layout);else Station(layout);
   EditorSceneManager.SaveScene(scene,CampaignProgress.Scenes[index]);EditorSceneManager.CloseScene(scene,true);SceneManager.SetActiveScene(village);
  }
  EditorBuildSettings.scenes=CampaignProgress.Scenes.Select(p=>new EditorBuildSettingsScene(p,true)).ToArray();AssetDatabase.SaveAssets();Debug.Log("CAMPAIGN_CHAPTERS_BUILT");
 }

 static void EnhanceVillage(StageLayout layout){
  var old=GameObject.Find("Village Campaign Accents");if(old)Object.DestroyImmediate(old);
  var root=new GameObject("Village Campaign Accents").transform;
  var wood=MaterialAsset("Village_LanternWood");wood.color=new Color(.24f,.17f,.12f);EditorUtility.SetDirty(wood);
  var warm=Glow("Village_LanternGlow",new Color(1f,.68f,.28f),2.6f);
  var rift=Glow("Village_GateEnergy",new Color(1f,.38f,.18f),2.0f);
  foreach(int side in new[]{-1,1})for(int z=4;z<=56;z+=13){
   var post=SolidTo(root,"Village lantern post",new Vector3(side*6.65f,1.45f,z),new Vector3(.18f,2.9f,.18f),wood);
   SolidTo(root,"Village lantern arm",new Vector3(side*6.35f,2.78f,z),new Vector3(.68f,.12f,.14f),wood);
   SolidTo(root,"Village lantern housing",new Vector3(side*6.12f,2.52f,z),new Vector3(.30f,.38f,.30f),warm);
   var l=new GameObject("Village warm light").AddComponent<Light>();l.transform.SetParent(root);l.transform.position=new Vector3(side*6.0f,2.45f,z);l.type=LightType.Point;l.color=new Color(1f,.70f,.34f);l.intensity=2.4f;l.range=9.5f;l.shadows=LightShadows.None;l.cullingMask=~(1<<8);
  }
  for(int i=-2;i<=2;i++)if(i!=0)SolidTo(root,"Arena rift rune pillar",new Vector3(i*2.2f,.15f,66.8f),new Vector3(.22f,.32f,.22f),rift);
  BuildSupplyChest(root,layout,new Vector3(-5.35f,.14f,24.5f),90f);
 }

 static GameObject SolidTo(Transform parent,string name,Vector3 pos,Vector3 size,Material mat){
  var go=GameObject.CreatePrimitive(PrimitiveType.Cube);go.name=name;go.transform.SetParent(parent);go.transform.position=pos;go.transform.localScale=size;go.GetComponent<Renderer>().sharedMaterial=mat;Object.DestroyImmediate(go.GetComponent<Collider>());return go;
 }

 static void BuildSupplyChest(Transform parent,StageLayout layout,Vector3 pos,float yaw){
  var holder=new GameObject("Chapter supply cache").transform;holder.SetParent(parent);holder.SetPositionAndRotation(pos,Quaternion.Euler(0,yaw,0));
  var chestPrefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/BrokenVector/LowPolyDungeon/Prefabs/Chest.prefab");
  if(chestPrefab){
   var model=Object.Instantiate(chestPrefab,holder);model.transform.localPosition=Vector3.zero;model.transform.localRotation=Quaternion.identity;model.transform.localScale=Vector3.one*1.15f;
   foreach(var c in model.GetComponentsInChildren<Collider>())Object.DestroyImmediate(c);
   var stone=MaterialAsset("Supply_ChestWood");stone.color=new Color(.36f,.24f,.15f);EditorUtility.SetDirty(stone);
   foreach(var r in model.GetComponentsInChildren<Renderer>())r.sharedMaterial=stone;
  }else{
   var baseWood=MaterialAsset("Supply_ChestWood");baseWood.color=new Color(.36f,.24f,.15f);EditorUtility.SetDirty(baseWood);
   SolidTo(holder,"Supply chest body",pos+Vector3.up*.42f,new Vector3(1.35f,.84f,.92f),baseWood);
  }
  var gold=Glow("Supply_ChestGold",new Color(.95f,.74f,.24f),1.8f);
  var lid=SolidTo(holder,"Supply chest lid",pos+Vector3.up*.96f,new Vector3(1.38f,.12f,.95f),gold);
  var light=new GameObject("Supply chest glow").AddComponent<Light>();light.transform.SetParent(holder);light.transform.position=pos+Vector3.up*1.75f;light.type=LightType.Point;light.color=new Color(1f,.78f,.28f);light.intensity=2.8f;light.range=7.5f;light.shadows=LightShadows.None;light.cullingMask=~(1<<8);
  layout.supplyChest=holder;layout.supplyChestLid=lid;
 }

 static void Atmosphere(int chapter){
  var sun=new GameObject("Chapter key light").AddComponent<Light>();sun.type=LightType.Directional;sun.cullingMask=~(1<<8);sun.transform.rotation=Quaternion.Euler(34,-30,0);sun.color=chapter==1?new Color(.78f,.85f,1):new Color(.46f,.66f,1);sun.intensity=chapter==1?1.15f:.72f;sun.shadows=LightShadows.Soft;RenderSettings.sun=sun;
  RenderSettings.ambientMode=AmbientMode.Trilight;
  RenderSettings.ambientSkyColor=chapter==1?new Color(.36f,.44f,.62f):new Color(.24f,.34f,.52f);
  RenderSettings.ambientEquatorColor=chapter==1?new Color(.28f,.33f,.46f):new Color(.16f,.24f,.38f);
  RenderSettings.ambientGroundColor=chapter==1?new Color(.12f,.14f,.20f):new Color(.09f,.13f,.22f);
  RenderSettings.fog=true;RenderSettings.fogMode=FogMode.ExponentialSquared;RenderSettings.fogColor=chapter==1?new Color(.18f,.24f,.38f):new Color(.045f,.085f,.16f);RenderSettings.fogDensity=chapter==1?.0075f:.0085f;
  var sky=MaterialAsset("Sky_"+chapter,"AnimeDungeon/AnimeSky");
  var animeSky=Shader.Find("AnimeDungeon/AnimeSky");
  if(animeSky){sky.shader=animeSky;AnimeSkySystem.ConfigureMaterial(sky,chapter);}
  else{sky.SetColor("_SkyTint",chapter==1?new Color(.28f,.34f,.54f):new Color(.08f,.13f,.26f));sky.SetColor("_GroundColor",chapter==1?new Color(.12f,.15f,.22f):new Color(.05f,.08f,.14f));sky.SetFloat("_Exposure",chapter==1?.92f:.55f);sky.SetFloat("_SunSize",.02f);}
  RenderSettings.skybox=sky;EditorUtility.SetDirty(sky);
  var path=Env+"Materials/Atmosphere_"+chapter+".asset";var profile=AssetDatabase.LoadAssetAtPath<VolumeProfile>(path);if(!profile){profile=ScriptableObject.CreateInstance<VolumeProfile>();AssetDatabase.CreateAsset(profile,path);var color=profile.Add<ColorAdjustments>(true);color.contrast.value=10;color.saturation.value=6;var bloom=profile.Add<Bloom>(true);bloom.intensity.value=chapter==1?.32f:.45f;bloom.threshold.value=1.1f;var tone=profile.Add<Tonemapping>(true);tone.mode.value=TonemappingMode.ACES;var vignette=profile.Add<Vignette>(true);vignette.intensity.value=.16f;foreach(var component in profile.components)AssetDatabase.AddObjectToAsset(component,profile);}
  var volume=new GameObject("Chapter atmosphere").AddComponent<Volume>();volume.isGlobal=true;volume.sharedProfile=profile;
 }

 static void City(StageLayout layout){
  Ground("City collision foundation",new Vector3(0,-.3f,45),new Vector3(80,.6f,140));
  var urbanApron=MaterialAsset("City_UrbanApron");urbanApron.mainTexture=AssetDatabase.LoadAssetAtPath<Texture2D>(Env+"City/Textures/T_Concrete_Asphalt_BaseColor.png");urbanApron.mainTextureScale=new Vector2(28,32);urbanApron.color=new Color(.42f,.45f,.52f);urbanApron.SetFloat("_Smoothness",.22f);EditorUtility.SetDirty(urbanApron);
  Solid("Urban district ground apron",new Vector3(0,-.08f,55),new Vector3(220,.12f,240),urbanApron);

  for(int z=-12;z<=60;z+=12){if(z==36||z==48)continue;var road=Part("City","Street_2Lane_noSidewalk",new Vector3(0,0,z));FitXZ(road,12,12);TopAt(road,0);}
  var junction=Part("City","Street_4WayIntersection",new Vector3(0,0,42));FitXZ(junction,24,24);TopAt(junction,.012f);
  var steelDark=MaterialAsset("City_LampSteel");steelDark.color=new Color(.16f,.19f,.25f);steelDark.SetFloat("_Smoothness",.55f);EditorUtility.SetDirty(steelDark);
  var lampGlow=Glow("City lamp",new Color(1,.72f,.32f),2.8f);

  for(int side=-1;side<=1;side+=2){
   for(int z=-6;z<96;z+=3){if(z>=30&&z<54)continue;var walk=Part("City","Sidewalk_Straight_3m",new Vector3(side*7.5f,0,z),side<0?180:0);TopAt(walk,.12f);BoxCollision(walk);}
   foreach(float cz in new[]{28.5f,55.5f}){var corner=Part("City","Sidewalk_Corner_Flat_3m",new Vector3(side*10.5f,0,cz),side<0?(cz<42?90:180):(cz<42?0:270));TopAt(corner,.12f);}
   int row=0;
   foreach(int z in new[]{-6,10,25,64,82}){
    string model=new[]{"Building_Small_1","Building_Large_2","Building_Small_1","Building_Medium_2_001","Building_Small_1"}[row];
    var building=Part("City",model,new Vector3(side*(z==82?19.5f:18),0,z),side<0?90:-90);
    building.transform.localScale*=row==1?.75f:row==3?.85f:.9f;BoxCollision(building);row++;
   }
   // Cross-street vista buildings to eliminate side horizon gaps
   foreach(int xOff in new[]{28,42}){
    var crossBldgA=Part("City","Building_Medium_2_001",new Vector3(side*xOff,0,26),0);crossBldgA.transform.localScale*=.85f;
    var crossBldgB=Part("City","Building_Large_2",new Vector3(side*xOff,0,58),180);crossBldgB.transform.localScale*=.8f;
   }
   var endBlocker=Part("City","Building_Large_2",new Vector3(side*54,0,42),side<0?90:-90);endBlocker.transform.localScale*=.95f;

   for(int z=6;z<=86;z+=16){
    Solid("Streetlamp pole",new Vector3(side*8.35f,2.1f,z),new Vector3(.18f,4.2f,.18f),steelDark);
    Solid("Streetlamp bracket",new Vector3(side*7.85f,4.12f,z),new Vector3(1.1f,.12f,.16f),steelDark);
    var cap=Solid("Amber street lamp",new Vector3(side*7.42f,3.95f,z),new Vector3(.38f,.16f,.52f),lampGlow);
    Point(cap.transform.position+Vector3.down*.2f,new Color(1,.72f,.36f),4.2f,13);
    if(Mathf.Abs(z-42)>12){var planter=Part("City","Prop_Planter_Single",new Vector3(side*8.0f,.12f,z+5));BoxCollision(planter);}
   }
   for(int x=16;x<=43;x+=9){var branch=Part("City","Street_Asphalt_9x9",new Vector3(side*x,0,42));FitXZ(branch,9,12);TopAt(branch,.002f);}
  }

  for(int z=66;z<=93;z+=9)foreach(float x in new[]{-4.5f,4.5f}){var plaza=Part("City","Street_Asphalt_9x9",new Vector3(x,0,z));TopAt(plaza,.005f);}
  foreach(int z in new[]{29,55}){var crossing=Part("City","Decal_Crosswalk",new Vector3(0,.028f,z));FitXZ(crossing,11.2f,3.2f);}
  for(int z=10;z<=80;z+=20)Part("City","Prop_ManholeCover",new Vector3(2,.03f,z));

  // Distant skyline wall closing the far z horizon behind the boss plaza
  foreach(float sx in new[]{-36f,-18f,0f,18f,36f}){
   string sModel=Mathf.Abs(sx)<5f?"Building_Large_2":Mathf.Abs(sx)<25f?"Building_Medium_2_001":"Building_Large_2";
   var skyBldg=Part("City",sModel,new Vector3(sx,0,sx==0?114:106),180);
   skyBldg.transform.localScale*=sx==0?1.35f:1.15f;BoxCollision(skyBldg);
  }

  // Sculpted Rift Monument Archway at the end of the Boss Plaza
  var gateStone=MaterialAsset("City_RiftStone");gateStone.color=new Color(.20f,.23f,.32f);EditorUtility.SetDirty(gateStone);
  var riftCyan=Glow("City_RiftEnergy",new Color(.24f,.68f,1f),2.8f);
  foreach(int side in new[]{-1,1}){
   Solid("Rift monument base",new Vector3(side*4.6f,.55f,92),new Vector3(1.9f,1.1f,1.9f),gateStone);
   Solid("Rift monument pillar",new Vector3(side*4.6f,3.8f,92),new Vector3(1.3f,6.4f,1.3f),gateStone);
   Solid("Rift monument rune strip",new Vector3(side*4.6f,3.8f,91.3f),new Vector3(.22f,5.6f,.12f),riftCyan);
  }
  Solid("Rift monument lintel",new Vector3(0,7.2f,92),new Vector3(11.4f,1.0f,1.6f),gateStone);
  for(float x=-3.2f;x<=3.2f;x+=1.6f)Solid("Rift veil bar",new Vector3(x,3.6f,92),new Vector3(.14f,6.2f,.14f),riftCyan);
  Point(new Vector3(0,3.5f,90),new Color(.28f,.62f,1f),10,16);

  BuildSupplyChest(environment,layout,new Vector3(8.2f,.14f,38.5f),-90f);
 }

 static void Station(StageLayout layout){
  Ground("Station collision foundation",new Vector3(0,-.3f,40),new Vector3(32,.6f,104));
  for(int z=-8;z<=88;z+=4){
   bool chamber=z>=56;
   float ceilHeight=chamber?9.2f:7f;
   for(int x=chamber?-10:-6;x<=(chamber?10:6);x+=4){
    var floor=Part("Station",(z/4)%3==0?"Platform_3Plates":"Platform_Metal2",new Vector3(x,0,z));TopAt(floor,.01f);
    var ceiling=Part("Station","Platform_Metal",new Vector3(x,ceilHeight,z));ceiling.transform.rotation=Quaternion.Euler(180,0,0);TopAt(ceiling,ceilHeight);
   }
   int storeys=chamber?3:2;
   foreach(int side in new[]{-1,1}){
    float wallX=side*(chamber?12.25f:8.25f);
    for(int storey=0;storey<storeys;storey++){
     string wallPiece=(storey==1&&z%12==0)?"WallAstra_Straight_Window":"WallAstra_Straight";
     var wall=Part("Station",wallPiece,new Vector3(wallX,storey*3,z),side<0?180:0);BoxCollision(wall);
    }
    Part("Station","TopAstra_Straight",new Vector3(wallX,storeys*3,z),side<0?180:0);
    if(z%8==0){
     Part("Station","Prop_Light_Wide",new Vector3(side*(chamber?10.4f:6.6f),.04f,z));
     if(z%16==0)Point(new Vector3(side*(chamber?8.2f:5f),chamber?5.2f:3.6f,z),side<0?new Color(.14f,.70f,1):new Color(.62f,.32f,1),8.5f,15);
    }
   }
  }
  // Entrance & rear bulkhead enclosure walls (zero skybox leak)
  var hullDark=MaterialAsset("Station_BulkheadHull");hullDark.color=new Color(.08f,.11f,.18f);hullDark.SetFloat("_Metallic",.6f);hullDark.SetFloat("_Smoothness",.35f);EditorUtility.SetDirty(hullDark);
  for(int x=-6;x<=6;x+=4)for(int sy=0;sy<2;sy++){var bw=Part("Station","WallAstra_Straight",new Vector3(x,sy*3,-10),90);BoxCollision(bw);}
  Solid("Entrance bulkhead seal",new Vector3(0,3.6f,-10.6f),new Vector3(18f,7.6f,.5f),hullDark);
  for(int x=-12;x<=12;x+=4){
   for(int sy=0;sy<3;sy++){
    string piece=(sy==1&&Mathf.Abs(x)==4)?"WallAstra_Straight_Window":"WallAstra_Straight";
    var end=Part("Station",piece,new Vector3(x,sy*3,89),-90);BoxCollision(end);
   }
   Part("Station","TopAstra_Straight",new Vector3(x,9,89),-90);
  }
  Solid("Rear reactor bulkhead seal",new Vector3(0,4.7f,89.7f),new Vector3(28f,9.8f,.6f),hullDark);
  foreach(int side in new[]{-1,1})Part("Station","Prop_Vent_Big",new Vector3(side*7.5f,4.5f,88.2f),180);

  foreach(int z in new[]{8,28,48}){var frame=Part("Station","Door_Frame_SquareTall",new Vector3(0,0,z));FitXZ(frame,14,.65f);frame.transform.localScale=new Vector3(frame.transform.localScale.x,1.35f,frame.transform.localScale.z);}
  foreach(int side in new[]{-1,1})foreach(int z in new[]{14,34,50}){var crate=Part("Station","Prop_Crate3",new Vector3(side*6.7f,0,z));BoxCollision(crate);var barrel=Part("Station","Prop_Barrel_Large",new Vector3(side*6.2f,0,z+1.8f));BoxCollision(barrel);Part("Station","Prop_Computer",new Vector3(side*7.2f,0,z+4),side<0?90:-90);}
  foreach(int side in new[]{-1,1})for(int z=58;z<=82;z+=8){var column=Part("Station","Column_Round",new Vector3(side*10.7f,0,z));column.transform.localScale=new Vector3(1,1.65f,1);BoxCollision(column);Part("Station","Prop_Computer",new Vector3(side*9.5f,0,z+2),side<0?90:-90);}
  var deck=Part("Station","Platform_Round1",new Vector3(0,0,72));FitXZ(deck,10,10);TopAt(deck,.06f);BoxCollision(deck);

  // Sculpted Multi-Ring Astral Reactor Core (replaces raw primitive cylinder)
  var cyanCore=Glow("Reactor cyan",new Color(.10f,.72f,1f),4.2f);
  var violetCore=Glow("Reactor violet",new Color(.52f,.28f,1f),3.2f);
  Solid("Reactor central prism",new Vector3(0,4.5f,85.5f),new Vector3(.95f,8.8f,.95f),cyanCore).transform.rotation=Quaternion.Euler(0,45,0);
  for(int k=0;k<4;k++){
   float ang=k*90f*Mathf.Deg2Rad;
   Solid("Reactor conduit fin "+k,new Vector3(Mathf.Cos(ang)*.85f,4.5f,85.5f+Mathf.Sin(ang)*.85f),new Vector3(.18f,8.4f,.18f),violetCore);
  }
  for(int i=0;i<4;i++){var ring=Part("Station","Platform_Round1",new Vector3(0,1.2f+i*2.2f,85.5f));FitXZ(ring,4.8f-i*.35f,4.8f-i*.35f);}
  foreach(int side in new[]{-1,1}){
   var col=Part("Station","Column_Astra",new Vector3(side*3.4f,0,84.5f),side<0?0:180);col.transform.localScale=new Vector3(1.1f,1.45f,1.1f);
   Part("Station","Prop_AccessPoint",new Vector3(side*4.8f,0,82.5f),180);
   Point(new Vector3(side*3f,3.6f,83.5f),new Color(.14f,.72f,1),13,17);
  }

  BuildSupplyChest(environment,layout,new Vector3(-8.8f,.05f,62f),90f);
 }

 static Material MaterialAsset(string name,string shader="Universal Render Pipeline/Lit"){var path=Env+"Materials/"+name+".mat";var mat=AssetDatabase.LoadAssetAtPath<Material>(path);if(!mat){mat=new Material(Shader.Find(shader));mat.name=name;AssetDatabase.CreateAsset(mat,path);}return mat;}
 static Material Glow(string name,Color color,float strength){var m=MaterialAsset(name.Replace(" ","_"));m.color=color;m.SetColor("_EmissionColor",color*strength);m.EnableKeyword("_EMISSION");EditorUtility.SetDirty(m);return m;}
 static Material Surface(string pack,string name){string id=pack+"_"+name;if(materials.TryGetValue(id,out var cached))return cached;var m=MaterialAsset("Surface_"+id);Color tint=Color.white;string texture=null,normal=null,emission=null;bool glass=name.Contains("Glass"),decal=false;
  if(pack=="City"){
   if(name.Contains("FakeInterior")){texture=name.EndsWith("3")||name.EndsWith("4")?"T_dark_interior":"T_lit_interior_"+(name.EndsWith("2")?"2":"1");emission=texture;}
   else if(name.Contains("StreetDecal")){texture="T_Street_Decals";decal=true;}
   else if(name.Contains("Asphalt"))texture="T_Concrete_Asphalt_BaseColor";
   else if(name.Contains("RedBrick")){texture="T_RedBrick_BaseColor";normal="T_RedBrick_Normal";if(name.Contains("Pale"))tint=new Color(1,.82f,.7f);}
   else if(name.Contains("MetalConcrete"))texture="T_MetalConcrete_BaseColor";
   else if(name.Contains("InteriorFloor"))texture="T_MarbleFloor_BaseColor";
   else if(name.Contains("InteriorWall")||name.Contains("Concrete"))texture="T_Concrete_BaseColor";
   else if(name.Contains("Ornaments"))texture="T_Ornaments_BaseColor";
   else if(name.Contains("Dirt"))texture="T_Dirt_BaseColor";
   else{texture="T_Trim_BaseColor";if(name.Contains("Dark"))tint=new Color(.35f,.4f,.48f);if(name.Contains("Green"))tint=new Color(.48f,.65f,.54f);}
  }else{
   if(name.Contains("Trim_03_Cables"))texture="T_Trim_03_Cables";
   else if(name.Contains("Trim_03")){texture="T_Trim_03_BaseColor";normal="T_Trim_03_Normal";if(name.Contains("Dark"))tint=new Color(.4f,.48f,.58f);}
   else if(name.Contains("Trim_02")){texture="T_Trim_02_BaseColor_Blue";normal="T_Trim_02_Normal";}
   else if(name.Contains("Padded")){texture="T_PaddedWall_BaseColor";normal="T_PaddedWall_Normal";emission="T_PaddingWall_Emissive";}
   else if(name.Contains("Trim_01")){texture="T_Trim_01_BaseColor";normal="T_Trim_01_Normal";emission="T_Trim_01_Emissive";}
   else if(name.Contains("Black"))tint=new Color(.015f,.025f,.04f);
   else if(name.Contains("Screen")){tint=new Color(.02f,.14f,.22f);m.SetColor("_EmissionColor",new Color(.02f,.45f,.8f)*2);m.EnableKeyword("_EMISSION");}
   else if(name.Contains("Light")||name.Contains("Decal")){tint=name.Contains("Red")?new Color(1,.12f,.06f):new Color(.38f,.8f,1);m.SetColor("_EmissionColor",tint*(name.Contains("Light")?3:.45f));m.EnableKeyword("_EMISSION");}
  }
  if(texture!=null){m.mainTexture=AssetDatabase.LoadAssetAtPath<Texture2D>(Env+pack+"/Textures/"+texture+".png");if(!m.mainTexture)throw new Exception("Missing texture "+texture);}
  if(normal!=null){m.SetTexture("_BumpMap",AssetDatabase.LoadAssetAtPath<Texture2D>(Env+pack+"/Textures/"+normal+".png"));m.EnableKeyword("_NORMALMAP");m.SetFloat("_BumpScale",.5f);}
  if(emission!=null){m.SetTexture("_EmissionMap",AssetDatabase.LoadAssetAtPath<Texture2D>(Env+pack+"/Textures/"+emission+".png"));m.SetColor("_EmissionColor",pack=="City"?new Color(.65f,.76f,1)*.35f:new Color(.08f,.65f,1)*2);m.EnableKeyword("_EMISSION");}
  m.color=tint;m.SetFloat("_Smoothness",pack=="City"?.28f:.48f);if(pack=="Station")m.SetFloat("_Metallic",.5f);
  if(glass){m.mainTexture=null;m.color=new Color(.18f,.34f,.5f,.22f);m.SetFloat("_Surface",1);m.SetFloat("_SrcBlend",5);m.SetFloat("_DstBlend",10);m.SetFloat("_ZWrite",0);m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");m.SetOverrideTag("RenderType","Transparent");m.renderQueue=3000;}
  if(decal){m.SetFloat("_AlphaClip",1);m.SetFloat("_Cutoff",.35f);m.EnableKeyword("_ALPHATEST_ON");m.SetInt("_Cull",0);}
  materials[id]=m;EditorUtility.SetDirty(m);return m;
 }
 static GameObject Part(string pack,string name,Vector3 pos,float yaw=0){var source=AssetDatabase.LoadAssetAtPath<GameObject>(Env+pack+"/FBX/"+name+".fbx");if(!source)throw new Exception("Missing map piece "+name);var wrapper=new GameObject(name);wrapper.transform.SetParent(environment);var model=Object.Instantiate(source,wrapper.transform);foreach(var r in model.GetComponentsInChildren<Renderer>()){r.sharedMaterials=r.sharedMaterials.Select(m=>Surface(pack,m?m.name:"Default")).ToArray();}var bounds=BoundsOf(wrapper);model.transform.position-=new Vector3(bounds.center.x,bounds.min.y,bounds.center.z);wrapper.transform.SetPositionAndRotation(pos,Quaternion.Euler(0,yaw,0));return wrapper;}
 static Bounds BoundsOf(GameObject go){var rr=go.GetComponentsInChildren<Renderer>();var b=rr[0].bounds;foreach(var r in rr)b.Encapsulate(r.bounds);return b;}
 static void FitXZ(GameObject go,float width,float depth){var b=BoundsOf(go);var s=go.transform.localScale;s.x*=width/Mathf.Max(.01f,b.size.x);s.z*=depth/Mathf.Max(.01f,b.size.z);go.transform.localScale=s;}
 static void TopAt(GameObject go,float y){var b=BoundsOf(go);go.transform.position+=Vector3.up*(y-b.max.y);}
 static void BoxCollision(GameObject go){var b=BoundsOf(go);var box=go.AddComponent<BoxCollider>();var local=new Bounds(go.transform.InverseTransformPoint(b.center),Vector3.zero);for(int i=0;i<8;i++)local.Encapsulate(go.transform.InverseTransformPoint(new Vector3((i&1)==0?b.min.x:b.max.x,(i&2)==0?b.min.y:b.max.y,(i&4)==0?b.min.z:b.max.z)));box.center=local.center;box.size=new Vector3(Mathf.Max(.08f,local.size.x),Mathf.Max(.08f,local.size.y),Mathf.Max(.08f,local.size.z));}
 static void Ground(string name,Vector3 pos,Vector3 size){var go=new GameObject(name);go.transform.SetParent(environment);go.transform.position=pos;go.AddComponent<BoxCollider>().size=size;}
 static GameObject Solid(string name,Vector3 pos,Vector3 size,Material material,PrimitiveType type=PrimitiveType.Cube){var go=GameObject.CreatePrimitive(type);go.name=name;go.transform.SetParent(environment);go.transform.position=pos;go.transform.localScale=size;go.GetComponent<Renderer>().sharedMaterial=material;Object.DestroyImmediate(go.GetComponent<Collider>());return go;}
 static void Point(Vector3 pos,Color color,float intensity,float range){var light=new GameObject("Environment accent light").AddComponent<Light>();light.transform.SetParent(environment);light.transform.position=pos;light.type=LightType.Point;light.color=color;light.intensity=intensity;light.range=range;light.shadows=LightShadows.None;light.cullingMask=~(1<<8);}
}
}
