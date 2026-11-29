using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
namespace AnimeDungeon {
// Decorative stage only: no colliders, combat actors, scene loads or progression writes.
sealed class MenuRealmStage {
 const int Layer=13;
 readonly DungeonGame game;readonly GameObject root;readonly Camera camera;
 readonly List<Object> owned=new();readonly RigMotion[] idleMotions=new RigMotion[3];
 readonly Dictionary<LineRenderer,Vector3[]> linePoints=new();
 readonly List<LineRenderer> chakra=new(),lightning=new(),portalLines=new();
 readonly Material backdrop,slate,energy,lineEnergy,smoke,rift;readonly Transform backplate,portal;
 readonly ColorAdjustments menuGrade;
 readonly Light narutoLight,sasukeLight,rezeLight;
 bool visible,savedViewEnabled;float time,appearanceAge;
 readonly Color orange=new(1,.59f,.14f),electric=new(.35f,.35f,1),crimson=new(1,.20f,.07f);

 public MenuRealmStage(DungeonGame game,Transform owner){
 this.game=game;root=new GameObject("Main Menu • Floating Realm");root.layer=Layer;root.transform.SetParent(owner,false);root.transform.position=new Vector3(0,2000,0);
 camera=Node("Menu cinematic camera",root.transform,Vector3.zero).AddComponent<Camera>();camera.enabled=false;camera.cullingMask=1<<Layer;camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=new Color(.06f,.08f,.16f);camera.fieldOfView=34;camera.nearClipPlane=.05f;camera.farClipPlane=90;camera.depth=game.view.depth+1;camera.allowHDR=true;camera.allowMSAA=true;camera.useOcclusionCulling=false;
 var cameraData=camera.GetUniversalAdditionalCameraData();cameraData.renderType=CameraRenderType.Base;cameraData.renderPostProcessing=true;cameraData.volumeLayerMask=1<<Layer;cameraData.renderShadows=true;
 var profile=Own(ScriptableObject.CreateInstance<VolumeProfile>());menuGrade=Own(profile.Add<ColorAdjustments>(true));menuGrade.postExposure.value=-3.2f;menuGrade.contrast.value=6;menuGrade.saturation.value=12;
 var bloom=Own(profile.Add<Bloom>(true));bloom.intensity.value=.24f;bloom.threshold.value=1.25f;bloom.scatter.value=.55f;
 var vignette=Own(profile.Add<Vignette>(true));vignette.intensity.value=.16f;vignette.smoothness.value=.72f;
 var volume=Node("Realm cinematic atmosphere",root.transform,Vector3.zero).AddComponent<Volume>();volume.isGlobal=true;volume.priority=140;volume.sharedProfile=profile;
 backdrop=Clone("UI/MenuRealmBackdrop");slate=Clone("UI/MenuRealmSlate");energy=Clone("VFX/AtlasTemplate");energy.SetTexture("_BaseMap",Resources.Load<Texture2D>("VFX/spark_01_a"));
 lineEnergy=Own(new Material(energy));lineEnergy.name="Menu only / continuous energy ribbons";lineEnergy.SetTexture("_BaseMap",Texture2D.whiteTexture);lineEnergy.SetColor("_BaseColor",new Color(1.3f,1.3f,1.3f,1));
 smoke=MakeSmokeMaterial();
 backplate=MeshNode("Distant fantasy citadel and mountains",camera.transform,Quad(),backdrop,new Vector3(0,0,35)).transform;
 MeshNode("Floating slate terrace",root.transform,Terrace(),slate,new Vector3(1.7f,0,1.8f));
 AddTerraceInlay();
 portal=Node("Astral gate",root.transform,new Vector3(2.05f,1.85f,5.3f)).transform;portal.localRotation=Quaternion.Euler(0,-7,8);
 rift=Clone("UI/MenuRealmRift");var veil=MeshNode("Swirling rift",portal,Quad(),rift,Vector3.zero);veil.transform.localScale=Vector3.one*3.25f;
 var metal=Own(new Material(slate));metal.color=new Color(.36f,.32f,.58f);if(metal.HasProperty("_EmissionColor")){metal.EnableKeyword("_EMISSION");metal.SetColor("_EmissionColor",new Color(.24f,.18f,.52f));}metal.mainTextureScale=Vector2.one;
 MeshNode("Sculpted astral arch",portal,Torus(1.58f,.011f,96,8),metal,Vector3.zero);
 for(int i=0;i<3;i++){var line=Line("Moving portal filaments",portal,i==0?new Color(.35f,.62f,1,.54f):new Color(.53f,.29f,1,.25f),i==0?.012f:.008f,120);portalLines.Add(line);}
 AddHeroes();
 Spot("Warm sunset key",new Vector3(-1.2f,5,-3.8f),new Vector3(1.8f,1,1.8f),new Color(1,.77f,.55f),28,16,82,true);
 Spot("Cool frontal fill",new Vector3(5.5f,3,-2.5f),new Vector3(2,1,1.5f),new Color(.57f,.72f,1),18,13,85,false);
 Spot("Violet portal rim",new Vector3(2.7f,4.2f,5.4f),new Vector3(2,1,1.3f),new Color(.59f,.43f,1),26,12,90,false);
 narutoLight=Point("Chakra reflected light",new Vector3(.9f,1,1),orange,1.2f,2.6f);
 sasukeLight=Point("Lightning reflected light",new Vector3(2.2f,1,1.6f),electric,1.1f,2.5f);
 rezeLight=Point("Ember reflected light",new Vector3(3.45f,.65f,1.4f),crimson,.9f,2.3f);
 AddAtmosphere();root.SetActive(false);
 }

