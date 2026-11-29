using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using Object=UnityEngine.Object;

namespace AnimeDungeon {
public static class ExpansionBuilder {
 const string Output="Assets/AnimeDungeon/Environments/Expansion";
 static Transform environment;static int chapter;
 static readonly Dictionary<string,Material> materials=new();
 static readonly Dictionary<string,string> prefabs=new();
 static readonly List<string> notes=new();
 [MenuItem("Anime Dungeon/Expansion/Build four maps")]
 public static void Run(){
  Directory.CreateDirectory(Output);AssetDatabase.Refresh();
  var setup=EditorSceneManager.GetSceneManagerSetup();
  try{
   var sourceScene=EditorSceneManager.OpenScene(CampaignProgress.Scenes[0]);
   var source=Object.FindFirstObjectByType<DungeonGame>();if(!source)throw new Exception("MainMenu missing DungeonGame");
   foreach(int index in new[]{6,3,4,5}){
    chapter=index;var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Additive);SceneManager.SetActiveScene(scene);
    var camera=Object.Instantiate(source.view.gameObject).GetComponent<Camera>();camera.name="Main Camera";camera.targetTexture=null;camera.allowHDR=true;camera.clearFlags=index==6?CameraClearFlags.SolidColor:CameraClearFlags.Skybox;camera.backgroundColor=new Color(.035f,.045f,.065f);
    var camData=camera.GetUniversalAdditionalCameraData();if(camData)camData.renderPostProcessing=true;
    var game=new GameObject("Campaign / "+CampaignProgress.Titles[index]).AddComponent<DungeonGame>();EditorUtility.CopySerialized(source,game);game.view=camera;game.screen=DungeonGame.Screen.Menu;
    game.layout=game.gameObject.AddComponent<StageLayout>();var layout=game.layout;layout.chapter=index;layout.title=CampaignProgress.Titles[index];
    var dog=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/AnimeDungeon/Prefabs/Beast.prefab")??source.dog;
    var spider=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/AnimeDungeon/Prefabs/Ragno.prefab")??dog;
    var slasher=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/AnimeDungeon/Prefabs/RiftSlasher.prefab")??dog;
    var tribal=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/AnimeDungeon/Prefabs/TribalGuard.prefab")??dog;
    var riftBoss=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/AnimeDungeon/Prefabs/RiftCerberus.prefab")??source.cerberus;
    layout.bossPrefab=index==4?spider:(index>=5?riftBoss:source.cerberus);layout.spiderBoss=index==4;
    layout.mobs=index==3?new[]{dog,tribal}:index==4?new[]{spider,slasher}:index==5?new[]{dog,slasher}:new[]{tribal,slasher};
    game.enemyTypes=layout.mobs;
    layout.expansion=game.gameObject.AddComponent<ExpansionStage>();var stage=layout.expansion;stage.mobHealth=new[]{140f,150,150,165}[index-3];stage.bossHealth=new[]{1050f,1150,850,1350}[index-3];stage.bossDamage=index==5?25:28+(index-3)*2;
    environment=new GameObject("Environment / "+CampaignProgress.Locations[index]).transform;Atmosphere();
    if(index==6)Dungeon();else if(index==3)Mountain();else if(index==4)Citadel();else Winter();
    game.spawn=Point("Entrance checkpoint",new Vector3(0,Height(0)+.08f,0));layout.limits=index==6?new Vector4(-32,32,-8,108):new Vector4(-27,27,-8,112);
    layout.bossPosition=new Vector3(0,Height(94)+.08f,94);layout.bossGate=78;
    stage.bossCheckpoint=Point("Boss checkpoint",new Vector3(0,Height(73)+.08f,73));stage.bossTrigger=Point("Boss encounter trigger",new Vector3(0,Height(87),87));
    stage.missionLabel=index==3?"Phá phong ấn":index==4?"Thu ấn lệnh":index==5?"Thắp đèn phong ấn":"Thu mảnh ấn";
    Vector3[] goals=index==6?new[]{new Vector3(-18,0,27),new Vector3(18,0,51)}:index==5?new[]{new Vector3(-12,0,23),new Vector3(12,0,42),new Vector3(-10,0,61)}:new[]{new Vector3(-12,0,29),new Vector3(12,0,57)};
    stage.objectives=goals.Select((pos,i)=>Objective(pos,i,index==5)).ToArray();Gate(stage,index==6?18:56);Chest(stage,index==6?new Vector3(-18,0,69):new Vector3(12,0,46));
    layout.firstWave=stage.objectives[0].marker.position;layout.secondWave=stage.objectives[1].marker.position;
    camera.transform.SetPositionAndRotation(new Vector3(22,18,-8),Quaternion.Euler(23,-25,0));
    EditorSceneManager.SaveScene(scene,CampaignProgress.Scenes[index]);notes.Add(CampaignProgress.Scenes[index]+" objectives="+goals.Length);EditorSceneManager.CloseScene(scene,true);SceneManager.SetActiveScene(sourceScene);
   }
   EditorBuildSettings.scenes=CampaignProgress.Scenes.Select(path=>new EditorBuildSettingsScene(path,true)).ToArray();AssetDatabase.SaveAssets();
   File.WriteAllText("Documentation/ExpansionBuildReport.txt","Generated="+DateTime.UtcNow.ToString("O")+"\n"+string.Join("\n",notes));Debug.Log("EXPANSION_MAPS_BUILT");
  }finally{if(setup.Any(s=>s.isLoaded&&s.isActive&&!string.IsNullOrEmpty(s.path)))EditorSceneManager.RestoreSceneManagerSetup(setup);else EditorSceneManager.OpenScene(CampaignProgress.Scenes[0]);}
 }
 static float Height(float z)=>chapter==3?Mathf.Clamp(z,0,100)*.045f:0;
 static Transform Point(string name,Vector3 pos){var t=new GameObject(name).transform;t.SetParent(environment);t.position=pos;return t;}
 static Material Surface(string name,Color color){var path=Output+"/"+name+".mat";var material=AssetDatabase.LoadAssetAtPath<Material>(path);if(!material){material=new Material(Shader.Find("Universal Render Pipeline/Lit"));AssetDatabase.CreateAsset(material,path);}material.color=color;material.SetFloat("_Smoothness",.12f);return material;}
 static Material Convert(Material source){
  if(!source)return Surface("Fallback",new Color(.46f,.46f,.43f));
  string key=AssetDatabase.GetAssetPath(source);if(materials.TryGetValue(key,out var cached))return cached;
  var saved=new SerializedObject(source);var colors=saved.FindProperty("m_SavedProperties.m_Colors");
  Color ReadColor(string property,Color fallback){for(int i=0;i<colors.arraySize;i++){var pair=colors.GetArrayElementAtIndex(i);if(pair.FindPropertyRelative("first").stringValue==property)return pair.FindPropertyRelative("second").colorValue;}return fallback;}
  var color=ReadColor("_BaseColor",ReadColor("_Color",Color.white));if(source.name.StartsWith("Leaf")||source.name.StartsWith("Bush"))color=ReadColor("_Primary_Color",color);
  var mat=Surface("Imported_"+AssetDatabase.AssetPathToGUID(key),color);mat.shader=Shader.Find("Universal Render Pipeline/Lit");mat.shaderKeywords=Array.Empty<string>();mat.SetFloat("_AlphaClip",0);mat.SetFloat("_Surface",0);mat.SetFloat("_ZWrite",1);mat.SetFloat("_Cull",0);mat.renderQueue=-1;mat.SetOverrideTag("RenderType","Opaque");mat.SetTexture("_BaseMap",null);
  var textures=saved.FindProperty("m_SavedProperties.m_TexEnvs");
  foreach(string property in new[]{"_BaseMap","_MainTex","_Albedo"}){Texture texture=null;for(int i=0;i<textures.arraySize;i++){var pair=textures.GetArrayElementAtIndex(i);if(pair.FindPropertyRelative("first").stringValue==property)texture=pair.FindPropertyRelative("second.m_Texture").objectReferenceValue as Texture;}if(texture){mat.SetTexture("_BaseMap",texture);break;}}
  if(source.name.StartsWith("Leaf")||source.name.StartsWith("Grass")||source.name.StartsWith("Bush")){mat.SetFloat("_AlphaClip",1);mat.SetFloat("_Cutoff",.4f);mat.EnableKeyword("_ALPHATEST_ON");}
  materials[key]=mat;EditorUtility.SetDirty(mat);return mat;
 }
 static GameObject Part(string folder,string name,Vector3 pos,Vector3 size,float yaw=0,bool collider=true){
  string key=folder+"/"+name;if(!prefabs.TryGetValue(key,out var path)){path=AssetDatabase.FindAssets(name+" t:Prefab",new[]{folder}).Select(AssetDatabase.GUIDToAssetPath).FirstOrDefault(p=>Path.GetFileNameWithoutExtension(p)==name);if(path==null)throw new Exception("Missing prefab: "+key);prefabs[key]=path;}
  var wrapper=new GameObject(name);wrapper.transform.SetParent(environment);var go=Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(path),wrapper.transform);
  foreach(var c in go.GetComponentsInChildren<Collider>())Object.DestroyImmediate(c);foreach(var script in go.GetComponentsInChildren<MonoBehaviour>())if(script)Object.DestroyImmediate(script);
  foreach(var renderer in go.GetComponentsInChildren<Renderer>())renderer.sharedMaterials=renderer.sharedMaterials.Select(Convert).ToArray();
  Bounds b=Bounds(go);go.transform.position-=new Vector3(b.center.x,b.min.y,b.center.z);b=Bounds(go);
  wrapper.transform.localScale=new Vector3(size.x/Mathf.Max(.01f,b.size.x),size.y/Mathf.Max(.01f,b.size.y),size.z/Mathf.Max(.01f,b.size.z));wrapper.transform.SetPositionAndRotation(pos,Quaternion.Euler(0,yaw,0));
  if(collider){var box=wrapper.AddComponent<BoxCollider>();box.center=new Vector3(0,b.size.y*.5f,0);box.size=b.size;}return wrapper;
 }
 static Bounds Bounds(GameObject go){var rr=go.GetComponentsInChildren<Renderer>();if(rr.Length==0)throw new Exception("No mesh: "+go.name);var b=rr[0].bounds;foreach(var r in rr)b.Encapsulate(r.bounds);return b;}
 static GameObject Cube(string name,Vector3 pos,Vector3 size,Material material,bool collision=true){var go=GameObject.CreatePrimitive(PrimitiveType.Cube);go.name=name;go.transform.SetParent(environment);go.transform.position=pos;go.transform.localScale=size;go.GetComponent<Renderer>().sharedMaterial=material;if(!collision)Object.DestroyImmediate(go.GetComponent<Collider>());return go;}
 static Light LightAt(Vector3 pos,Color color,float range=12){var light=Point("Accent light",pos).gameObject.AddComponent<Light>();light.type=LightType.Point;light.color=color;light.range=range;light.intensity=3;light.cullingMask=~(1<<8);light.shadows=LightShadows.None;return light;}
 static void Atmosphere(){bool dungeon=chapter==6,winter=chapter==5;
  if(!dungeon){
   string skyPath=Output+"/ExpansionSky_"+chapter+".mat";
   var animeShader=Shader.Find("AnimeDungeon/AnimeSky")??Shader.Find("Skybox/Procedural");
   var sky=AssetDatabase.LoadAssetAtPath<Material>(skyPath);
   if(!sky){sky=new Material(animeShader);AssetDatabase.CreateAsset(sky,skyPath);}
   else sky.shader=animeShader;
   AnimeSkySystem.ConfigureMaterial(sky,chapter);
   EditorUtility.SetDirty(sky);
   RenderSettings.skybox=sky;
  }else RenderSettings.skybox=null;RenderSettings.ambientMode=AmbientMode.Trilight;RenderSettings.ambientSkyColor=dungeon?new Color(.34f,.38f,.50f):new Color(.55f,.66f,.8f);RenderSettings.ambientEquatorColor=dungeon?new Color(.25f,.28f,.38f):new Color(.34f,.4f,.48f);RenderSettings.ambientGroundColor=dungeon?new Color(.17f,.19f,.25f):new Color(.13f,.14f,.19f);RenderSettings.fog=true;RenderSettings.fogMode=FogMode.ExponentialSquared;RenderSettings.fogColor=dungeon?new Color(.065f,.075f,.12f):winter?new Color(.61f,.7f,.8f):new Color(.44f,.6f,.7f);RenderSettings.fogDensity=dungeon?.0085f:.007f;
  var sun=Point("Sun",Vector3.zero).gameObject.AddComponent<Light>();sun.type=LightType.Directional;sun.transform.rotation=Quaternion.Euler(47,-33,0);sun.intensity=dungeon?.85f:1.25f;sun.color=winter?new Color(.78f,.87f,1):new Color(1,.9f,.76f);sun.shadows=LightShadows.Soft;sun.cullingMask=~(1<<8);RenderSettings.sun=sun;
  string volPath=Output+"/Atmosphere_Exp_"+chapter+".asset";
  var profile=AssetDatabase.LoadAssetAtPath<VolumeProfile>(volPath);
  if(!profile){
   profile=ScriptableObject.CreateInstance<VolumeProfile>();AssetDatabase.CreateAsset(profile,volPath);
   var colorAdj=profile.Add<ColorAdjustments>(true);colorAdj.contrast.value=10f;colorAdj.saturation.value=winter?6f:10f;
   var bloom=profile.Add<Bloom>(true);bloom.intensity.value=dungeon?.42f:.32f;bloom.threshold.value=1.05f;
   var tone=profile.Add<Tonemapping>(true);tone.mode.value=TonemappingMode.ACES;
   var vignette=profile.Add<Vignette>(true);vignette.intensity.value=.18f;
   foreach(var comp in profile.components)AssetDatabase.AddObjectToAsset(comp,profile);
   EditorUtility.SetDirty(profile);
  }
  var vol=Point("Expansion atmosphere volume",Vector3.zero).gameObject.AddComponent<Volume>();vol.isGlobal=true;vol.sharedProfile=profile;
 }
 static void Ground(Color color){
  var ground=Point("Walkable landscape",Vector3.zero).gameObject;var mesh=new Mesh();var verts=new List<Vector3>();var triangles=new List<int>();
  for(int z=0;z<=30;z++)for(int x=0;x<=20;x++)verts.Add(new Vector3(-50+x*5,Height(-15+z*5),-15+z*5));
  for(int z=0;z<30;z++)for(int x=0;x<20;x++){int i=z*21+x;triangles.AddRange(new[]{i,i+21,i+1,i+1,i+21,i+22});}
  mesh.SetVertices(verts);mesh.SetTriangles(triangles,0);mesh.RecalculateNormals();mesh.RecalculateBounds();string path=Output+"/Ground_"+chapter+".asset";var existing=AssetDatabase.LoadAssetAtPath<Mesh>(path);if(existing){EditorUtility.CopySerialized(mesh,existing);Object.DestroyImmediate(mesh);mesh=existing;}else AssetDatabase.CreateAsset(mesh,path);
  ground.AddComponent<MeshFilter>().sharedMesh=mesh;ground.AddComponent<MeshRenderer>().sharedMaterial=Surface("Ground_"+chapter,color);ground.AddComponent<MeshCollider>().sharedMesh=mesh;
  for(int z=-4;z<104;z+=6){var road=Cube("Worn trail",new Vector3(0,Height(z)+.02f,z),new Vector3(chapter==4?12:7,.025f,6.05f),Surface("Trail_"+chapter,Color.Lerp(color,new Color(.52f,.43f,.3f),.32f)),false);road.transform.rotation=Quaternion.Euler(chapter==3?-Mathf.Atan(.045f)*Mathf.Rad2Deg:0,0,0);}
 }
 static void Mountain(){Ground(new Color(.28f,.4f,.24f));const string pack="Assets/Holotna/Mountain";
  var curbStone=Surface("Mountain curb stone",new Color(.42f,.43f,.38f));
  foreach(int side in new[]{-1,1})for(int z=0;z<115;z+=9){
   Part(pack,"Rock01",new Vector3(side*25,Height(z)-.5f,z),new Vector3(10,9+(z%4),10),z*13);
   if(z%2==0)Part(pack,"Tree01A",new Vector3(side*19,Height(z),z+3),new Vector3(5,9,5),z*27,false);
   if(Mathf.Abs(z-29)>6&&Mathf.Abs(z-57)>6){
    Part(pack,"Rock01",new Vector3(side*(12.5f+(z%3)),Height(z)-.2f,z+4),new Vector3(3.2f,2.4f+(z%2),3.2f),z*31,false);
    if(z%18==0)Part(pack,"Tree01A",new Vector3(side*11.2f,Height(z),z+1),new Vector3(3.8f,7.2f,3.8f),z*19,false);
   }
   if(z%18==9&&z<90)Cube("Trail stone marker",new Vector3(side*4.2f,Height(z)+.28f,z),new Vector3(.38f,.56f,.38f),curbStone,false);
  }
  foreach(int z in new[]{10,18,36,44,65,74})foreach(int side in new[]{-1,1})Part(pack,"Bush01",new Vector3(side*7.8f,Height(z),z),new Vector3(2.8f,1.9f,2.8f),z*7,false);
  foreach(int z in new[]{29,57}){var branch=Cube("Branch trail",new Vector3(0,Height(z)-.11f,z),new Vector3(28,.26f,4),Surface("Mountain branch",new Color(.4f,.41f,.26f)),false);branch.transform.rotation=Quaternion.Euler(-Mathf.Atan(.045f)*Mathf.Rad2Deg,0,0);}
  Part(pack,"Mountain01",new Vector3(-48,-4,100),new Vector3(70,55,65),30,false);Part(pack,"Mountain01",new Vector3(53,-6,68),new Vector3(65,48,70),-45,false);Part(pack,"Mountain01",new Vector3(4,-3,138),new Vector3(82,58,65),12,false);
 }
 static void Citadel(){Ground(new Color(.34f,.34f,.29f));const string pack="Assets/MedievalTownExteriors",mtn="Assets/Holotna/Mountain";
  var plinthMat=Surface("Citadel plinth",new Color(.38f,.38f,.35f));
  foreach(int side in new[]{-1,1})for(int row=0;row<6;row++){int z=6+row*17;Part(pack,"Building_"+(char)('a'+row%6),new Vector3(side*21,0,z),new Vector3(11,12+row%3*2,12),side<0?90:-90);Cube("Lantern plinth",new Vector3(side*8,.18f,z),new Vector3(.9f,.36f,.9f),plinthMat,false);Part(pack,"Lantern_post",new Vector3(side*8,.32f,z),new Vector3(.8f,4,.8f),0,false);LightAt(new Vector3(side*8,3.2f,z),new Color(1,.65f,.28f),9);}
  foreach(int z in new[]{29,57})Cube("Courtyard paving",new Vector3(0,.005f,z),new Vector3(34,.012f,13),Surface("Courtyard stone",new Color(.43f,.43f,.4f)),false);
  foreach(int side in new[]{-1,1}){Part(pack,"Cart_a",new Vector3(side*10,0,15),new Vector3(3,2.5f,4),side*24);Part(pack,"Barrel",new Vector3(side*14,0,40),new Vector3(1.4f,2,1.4f));}Part(pack,"Well",new Vector3(-8,0,91),new Vector3(3,4,3));
  // Close far citadel square & mountain backdrop
  foreach(int sx in new[]{-12,0,12})Part(pack,"Building_c",new Vector3(sx,0,118),new Vector3(12,13,12),180,false);
  Part(mtn,"Mountain01",new Vector3(-42,-6,136),new Vector3(72,44,60),20,false);Part(mtn,"Mountain01",new Vector3(44,-6,134),new Vector3(72,46,60),-25,false);
 }
 static void Winter(){Ground(new Color(.79f,.85f,.9f));const string pack="Assets/Winter House - small village",mtn="Assets/Holotna/Mountain";
  foreach(int side in new[]{-1,1})foreach(int z in new[]{5,31,58,99}){Part(pack,"winter_house",new Vector3(side*22,0,z),new Vector3(11,10,11),side<0?90:-90);Part(pack,"fir_tree",new Vector3(side*16,0,z+9),new Vector3(4,8,4),z);}
  foreach(int side in new[]{-1,1})for(int z=8;z<110;z+=14){if((side<0&&(Mathf.Abs(z-23)<6||Mathf.Abs(z-61)<6))||(side>0&&Mathf.Abs(z-42)<6))continue;Part(pack,"lamp",new Vector3(side*8.2f,0,z),new Vector3(.7f,3.2f,.7f),0,false);LightAt(new Vector3(side*8.2f,2.7f,z),new Color(1,.59f,.25f),9);}Part(pack,"snowman",new Vector3(-9,0,12),new Vector3(1.7f,2.3f,1.7f),0,false);
  // Distant winter pines and alpine peaks closing the snowy horizon
  foreach(int sx in new[]{-18,-6,6,18})Part(pack,"fir_tree",new Vector3(sx,0,118),new Vector3(5.5f,10.5f,5.5f),sx*11,false);
  var snowPeak=Part(mtn,"Mountain01",new Vector3(-38,-5,138),new Vector3(78,52,65),18,false);
  var snowPeakR=Part(mtn,"Mountain01",new Vector3(38,-5,136),new Vector3(78,50,65),-22,false);
  var peakMat=Surface("WinterPeak",new Color(.76f,.83f,.92f));
  foreach(var r in snowPeak.GetComponentsInChildren<Renderer>())r.sharedMaterial=peakMat;
  foreach(var r in snowPeakR.GetComponentsInChildren<Renderer>())r.sharedMaterial=peakMat;
 }
 static void Dungeon(){const string pack="Assets/BrokenVector/LowPolyDungeon";var cells=new HashSet<Vector2Int>();Action<int,int,int,int> room=(minX,maxX,minZ,maxZ)=>{for(int x=minX;x<=maxX;x++)for(int z=minZ;z<=maxZ;z++)cells.Add(new Vector2Int(x,z));};
  room(-1,1,-1,13);room(-4,-2,3,6);room(2,4,7,10);room(-4,-1,10,12);room(-2,2,13,17);
  var masonry=Surface("Dungeon masonry",new Color(.24f,.23f,.22f));
  var trimStone=Surface("Dungeon trim",new Color(.30f,.31f,.35f));
  var ceilingStone=Surface("Dungeon vault ceiling",new Color(.19f,.20f,.24f));
  foreach(var cell in cells){
   float x=cell.x*6,z=cell.y*6;
   Part(pack,"FloorTIle",new Vector3(x,-.18f,z),new Vector3(6,.18f,6));
   // One-sided downward-facing ceiling slab: encloses gameplay view while culling cleanly from overhead overview cameras.
   var ceil=GameObject.CreatePrimitive(PrimitiveType.Quad);ceil.name="Dungeon vault ceiling";ceil.transform.SetParent(environment);
   ceil.transform.SetPositionAndRotation(new Vector3(x,5.42f,z),Quaternion.Euler(-90f,0f,0f));ceil.transform.localScale=new Vector3(6.04f,6.04f,1f);
   Object.DestroyImmediate(ceil.GetComponent<Collider>());
   var ceilR=ceil.GetComponent<Renderer>();ceilR.sharedMaterial=ceilingStone;ceilR.shadowCastingMode=ShadowCastingMode.Off;
   foreach(var direction in new[]{Vector2Int.left,Vector2Int.right,Vector2Int.up,Vector2Int.down})if(!cells.Contains(cell+direction)){
   var wallPosition=new Vector3(x+direction.x*3,0,z+direction.y*3);Part(pack,"Dungeon_Wall_Var1",wallPosition,new Vector3(6,5,.65f),direction.x!=0?90:0,false);
   Cube("Solid dungeon wall",wallPosition+Vector3.up*2.5f,direction.x!=0?new Vector3(.5f,5,6):new Vector3(6,5,.5f),masonry);
   Cube("Dungeon wall cornice",wallPosition+Vector3.up*5.12f,direction.x!=0?new Vector3(.85f,.32f,6.1f):new Vector3(6.1f,.32f,.85f),trimStone,false);
   if((direction.x!=0&&cell.y>=0&&cell.y%2==0)||(direction.y!=0&&cell.x==0)){
    Vector3 normal=new Vector3(-direction.x,0,-direction.y);
    float torchYaw=direction.x<0?90:direction.x>0?-90:direction.y>0?180:0;
    Part(pack,"Torch_Wall",wallPosition+normal*.42f+Vector3.up*2.1f,new Vector3(.45f,1.4f,.6f),torchYaw,false);
    LightAt(wallPosition+normal*1.35f+Vector3.up*2.8f,new Color(1,.58f,.24f),15);
   }
  }}
  // Vaulted overhead stone arch ribs along the main corridor
  for(int z=6;z<=72;z+=12){
   Cube("Dungeon arch rib",new Vector3(0,5.35f,z),new Vector3(17.6f,.42f,.68f),trimStone,false);
   foreach(int side in new[]{-1,1})Cube("Dungeon arch corbel",new Vector3(side*8.2f,4.7f,z),new Vector3(1.1f,.95f,.75f),trimStone,false);
  }
  var pathStone=Surface("Dungeon runner",new Color(.31f,.32f,.36f));
  var runeGlow=Surface("Dungeon rune strip",new Color(.14f,.78f,.96f));runeGlow.EnableKeyword("_EMISSION");runeGlow.SetColor("_EmissionColor",new Color(.1f,.65f,.95f)*1.6f);
  Cube("Main corridor runner",new Vector3(0,.01f,46),new Vector3(3.2f,.02f,100),pathStone,false);
  Cube("Main corridor rune L",new Vector3(-1.45f,.016f,46),new Vector3(.12f,.02f,100),runeGlow,false);
  Cube("Main corridor rune R",new Vector3(1.45f,.016f,46),new Vector3(.12f,.02f,100),runeGlow,false);
  Cube("Alcove 1 runner",new Vector3(-9,.01f,27),new Vector3(18,.02f,2.8f),pathStone,false);
  Cube("Alcove 1 rune",new Vector3(-9,.016f,27),new Vector3(18,.02f,.16f),runeGlow,false);
  Cube("Alcove 2 runner",new Vector3(9,.01f,51),new Vector3(18,.02f,2.8f),pathStone,false);
  Cube("Alcove 2 rune",new Vector3(9,.016f,51),new Vector3(18,.02f,.16f),runeGlow,false);
  Cube("Chest alcove runner",new Vector3(-9,.01f,69),new Vector3(18,.02f,2.4f),pathStone,false);
  foreach(int x in new[]{-12,12})foreach(int z in new[]{84,96})Part(pack,"Pillar",new Vector3(x,0,z),new Vector3(1.5f,5,1.5f));
 }
 static ExpansionStage.Objective Objective(Vector3 pos,int index,bool lantern){
  pos.y=Height(pos.z);var marker=Point((lantern?"Đèn phong ấn ":"Phong ấn ")+(index+1),pos);
  var mat=Surface("Seal glow",new Color(.15f,.88f,1));mat.EnableKeyword("_EMISSION");mat.SetColor("_EmissionColor",new Color(.12f,.75f,1)*2.2f);
  if(lantern){Part("Assets/Winter House - small village","lamp",pos,new Vector3(.9f,2.8f,.9f),0,false);}
  else{
   var stone=Surface("Seal stone",new Color(.20f,.24f,.33f));var trim=Surface("Seal trim",new Color(.32f,.38f,.50f));
   Cube("Seal base",pos+Vector3.up*.14f,new Vector3(1.55f,.28f,1.55f),trim,false).transform.SetParent(marker,true);
   Cube("Seal pedestal",pos+Vector3.up*.58f,new Vector3(1.05f,.82f,1.05f),stone).transform.SetParent(marker,true);
   Cube("Seal capital",pos+Vector3.up*1.04f,new Vector3(1.28f,.14f,1.28f),trim,false).transform.SetParent(marker,true);
   var crystal=Cube("Seal obelisk",pos+Vector3.up*1.65f,new Vector3(.38f,.72f,.38f),mat,false);crystal.transform.rotation=Quaternion.Euler(0,45,0);crystal.transform.SetParent(marker,true);
  }
  var glow=GameObject.CreatePrimitive(PrimitiveType.Sphere);glow.name="Objective light";glow.transform.SetParent(marker);glow.transform.localPosition=Vector3.up*(lantern?2.55f:1.65f);glow.transform.localScale=Vector3.one*.45f;Object.DestroyImmediate(glow.GetComponent<Collider>());var glowRenderer=glow.GetComponent<Renderer>();glowRenderer.sharedMaterial=mat;glowRenderer.enabled=false;LightAt(pos+Vector3.up*(lantern?2.7f:2),lantern?new Color(1,.65f,.2f):new Color(.15f,.75f,1),9).transform.SetParent(glow.transform,true);
  return new ExpansionStage.Objective{title=(lantern?"Thắp đèn ":chapter==4?"Thu ấn lệnh ":chapter==6?"Thu mảnh ấn ":"Phá phong ấn ")+(index+1),marker=marker,glow=glow,guards=new[]{Point("Guard A",pos+new Vector3(-3,.08f,-3)),Point("Guard B",pos+new Vector3(3,.08f,2)),Point("Guard C",pos+new Vector3(0,.08f,4))}};
 }
 static void Gate(ExpansionStage stage,float width){
  float y=Height(78);var stone=Surface("Gate stone",new Color(.23f,.26f,.32f));var trim=Surface("Gate trim",new Color(.33f,.37f,.45f));
  stage.gate=new GameObject("Sealed gate / opens after objectives");stage.gate.transform.SetParent(environment);stage.gate.transform.position=new Vector3(0,y,78);var collision=stage.gate.AddComponent<BoxCollider>();collision.center=Vector3.up*3.2f;collision.size=new Vector3(width,6.4f,.65f);
  var energy=Surface("Gate energy",new Color(.14f,.76f,.95f));energy.EnableKeyword("_EMISSION");energy.SetColor("_EmissionColor",new Color(.1f,.65f,.95f)*1.6f);
  float half=chapter==6?8:10;
  for(float x=-half;x<=half;x+=1.3f){var bar=Cube("Seal energy bar",new Vector3(x,y+3.2f,78),new Vector3(.12f,6.2f,.14f),energy,false);bar.transform.SetParent(stage.gate.transform,true);}
  Cube("Seal crossbeam",new Vector3(0,y+3.2f,78),new Vector3(half*2,.16f,.2f),energy,false).transform.SetParent(stage.gate.transform,true);
  foreach(int side in new[]{-1,1}){
   Cube("Gate pillar base",new Vector3(side*(half+1),y+.45f,78),new Vector3(2.2f,.9f,2.4f),trim,false);
   Cube("Gate pillar",new Vector3(side*(half+1),y+3.6f,78),new Vector3(1.65f,7.2f,2f),stone);
   Cube("Gate pillar capital",new Vector3(side*(half+1),y+6.8f,78),new Vector3(2.15f,.5f,2.35f),trim,false);
   if(width>22)Cube("Gate flanking wall",new Vector3(side*20,y+3,78),new Vector3(16,6,1.4f),stone);
  }
  Cube("Gate lintel",new Vector3(0,y+7.2f,78),new Vector3(half*2+4.4f,1.1f,2.2f),stone);
  Cube("Gate lintel crest",new Vector3(0,y+7.85f,78),new Vector3(half*2+5f,.35f,2.4f),trim,false);
 }
 static void Chest(ExpansionStage stage,Vector3 pos){pos.y=Height(pos.z);stage.chest=Point("Optional treasure",pos);Part("Assets/BrokenVector/LowPolyDungeon","Chest",pos,new Vector3(1.7f,1.4f,1.1f),0,false);stage.chestLid=Cube("Treasure lid",pos+Vector3.up*1.35f,new Vector3(1.65f,.12f,1.1f),Surface("Treasure gold",new Color(.88f,.66f,.24f)),false);LightAt(pos+Vector3.up*2,new Color(1,.71f,.24f),8);}
}
}