 T Own<T>(T value) where T:Object {owned.Add(value);return value;}
 Material Clone(string path){var source=Resources.Load<Material>(path);return Own(new Material(source){name="Menu only / "+path});}
 static GameObject Node(string name,Transform parent,Vector3 position){var go=new GameObject(name);go.layer=Layer;go.transform.SetParent(parent,false);go.transform.localPosition=position;return go;}
 GameObject MeshNode(string name,Transform parent,Mesh mesh,Material material,Vector3 position){var go=Node(name,parent,position);go.AddComponent<MeshFilter>().sharedMesh=mesh;var renderer=go.AddComponent<MeshRenderer>();renderer.sharedMaterial=material;renderer.shadowCastingMode=ShadowCastingMode.Off;renderer.receiveShadows=true;return go;}
 Mesh Quad(){var mesh=Own(new Mesh{name="Menu plane"});mesh.vertices=new[]{new Vector3(-.5f,-.5f,0),new Vector3(.5f,-.5f,0),new Vector3(.5f,.5f,0),new Vector3(-.5f,.5f,0)};mesh.uv=new[]{Vector2.zero,Vector2.right,Vector2.one,Vector2.up};mesh.colors=new[]{Color.white,Color.white,Color.white,Color.white};mesh.triangles=new[]{0,2,1,0,3,2};mesh.RecalculateNormals();mesh.RecalculateBounds();return mesh;}
 Mesh Terrace(){
 const int count=80;var vertices=new List<Vector3>{Vector3.zero};var uv=new List<Vector2>{Vector2.zero};var triangles=new List<int>();
 for(int i=0;i<=count;i++){float a=i*Mathf.PI*2/count,r=1+.018f*Mathf.Sin(a*7)+.008f*Mathf.Sin(a*13);vertices.Add(new Vector3(Mathf.Cos(a)*6.2f*r,0,Mathf.Sin(a)*3.8f*r));uv.Add(new Vector2(vertices[^1].x,vertices[^1].z)*.16f);}
 for(int i=0;i<count;i++)triangles.AddRange(new[]{0,i+2,i+1});
 int start=vertices.Count;for(int i=0;i<=count;i++){var p=vertices[i+1];vertices.Add(p+Vector3.down*(.42f+.06f*Mathf.Sin(i*Mathf.PI*12/count)));uv.Add(new Vector2(i*.2f,0));}
 for(int i=0;i<count;i++)triangles.AddRange(new[]{i+1,i+2,start+i,start+i,i+2,start+i+1});
 var mesh=Own(new Mesh{name="Sculpted slate overlook"});mesh.SetVertices(vertices);mesh.SetUVs(0,uv);mesh.SetTriangles(triangles,0);mesh.RecalculateNormals();mesh.RecalculateBounds();return mesh;
 }
 Mesh Torus(float radius,float tube,int segments,int sides){
 var vertices=new Vector3[(segments+1)*(sides+1)];var uv=new Vector2[vertices.Length];var indices=new List<int>();
 for(int i=0;i<=segments;i++)for(int j=0;j<=sides;j++){float a=i*Mathf.PI*2/segments,b=j*Mathf.PI*2/sides;int k=i*(sides+1)+j;vertices[k]=new Vector3(Mathf.Cos(a)*(radius+tube*Mathf.Cos(b)),Mathf.Sin(a)*(radius+tube*Mathf.Cos(b)),tube*Mathf.Sin(b));uv[k]=new Vector2(i/(float)segments,j/(float)sides);if(i<segments&&j<sides){int n=k+sides+1;indices.AddRange(new[]{k,n,k+1,n,n+1,k+1});}}
 var mesh=Own(new Mesh{name="Astral gate carved arch"});mesh.vertices=vertices;mesh.uv=uv;mesh.SetTriangles(indices,0);mesh.RecalculateNormals();mesh.RecalculateBounds();return mesh;
 }
 void AddTerraceInlay(){
 // Carved seams, not combat range indicators.
 var seamMaterial=Own(new Material(slate));seamMaterial.color=new Color(.11f,.14f,.22f);
 for(int i=0;i<9;i++){float a=i*40*Mathf.Deg2Rad;var seam=Node("Slate radial seam",root.transform,new Vector3(1.7f,.002f,1.8f)).AddComponent<LineRenderer>();seam.sharedMaterial=seamMaterial;seam.useWorldSpace=false;seam.positionCount=2;seam.startWidth=seam.endWidth=.015f;seam.SetPosition(0,new Vector3(Mathf.Cos(a)*1.3f,0,Mathf.Sin(a)*1.3f));seam.SetPosition(1,new Vector3(Mathf.Cos(a)*5.5f,0,Mathf.Sin(a)*3.5f));seam.shadowCastingMode=ShadowCastingMode.Off;}
 }

 void AddHeroes(){
 var positions=new[]{new Vector3(.85f,.015f,1.15f),new Vector3(2.20f,.015f,1.85f),new Vector3(3.45f,.015f,1.25f)};
 var shadowMaterial=Own(new Material(smoke));shadowMaterial.name="Menu only / soft contact shadow";shadowMaterial.SetColor("_BaseColor",new Color(.025f,.02f,.04f,.42f));shadowMaterial.SetFloat("_Cull",0);shadowMaterial.renderQueue=2990;
 for(int i=0;i<3;i++){
 if(!game.HasRig(i))continue;
 var actor=Object.Instantiate(game.heroes[i],root.transform);actor.name="Menu Idle / "+game.names[i];actor.transform.localPosition=positions[i];actor.transform.localRotation=Quaternion.Euler(0,i==0?176:i==1?194:166,0);actor.transform.localScale*=i==0?1.10f:1.04f;
 AnimeStylizer.ApplyHero(actor,i,1.25f);
 foreach(var t in actor.GetComponentsInChildren<Transform>(true))t.gameObject.layer=Layer;
 foreach(var collider in actor.GetComponentsInChildren<Collider>(true))collider.enabled=false;
 foreach(var body in actor.GetComponentsInChildren<Rigidbody>(true)){body.isKinematic=true;body.detectCollisions=false;}
 var motion=actor.GetComponent<RigMotion>();if(!motion)motion=actor.AddComponent<RigMotion>();motion.Play("Idle_Loop");motion.enabled=false;idleMotions[i]=motion;
 // Menu copies are sampled independently; gameplay animation components are unchanged.
 motion.Pose("Idle_Loop",i*.83f,1);
 var shadow=MeshNode("Contact shadow / "+game.names[i],root.transform,Quad(),shadowMaterial,new Vector3(positions[i].x,.004f,positions[i].z));shadow.transform.localRotation=Quaternion.Euler(90,0,0);shadow.transform.localScale=new Vector3(.95f,.58f,1);shadow.GetComponent<MeshRenderer>().receiveShadows=false;
 if(i==0){for(int j=0;j<3;j++)chakra.Add(Line("Flowing golden chakra",actor.transform,new Color(1,.65f,.22f,.36f),.010f,55));Particles("Naruto chakra motes",actor.transform,new Vector3(0,.22f,.12f),orange,25,.8f,1.3f,.035f,.075f,.42f,false);}
 if(i==1){for(int j=0;j<3;j++)lightning.Add(Line("Sasuke electric arc",actor.transform,j==0?new Color(.34f,.64f,1,.8f):new Color(.60f,.32f,1,.65f),.015f,15));Particles("Sasuke ion sparks",actor.transform,new Vector3(0,.45f,.13f),electric,7,.4f,.75f,.025f,.055f,.36f,false);}
 if(i==2){Particles("Reze fire",actor.transform,new Vector3(.18f,.08f,.25f),crimson,10,.4f,.85f,.12f,.22f,.28f,true);Particles("Reze red sparks",actor.transform,new Vector3(-.25f,.24f,.16f),new Color(1,.37f,.12f),11,.65f,1.05f,.02f,.045f,.28f,false);Smoke("Reze drifting smoke",actor.transform,new Vector3(.12f,.18f,.35f),new Color(.24f,.19f,.25f,.18f),4,.35f,.75f,1.7f,new Vector3(.45f,.12f,.3f));}
 }
 }

 LineRenderer Line(string name,Transform parent,Color color,float width,int count){var line=Node(name,parent,Vector3.zero).AddComponent<LineRenderer>();line.sharedMaterial=lineEnergy;line.useWorldSpace=false;line.positionCount=count;line.widthMultiplier=width;line.widthCurve=new AnimationCurve(new Keyframe(0,0),new Keyframe(.1f,.8f),new Keyframe(.8f,1),new Keyframe(1,0));line.startColor=line.endColor=color;line.shadowCastingMode=ShadowCastingMode.Off;line.receiveShadows=false;linePoints[line]=new Vector3[count];return line;}
 Light Point(string name,Vector3 position,Color color,float intensity,float range){var light=Node(name,root.transform,position).AddComponent<Light>();light.type=LightType.Point;light.color=color;light.intensity=intensity;light.range=range;light.cullingMask=1<<Layer;light.shadows=LightShadows.None;return light;}
 void Spot(string name,Vector3 position,Vector3 target,Color color,float intensity,float range,float angle,bool shadow){var light=Node(name,root.transform,position).AddComponent<Light>();light.transform.localRotation=Quaternion.LookRotation(target-position);light.type=LightType.Spot;light.color=color;light.intensity=intensity;light.range=range;light.spotAngle=angle;light.innerSpotAngle=angle*.65f;light.cullingMask=1<<Layer;light.shadows=shadow?LightShadows.Soft:LightShadows.None;light.shadowStrength=.55f;}

 ParticleSystem Particles(string name,Transform parent,Vector3 position,Color color,float rate,float lifeMin,float lifeMax,float sizeMin,float sizeMax,float radius,bool fire){
 var ps=Node(name,parent,position).AddComponent<ParticleSystem>();ps.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);ps.transform.localRotation=Quaternion.Euler(-90,0,0);
 var main=ps.main;main.loop=true;main.prewarm=true;main.duration=4;main.useUnscaledTime=true;main.startLifetime=new ParticleSystem.MinMaxCurve(lifeMin,lifeMax);main.startSpeed=new ParticleSystem.MinMaxCurve(.45f,fire?1:.85f);main.startSize=new ParticleSystem.MinMaxCurve(sizeMin,sizeMax);main.startColor=color;main.maxParticles=100;main.simulationSpace=ParticleSystemSimulationSpace.Local;
 var shape=ps.shape;shape.shapeType=ParticleSystemShapeType.Cone;shape.angle=12;shape.radius=radius;var emission=ps.emission;emission.rateOverTime=rate;
 var fade=ps.colorOverLifetime;fade.enabled=true;var gradient=new Gradient();gradient.SetKeys(new[]{new GradientColorKey(Color.white,0),new GradientColorKey(fire?new Color(.45f,.06f,.025f):Color.white,1)},new[]{new GradientAlphaKey(0,0),new GradientAlphaKey(.7f,.18f),new GradientAlphaKey(0,1)});fade.color=gradient;
 var size=ps.sizeOverLifetime;size.enabled=true;size.size=new ParticleSystem.MinMaxCurve(1,AnimationCurve.EaseInOut(0,1,1,0));var renderer=ps.GetComponent<ParticleSystemRenderer>();renderer.sharedMaterial=energy;renderer.shadowCastingMode=ShadowCastingMode.Off;
 if(fire){var fireMaterial=Own(new Material(energy));fireMaterial.SetTexture("_BaseMap",Resources.Load<Texture2D>("VFX/fire_01_8x8"));renderer.sharedMaterial=fireMaterial;var sheet=ps.textureSheetAnimation;sheet.enabled=true;sheet.numTilesX=8;sheet.numTilesY=8;sheet.frameOverTime=new ParticleSystem.MinMaxCurve(1,AnimationCurve.Linear(0,0,1,1));sheet.cycleCount=1;}
 ps.Play();return ps;
 }
 Material MakeSmokeMaterial(){
 var material=Clone("VFX/ParticleTemplate");material.SetFloat("_Surface",1);material.SetInt("_SrcBlend",5);material.SetInt("_DstBlend",10);material.SetInt("_ZWrite",0);material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");material.renderQueue=3000;
 var texture=Own(new Texture2D(96,96,TextureFormat.RGBA32,false));texture.wrapMode=TextureWrapMode.Clamp;for(int y=0;y<96;y++)for(int x=0;x<96;x++){float r=Vector2.Distance(new Vector2(x+.5f,y+.5f),Vector2.one*48)/48;texture.SetPixel(x,y,new Color(1,1,1,Mathf.Pow(Mathf.Clamp01(1-r),2)));}texture.Apply();material.mainTexture=texture;return material;
 }
 void Smoke(string name,Transform parent,Vector3 position,Color color,float rate,float sizeMin,float sizeMax,float lifetime,Vector3 box){
 var ps=Node(name,parent,position).AddComponent<ParticleSystem>();ps.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);var main=ps.main;main.loop=true;main.prewarm=true;main.duration=5;main.useUnscaledTime=true;main.startLifetime=lifetime;main.startSpeed=.08f;main.startSize=new ParticleSystem.MinMaxCurve(sizeMin,sizeMax);main.startColor=color;main.maxParticles=45;main.simulationSpace=ParticleSystemSimulationSpace.Local;
 var shape=ps.shape;shape.shapeType=ParticleSystemShapeType.Box;shape.scale=box;var emission=ps.emission;emission.rateOverTime=rate;var velocity=ps.velocityOverLifetime;velocity.enabled=true;velocity.space=ParticleSystemSimulationSpace.Local;velocity.x=.05f;velocity.y=.09f;
 var fade=ps.colorOverLifetime;fade.enabled=true;var gradient=new Gradient();gradient.SetKeys(new[]{new GradientColorKey(Color.white,0),new GradientColorKey(Color.white,1)},new[]{new GradientAlphaKey(0,0),new GradientAlphaKey(.65f,.25f),new GradientAlphaKey(0,1)});fade.color=gradient;var size=ps.sizeOverLifetime;size.enabled=true;size.size=new ParticleSystem.MinMaxCurve(1,AnimationCurve.Linear(0,.7f,1,1.6f));var renderer=ps.GetComponent<ParticleSystemRenderer>();renderer.sharedMaterial=smoke;renderer.shadowCastingMode=ShadowCastingMode.Off;ps.Play();
 }
 void AddAtmosphere(){
 Smoke("Valley mist behind heroes",root.transform,new Vector3(2,-.10f,5.4f),new Color(.49f,.52f,.72f,.14f),1.2f,2.8f,4.8f,7,new Vector3(8,.2f,1.8f));
 Smoke("Slow foreground haze",root.transform,new Vector3(2,-.35f,-.4f),new Color(.48f,.41f,.59f,.075f),.6f,2,3.4f,6,new Vector3(7,.1f,.4f));
 var dust=Particles("Realm drifting dust",root.transform,new Vector3(2,.15f,2.8f),new Color(1,.76f,.46f,.36f),7,3,5,.012f,.03f,2,false);var shape=dust.shape;shape.shapeType=ParticleSystemShapeType.Box;shape.scale=new Vector3(5,2,4);var main=dust.main;main.startSpeed=.06f;
 }

 public void SetVisible(bool value){
 if(visible==value)return;visible=value;
 if(value){savedViewEnabled=game.view.enabled;game.view.enabled=false;appearanceAge=0;menuGrade.postExposure.value=-3.2f;root.SetActive(true);camera.enabled=true;}
 else{camera.enabled=false;root.SetActive(false);if(game.view)game.view.enabled=savedViewEnabled;}
 }
 public void Animate(float delta){
 if(!visible)return;float dt=Mathf.Min(delta,.05f);time+=dt;appearanceAge+=dt;float sway=Mathf.Sin(time*.13f);
 float reveal=Mathf.SmoothStep(0,1,appearanceAge/.65f);menuGrade.postExposure.value=Mathf.Lerp(-3.2f,.28f,reveal);rift.SetFloat("_MenuTime",time);rift.SetFloat("_Opacity",reveal);
 for(int i=0;i<idleMotions.Length;i++)if(idleMotions[i])idleMotions[i].Pose("Idle_Loop",time*(.94f+i*.025f)+i*.83f,1-Mathf.Exp(-dt*18));
 Vector3 eye=new Vector3(sway*.045f,2.05f+Mathf.Sin(time*.11f)*.018f,-6.6f+Mathf.Cos(time*.10f)*.025f);camera.transform.localPosition=eye;camera.transform.localRotation=Quaternion.LookRotation(new Vector3(sway*.018f,1,2)-eye);
 float height=2*35*Mathf.Tan(camera.fieldOfView*.5f*Mathf.Deg2Rad);backplate.localScale=new Vector3(height*camera.aspect*1.04f,height*1.04f,1);
 var texture=backdrop.mainTexture;float imageAspect=texture?(float)texture.width/texture.height:16f/9;float aspect=camera.aspect;
 backdrop.SetVector("_Crop",new Vector4(Mathf.Min(1,aspect/imageAspect),Mathf.Min(1,imageAspect/aspect),0,0));backdrop.SetVector("_Pan",new Vector4(sway*.0022f,Mathf.Sin(time*.09f)*.0008f,0,0));
 AnimateChakra();AnimateLightning();AnimatePortal();
 narutoLight.intensity=.8f+Mathf.Sin(time*1.6f)*.09f;sasukeLight.intensity=.8f+(Mathf.Repeat(time,.39f)<.11f?.55f:0);rezeLight.intensity=.85f+Mathf.Sin(time*5.4f)*.13f;
 }
 void AnimateChakra(){
 for(int j=0;j<chakra.Count;j++){
   var line=chakra[j];var points=linePoints[line];
   for(int i=0;i<points.Length;i++){
     float u=i/(float)(points.Length-1),angle=u*5+time*(.55f+j*.13f)+j*2.1f;
     float radius=.42f+Mathf.Sin(u*Mathf.PI)*.12f;
     points[i]=new Vector3(Mathf.Cos(angle)*radius,.18f+u*1.75f,Mathf.Sin(angle)*radius*.65f);
   }
   line.SetPositions(points);
   var color=new Color(1,.66f,.22f,.22f+.10f*Mathf.Sin(time*1.5f+j));line.startColor=line.endColor=color;
 }
 }
 void AnimateLightning(){
 for(int j=0;j<lightning.Count;j++){
   var line=lightning[j];bool flash=Mathf.Repeat(time+j*.09f,.39f)<.11f;line.enabled=flash;
   if(!flash)continue;
   float tick=Mathf.Floor(time*22),side=j==1?-1:1;var points=linePoints[line];
   for(int i=0;i<points.Length;i++){
     float u=i/(float)(points.Length-1);
     points[i]=new Vector3(side*(.28f+Mathf.Sin(u*8+tick+j)*.08f),.25f+u*1.4f,.10f+Mathf.Sin(u*11+tick)*.12f);
   }
   line.SetPositions(points);
 }
 }
 void AnimatePortal(){
 for(int j=0;j<portalLines.Count;j++){
   var line=portalLines[j];var points=linePoints[line];float radius=1.48f+j*.065f;
   for(int i=0;i<points.Length;i++){
     float u=i/(float)(points.Length-1),angle=u*Mathf.PI*(j==0?2:1.35f)+time*(j==1?-.12f:.09f)+j*2;
     points[i]=new Vector3(Mathf.Cos(angle)*radius,Mathf.Sin(angle)*radius,-.01f);
   }
   line.SetPositions(points);
 }
 }
 public void Dispose(){if(visible&&game&&game.view)game.view.enabled=savedViewEnabled;if(root)Object.Destroy(root);foreach(var item in owned)if(item)Object.Destroy(item);owned.Clear();linePoints.Clear();}
}
}

