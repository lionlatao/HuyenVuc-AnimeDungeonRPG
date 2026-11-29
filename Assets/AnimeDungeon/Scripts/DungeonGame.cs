using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
namespace AnimeDungeon {
public partial class DungeonGame:MonoBehaviour {
 public GameObject[] heroes;public GameObject dog,cerberus;public GameObject[] enemyTypes;public Transform spawn;public Camera view;public Texture2D[] portraits;public DungeonUI interfacePrefab;
 public string[] names={"Naruto","Sasuke","Reze"};
 public enum Screen{Menu,Select,Play,Pause,Win,Lost,Chapters,Loading,Settings,Help,Finisher,Skills,Inventory,Shop,Blessings}
 public Screen screen;
 public int selected,wave,kills,combo;public float hp=120,energy=100,maxHp=120;public float[] cooldown=new float[4];public float[] cooldownMax={4,7,20,16};
 readonly float[] squadMP={100f,100f,100f};readonly float[,] squadCooldown=new float[3,4];
 readonly Dictionary<SkillMechanic,float>[] squadBuffs={new(),new(),new()};
 float swapCooldown,swapBuffUntil,swapShieldUntil,nextFootstepAt;
 public float SwapCooldown=>swapCooldown;
 public bool HasSwapSurge=>Time.time<swapBuffUntil;
 public bool CanChainAssist=>Time.time<PerfectCounterUntil||foes.Exists(f=>f.boss&&!f.dead&&Time.time<f.brokenUntil);
 public float SquadEnergy(int hero)=>hero==selected?energy:(hero>=0&&hero<squadMP.Length?squadMP[hero]:0f);

 [NonSerialized] public Func<Vector2> movementProvider;public GameObject player,preview;public RigMotion motion;public Vector3 velocity;public string notice="";public float noticeUntil;public string bossAction="";public float hitFlash;public bool testing;
 public readonly List<Foe> foes=new();public readonly List<DamageNumber> numbers=new();
 public const float BaseAttackDamage=24,BaseDefense=0,WalkSpeed=4.5f;
 [Range(.5f,3)] public float jumpHeight=1.45f;
 [Range(.02f,.5f)] public float mouseSensitivity=.16f;
 const float Gravity=22;
 float lastGroundedAt=float.NegativeInfinity,jumpBufferedUntil=float.NegativeInfinity,jumpedAt,landedUntil,previewYaw=180;
 bool airborne,windowFocused=true,pointerCaptured,skipLookFrame;
 public bool IsAirborne=>airborne;
 public bool PointerCaptured=>pointerCaptured;
 public bool AltHeld=>Held(Key.LeftAlt)||Held(Key.RightAlt);
 public class DamageNumber{public Vector3 pos;public string text;public Color color;public float expires;}
 [Serializable]public class Foe{public GameObject go;public CharacterController controller;public BeastMotion anim;public EnemySkin skin;public float hp,max,next,windup,stagger,staggerMeter,staggerMax=100f,brokenUntil;public bool boss,attacking,dead,optional,enraged;public EnemyRank rank;public EnemyBrainState brain;public int level;public ShadowClone decoy;public float lastSeen,retreatAt;public Vector3 knockVelocity;public int pattern;public Vector3 aim;public Renderer[] renderers;public float revealUntil,flash,introUntil,activeUntil,recoverUntil,travel,chargeDistance,nextTrail;public bool resolved,didHit,flashVisible;public Vector3 moveVelocity,attackDirection,home;public MaterialPropertyBlock block;public GameObject windupEffect;}
 CharacterController controller;DungeonUI ui;Camera previewCamera;RenderTexture previewTexture;AudioSource audioSource,windupSource;AudioSource[] sfxPool;int sfxCursor;readonly Dictionary<AudioClip,float> lastClipTime=new();Renderer[] playerRenderers;Volume fallbackVolume;VolumeProfile fallbackProfile;
 float attackAt,attackEnd,dashAt,dashEnd,invulnerable,yaw,pitch=8,vertical,comboUntil,nextWaveAt,shake,bufferedSkillUntil;int nextWave,basicChain,bufferedSkill=-1;Vector3 dashDirection;float transition;
 public float PreviewBlend=>Mathf.SmoothStep(0,1,transition);public RenderTexture PreviewTexture=>previewTexture;public bool HasRig(int i)=>i>=0&&i<heroes.Length&&heroes[i];public bool IsPlaying=>screen==Screen.Play;
 void Start(){
  Time.timeScale=1;
  view.cullingMask&=~(1<<8);view.fieldOfView=55;view.nearClipPlane=.08f;view.allowHDR=true;
  var camData=view.GetUniversalAdditionalCameraData();if(camData)camData.renderPostProcessing=true;
  AnimeSkySystem.ApplyForChapter(LevelIndex,view);
  EnsureScenePostProcessing();
  view.transform.SetPositionAndRotation(new Vector3(22,13,-7),Quaternion.Euler(18,-35,0));
  GamePreferences.Apply();GamePreferences.ApplyVideo();TouchPresentation.Configure();mouseSensitivity=GamePreferences.Sensitivity;
  SetupAudio();gameObject.AddComponent<GameWindow>();gameObject.AddComponent<MobileBudgetDriver>();SetupPreview();
  gameObject.AddComponent<MenuAudio>();gameObject.AddComponent<MenuPresentation>();
  ui=interfacePrefab?Instantiate(interfacePrefab):gameObject.AddComponent<DungeonUI>();ui.game=this;ui.Initialize();StartCampaign();
 }
 void EnsureScenePostProcessing(){
  if(FindObjectsByType<Volume>(FindObjectsSortMode.None).Length>0)return;
  fallbackProfile=ScriptableObject.CreateInstance<VolumeProfile>();
  var tone=fallbackProfile.Add<Tonemapping>(true);tone.mode.value=TonemappingMode.ACES;
  var bloom=fallbackProfile.Add<Bloom>(true);bloom.intensity.value=.32f;bloom.threshold.value=1.05f;bloom.scatter.value=.6f;
  var vig=fallbackProfile.Add<Vignette>(true);vig.intensity.value=.18f;vig.smoothness.value=.72f;
  var col=fallbackProfile.Add<ColorAdjustments>(true);col.contrast.value=8f;col.saturation.value=9f;
  fallbackVolume=new GameObject("Runtime scene atmosphere").AddComponent<Volume>();
  fallbackVolume.transform.SetParent(transform,false);fallbackVolume.isGlobal=true;fallbackVolume.priority=1;fallbackVolume.sharedProfile=fallbackProfile;
 }
 void SetupPreview(){if(SystemInfo.graphicsDeviceType==UnityEngine.Rendering.GraphicsDeviceType.Null)return;previewTexture=new RenderTexture(900,900,24);previewCamera=new GameObject("Hero portrait camera").AddComponent<Camera>();previewCamera.targetTexture=previewTexture;previewCamera.cullingMask=1<<8;previewCamera.clearFlags=CameraClearFlags.SolidColor;previewCamera.backgroundColor=new Color(.03f,.04f,.09f,0);previewCamera.fieldOfView=30;previewCamera.nearClipPlane=.1f;previewCamera.farClipPlane=20;previewCamera.transform.SetPositionAndRotation(new Vector3(150,.96f,-3.7f),Quaternion.Euler(0,0,0));var l=new GameObject("Portrait softbox").AddComponent<Light>();l.type=LightType.Directional;l.intensity=1.7f;l.color=new Color(.84f,.92f,1);l.cullingMask=1<<8;l.transform.rotation=Quaternion.Euler(35,-35,0);var rim=new GameObject("Portrait violet rim").AddComponent<Light>();rim.type=LightType.Point;rim.transform.position=new Vector3(151.2f,1.8f,.8f);rim.color=new Color(.48f,.22f,1);rim.intensity=7;rim.range=5;rim.cullingMask=1<<8;rim.transform.SetParent(previewCamera.transform,true);l.transform.SetParent(previewCamera.transform,true);}
 public void Show(Screen value){screen=value;if(!CombatSession)ClearEnemyEffects();Time.timeScale=SimulationPaused?0:1;if(previewCamera)previewCamera.enabled=value==Screen.Select;SyncPointer();ui?.Rebuild();}
 public void Select(int index){if(!HasRig(index))return;selected=index;Preview();ui.Rebuild();}
 public void Preview(){if(preview)Destroy(preview);previewYaw=180;preview=Instantiate(heroes[selected],new Vector3(150,0,0),Quaternion.Euler(0,previewYaw,0));AnimeStylizer.ApplyHero(preview,selected,1.25f);foreach(var t in preview.GetComponentsInChildren<Transform>(true))t.gameObject.layer=8;preview.AddComponent<RigMotion>();transition=0;Chime(.45f,CombatAudio.Get("Select"));}
 public void RotatePreview(float delta){if(screen==Screen.Select)previewYaw-=delta*.35f;}
 public void OpenSelect(){Cleanup();Show(Screen.Select);Preview();ui.Rebuild();}
 void Cleanup(){
  Expansion?.EndRun();RiftCrystal.ClearAll();EnemyVenomShot.ClearAll();
  for(int i=ShadowClone.All.Count-1;i>=0;i--)if(ShadowClone.All[i])Destroy(ShadowClone.All[i].gameObject);
  ShadowClone.All.Clear();
  foreach(var proj in FindObjectsByType<AnimeProjectile>(FindObjectsSortMode.None))if(proj)Destroy(proj.gameObject);
  foreach(var loot in FindObjectsByType<CombatLoot>(FindObjectsSortMode.None))if(loot)Destroy(loot.gameObject);
  foreach(var resp in FindObjectsByType<EnemyRespawnPoint>(FindObjectsSortMode.None))if(resp)Destroy(resp.gameObject);
  for(int h=0;h<squadBuffs.Length;h++)squadBuffs[h].Clear();
  LockedTarget=null;TouchMove=Vector2.zero;CancelFinisher();StopAllCoroutines();ClearEnemyEffects();
  foreach(var f in foes)if(f.go)Destroy(f.go);foes.Clear();
  if(player)Destroy(player);if(preview)Destroy(preview);numbers.Clear();nextWave=0;
 }
 public ExpansionStage Expansion=>layout?layout.expansion:null;
 public void Begin(){
  if(CampaignProgress.Loading||screen==Screen.Loading)return;
  if(PendingLevel!=LevelIndex){Travel(PendingLevel);return;}
  if(!HasRig(selected)){Notify("Choose an available hero.");return;}
  int firstPhase=BeginSession();Cleanup();
  RiftBlessings.ResetRun();
  player=new GameObject("Player");player.layer=9;player.transform.position=CheckpointPosition(firstPhase);
  SpawnActiveHeroModel();
  controller=player.AddComponent<CharacterController>();controller.height=1.8f;controller.center=Vector3.up*.9f;controller.radius=.28f;controller.stepOffset=.3f;controller.skinWidth=.035f;controller.slopeLimit=48;
  maxHp=120f+CombatRelics.BonusMaxHP;hp=maxHp;energy=100;
  for(int h=0;h<3;h++){squadMP[h]=100f;for(int s=0;s<4;s++)squadCooldown[h,s]=0f;}
  swapCooldown=swapBuffUntil=swapShieldUntil=nextFootstepAt=0f;
  if(CombatRelics.SwapShieldSeconds>0)swapShieldUntil=Time.time+CombatRelics.SwapShieldSeconds;
  kills=0;wave=firstPhase-1;combo=0;basicChain=0;yaw=0;pitch=8;velocity=Vector3.zero;vertical=0;airborne=false;lastGroundedAt=jumpBufferedUntil=float.NegativeInfinity;jumpedAt=landedUntil=0;attackAt=attackEnd=dashAt=dashEnd=invulnerable=0;Array.Clear(cooldown,0,4);
  if(layout)layout.RefreshSupplyVisual();
  Show(Screen.Play);UpdateCamera(true);
  if(Expansion){Expansion.BeginRun(this,firstPhase);RiftCrystal.SpawnArenaSet(this);ui?.Rebuild();return;}
  RiftCrystal.SpawnArenaSet(this);
  NextWave();
  var respawn=new GameObject("Optional roaming encounter");respawn.transform.position=spawn.position+new Vector3(4,0,30);respawn.AddComponent<EnemyRespawnPoint>().Initialize(this);
  Notify(firstPhase>1?"Đã tiếp tục từ điểm nghỉ. HP và MP được hồi đầy.":"Phím 1·2·3 đổi tướng Hợp Kích  ·  Đẩy lùi đợt xâm lăng!");
 }
 void SpawnActiveHeroModel(){
  var model=Instantiate(heroes[selected],player.transform);
  model.name="ActiveHeroModel";
  model.transform.localPosition=Vector3.zero;model.transform.localRotation=Quaternion.identity;
  foreach(var r in model.GetComponentsInChildren<Renderer>(true))if(!r.gameObject.activeSelf)Destroy(r.gameObject);
  AnimeStylizer.ApplyHero(model,selected,1.35f);
  foreach(var t in model.GetComponentsInChildren<Transform>(true))t.gameObject.layer=9;
  playerRenderers=model.GetComponentsInChildren<Renderer>();
  motion=model.AddComponent<RigMotion>();
  PrepareSkills();
 }
 public bool SwapHero(int targetIndex){
  if(!IsPlaying||!player||IsFinishing||targetIndex==selected||targetIndex<0||targetIndex>=heroes.Length||!HasRig(targetIndex)||swapCooldown>.01f)return false;
  squadMP[selected]=energy;
  for(int s=0;s<4;s++)squadCooldown[selected,s]=cooldown[s];
  squadBuffs[selected]=Buffs?Buffs.ExportTimers():new Dictionary<SkillMechanic,float>();
  SkillRuntime?.Interrupt(true);
  if(SkillRuntime)DestroyImmediate(SkillRuntime);
  if(Buffs)DestroyImmediate(Buffs);
  for(int i=player.transform.childCount-1;i>=0;i--)DestroyImmediate(player.transform.GetChild(i).gameObject);

  bool chain=CanChainAssist;
  selected=targetIndex;
  SpawnActiveHeroModel();
  Buffs?.ImportTimers(squadBuffs[selected]);
  energy=squadMP[selected];
  for(int s=0;s<4;s++){cooldownMax[s]=EffectiveSkillCooldown(s);cooldown[s]=squadCooldown[selected,s];}
  basicChain=0;attackAt=attackEnd=0;
  swapCooldown=(chain?.85f:1.85f)*(RiftBlessings.Has(1)?.65f:1f);
  GrantInvulnerability(.48f);
  if(CombatRelics.SwapShieldSeconds>0)swapShieldUntil=Time.time+CombatRelics.SwapShieldSeconds;
  if(RiftBlessings.Has(1))swapBuffUntil=Time.time+5f;

  Vector3 pos=player.transform.position;
  var assist=FindCombatTarget(7.5f);
  if(assist!=null&&assist.go){Vector3 dir=assist.go.transform.position-pos;dir.y=0;if(dir.sqrMagnitude>.04f)SoftAssistYaw(dir.normalized,.8f);}
  float mult=(chain?1.75f:1f)*(RiftBlessings.Has(1)?1.5f:1f);
  Color accent=HeroColor;
  CombatFX.Ring(pos,chain?2.1f:1.3f,accent,.42f);
  if(selected==0){
   PixelFX.SpawnFlipbook("wind-burst",pos+Vector3.up*.9f,accent,chain?2.3f:1.7f,.48f);
   CombatHit.Area(this,pos+Vector3.up*.9f,3.2f,26f*mult,4.2f,.28f);
  }else if(selected==1){
   PixelFX.SpawnFlipbook("chain-lightning",pos+Vector3.up*.95f,accent,chain?2.3f:1.7f,.48f);
   CombatHit.Area(this,pos+Vector3.up*.9f,3.2f,30f*mult,3.4f,.34f);
  }else{
   PixelFX.SpawnFlipbook("plasma-explosion",pos+Vector3.up*.9f,accent,chain?2.4f:1.8f,.50f);
   CombatHit.Area(this,pos+Vector3.up*.9f,3.4f,28f*mult,4.8f,.32f);
  }
  Chime(.65f,CombatAudio.Get("HeroSwap"));
  if(chain){
   CombatSound(selected==0?"Combo3_Wind":selected==1?"Combo3_Lightning":"Combo3_Blast",.52f);
   TriggerPerfectDodgeWindow(0);
   TriggerMicroHitstop(.05f);
   CombatShake(.14f);
   Notify("⚡ HỢP KÍCH XUẤT TRẬN · "+names[selected].ToUpperInvariant()+"!");
  }else{
   CombatShake(.07f);
  }
  ui?.Rebuild();
  return true;
 }

 public void NextWave(){wave++;SaveCheckpoint(wave);if(wave<3){for(int i=0;i<(wave==1?3+LevelIndex:4+LevelIndex);i++)SpawnEnemy(WavePosition(i),false,i);}else{SpawnEnemy(layout?layout.bossPosition:new Vector3(0,.12f,53),true,0);Notify(BossName+"  /  Quan sát vòng cảnh báo, né đúng nhịp hoặc Hợp Kích (1·2·3)!");}ui?.Rebuild();}
 public void SpawnEnemy(Vector3 pos,bool boss,int index){var prefab=boss?(layout&&layout.bossPrefab?layout.bossPrefab:cerberus):(layout&&layout.mobs!=null&&layout.mobs.Length>0?layout.mobs[index%layout.mobs.Length]:(wave==2&&enemyTypes!=null&&enemyTypes.Length>0?enemyTypes[index%enemyTypes.Length]:dog));if(!boss)prefab=EnemyRoster.Prefab(this,prefab,index);var go=Instantiate(prefab,pos,Quaternion.Euler(0,180,0));go.SetActive(true);go.name=boss?BossName:"Invader";if(boss&&layout&&layout.spiderBoss)foreach(Transform child in go.transform){child.localScale*=1.7f;child.localPosition*=1.7f;}foreach(var t in go.GetComponentsInChildren<Transform>(true))t.gameObject.layer=10;var cc=go.AddComponent<CharacterController>();cc.height=boss?3:1.5f;cc.center=Vector3.up*(boss?1.5f:.75f);cc.radius=boss?1.1f:.48f;cc.stepOffset=.25f;var bm=go.AddComponent<BeastMotion>();bm.boss=boss&&!(layout&&layout.spiderBoss);var skin=go.GetComponent<EnemySkin>();var f=new Foe{go=go,controller=cc,anim=bm,skin=skin,boss=boss,hp=boss?(layout?layout.BossHealth:850):(layout?layout.MobHealth:90),max=boss?(layout?layout.BossHealth:850):(layout?layout.MobHealth:90),staggerMax=boss?100f:45f,next=Time.time+1.5f,renderers=go.GetComponentsInChildren<Renderer>()};if(skin){f.hp*=skin.healthScale;f.max=f.hp;go.name=skin.displayName;}EnemyRoster.Configure(this,f,index);foes.Add(f);EnterEnemy(f);}
 bool Pressed(Key k)=>Keyboard.current!=null&&Keyboard.current[k].wasPressedThisFrame;bool Held(Key k)=>Keyboard.current!=null&&Keyboard.current[k].isPressed;
 public void OpenBlessings(){if(IsPlaying&&RiftBlessings.PendingCount>0)Show(Screen.Blessings);}

 void Update(){
  if(preview){transition=Mathf.Min(1,transition+Time.unscaledDeltaTime*3);preview.transform.rotation=Quaternion.Euler(0,previewYaw,0);}
  hitFlash=Mathf.MoveTowards(hitFlash,0,Time.unscaledDeltaTime*3);numbers.RemoveAll(n=>n.expires<Time.time);
  var pad=Gamepad.current;
  if(screen==Screen.Blessings){
   if(Pressed(Key.Digit1))SelectBlessingCard(0);
   else if(Pressed(Key.Digit2))SelectBlessingCard(1);
   else if(Pressed(Key.Digit3))SelectBlessingCard(2);
   else if(Pressed(Key.Escape)||(pad!=null&&pad.buttonEast.wasPressedThisFrame))Show(Screen.Play);
   SyncPointer();return;
  }
  if(Pressed(Key.H)&&(screen==Screen.Play||screen==Screen.Menu||screen==Screen.Pause)){OpenHelp();return;}
  if(Pressed(Key.Escape)||(pad!=null&&pad.startButton.wasPressedThisFrame)){if(screen==Screen.Skills||screen==Screen.Inventory||screen==Screen.Shop){ClosePrep();return;}if(screen==Screen.Win||screen==Screen.Lost){ReturnToMainMenu();return;}if(screen==Screen.Help){CloseHelp();return;}if(screen==Screen.Play){Show(Screen.Pause);return;}if(screen==Screen.Pause){Show(Screen.Play);return;}}
  if(Pressed(Key.I)&&screen==Screen.Inventory){ClosePrep();return;}
  if(Pressed(Key.K)&&screen==Screen.Skills){ClosePrep();return;}
  if(IsFinishing){if(Pressed(Key.Escape)||Pressed(Key.Space)||(pad!=null&&pad.buttonSouth.wasPressedThisFrame))SkipFinisher();if(IsFinishing)TickBossFinisher();SyncPointer();return;}
  SyncPointer();if(screen!=Screen.Play||!player||Time.unscaledTime<HitstopUntil)return;
  float dt=Time.deltaTime;RunSeconds+=dt;TickFlaskTimer(dt);
  if(swapCooldown>0)swapCooldown=Mathf.Max(0,swapCooldown-dt);
  energy=Mathf.Min(100,energy+dt*HeroEnergyRegen);
  squadMP[selected]=energy;
  if(selected==0&&!testing&&hp>0&&hp<maxHp)hp=Mathf.Min(maxHp,hp+dt*1.2f);
  for(int i=0;i<4;i++){cooldown[i]=Mathf.Max(0,cooldown[i]-dt);squadCooldown[selected,i]=cooldown[i];}
  float benchRegen=5.8f*RiftBlessings.MpRegenMult+CombatRelics.BonusMpRegen*.65f;
  for(int h=0;h<3;h++)if(h!=selected){
   squadMP[h]=Mathf.Min(100f,squadMP[h]+dt*benchRegen);
   for(int s=0;s<4;s++)squadCooldown[h,s]=Mathf.Max(0f,squadCooldown[h,s]-dt);
  }
  if(combo>0&&Time.time>comboUntil){combo=0;basicChain=0;}

  if(Pressed(Key.B)||(pad!=null&&pad.selectButton.wasPressedThisFrame)){if(RiftBlessings.PendingCount>0){OpenBlessings();return;}}
  if(Pressed(Key.Digit1)){SwapHero(0);if(!IsPlaying)return;}
  else if(Pressed(Key.Digit2)){SwapHero(1);if(!IsPlaying)return;}
  else if(Pressed(Key.Digit3)){SwapHero(2);if(!IsPlaying)return;}
  else if(pad!=null&&pad.dpad.left.wasPressedThisFrame){SwapHero((selected+2)%3);if(!IsPlaying)return;}
  else if(pad!=null&&pad.dpad.right.wasPressedThisFrame){SwapHero((selected+1)%3);if(!IsPlaying)return;}

  var move=new Vector2((Held(Key.D)?1:0)-(Held(Key.A)?1:0),(Held(Key.W)?1:0)-(Held(Key.S)?1:0));
  if(pad!=null&&move.sqrMagnitude<.01f){var stick=pad.leftStick.ReadValue();if(stick.sqrMagnitude>.04f)move=stick;}
  move=Vector2.ClampMagnitude(move,1);
  if(pointerCaptured&&Mouse.current!=null){if(!skipLookFrame)ApplyLook(Mouse.current.delta.ReadValue());skipLookFrame=false;}
  if(pad!=null){var rstick=pad.rightStick.ReadValue();if(rstick.sqrMagnitude>.04f){yaw+=rstick.x*dt*155f;pitch=Mathf.Clamp(pitch-rstick.y*dt*95f,-12,28);}}
  if(Held(Key.LeftArrow))yaw-=dt*80;if(Held(Key.RightArrow))yaw+=dt*80;
  if(Pressed(Key.Tab)||(pad!=null&&pad.rightStickButton.wasPressedThisFrame))ToggleTargetLock();
  if(Pressed(Key.I)){OpenInventory();return;}if(Pressed(Key.K)){OpenSkills();return;}
  if(Pressed(Key.C)||(pad!=null&&pad.dpad.up.wasPressedThisFrame))QuickDrinkFlask();
  if(pad!=null&&pad.dpad.down.wasPressedThisFrame){if(Expansion)Expansion.TryInteract();else if(layout)layout.TryOpenSupply(this);}
  if(Pressed(Key.Space)||(pad!=null&&pad.buttonSouth.wasPressedThisFrame))Jump();
  if(movementProvider!=null)move=movementProvider();if(TouchPresentation.Enabled)move=TouchMove;UpdateTargetLock(dt);
  bool sprint=Held(Key.LeftShift)||Held(Key.RightShift)||(pad!=null&&pad.leftStickButton.isPressed);
  if(SkillRuntime)SkillRuntime.LastMoveInput=move;
  Move(move,dt,sprint);
  if(Pressed(Key.LeftShift)||Pressed(Key.RightShift)||(pad!=null&&(pad.buttonEast.wasPressedThisFrame||pad.rightTrigger.wasPressedThisFrame)))Dodge();
  if(Pressed(Key.J)||(pointerCaptured&&Mouse.current!=null&&Mouse.current.leftButton.wasPressedThisFrame)||(pad!=null&&pad.buttonWest.wasPressedThisFrame))Attack();
  if(Pressed(Key.Q)||(pad!=null&&pad.leftShoulder.wasPressedThisFrame))TryOrBufferSkill(0);
  if(Pressed(Key.E)||(pad!=null&&pad.rightShoulder.wasPressedThisFrame))TryOrBufferSkill(1);
  if(Pressed(Key.R)||(pad!=null&&pad.buttonNorth.wasPressedThisFrame))TryOrBufferSkill(2);
  if(Pressed(Key.F)||(pad!=null&&pad.leftTrigger.wasPressedThisFrame))TryOrBufferSkill(3);
  if(bufferedSkill>=0){
   if(Time.time>bufferedSkillUntil)bufferedSkill=-1;
   else if(SkillRuntime&&SkillRuntime.CanCancel&&UseSkill(bufferedSkill))bufferedSkill=-1;
  }
  if(!IsPlaying)return;
  if(layout)layout.TickSupply(this);
  if(motion){
   motion.SetCombatMoveState(airborne?0f:velocity.magnitude,sprint);
   if(SkillRuntime&&SkillRuntime.Busy){}
   else if(Time.time<attackEnd){if(velocity.magnitude>.45f)motion.Locomotion(velocity.magnitude,sprint);}
   else if(airborne){motion.Play(Time.time-jumpedAt<.16f?"Jump_Start":"Jump_Loop",Time.time-jumpedAt<.16f?3.5f:1);}
   else if(Time.time<landedUntil){}
   else if(velocity.magnitude>.4f){motion.Locomotion(velocity.magnitude,sprint);}
   else motion.Play("Idle_Loop");
  }
  for(int i=0;i<foes.Count;i++)TickEnemy(foes[i],dt);if(!IsPlaying)return;foes.RemoveAll(f=>f.dead||!f.go);if(Expansion){Expansion.TickRun();return;}
  if(!HasRequiredEnemies()&&nextWave==0){
   CampaignProgress.RecordWave(LevelIndex,wave);
   if(wave>=3){CompleteChapter();}
   else{
    nextWave=wave+1;SaveCheckpoint(nextWave);nextWaveAt=Time.time+2.5f;hp=Mathf.Min(maxHp,hp+20);
    RiftBlessings.GrantCharge(this);
    if(RiftBlessings.PendingCount==0)Notify(wave==1?"Một bước tiến gần bình minh. Đi tiếp theo đường chính.":BossObjective);
   }
  }
  if(nextWave!=0&&Time.time>=nextWaveAt&&(nextWave!=3||player.transform.position.z>(layout?layout.bossGate:38))){nextWave=0;NextWave();}
 }
 public void SelectBlessingCard(int slot){
  if(RiftBlessings.Choose(this,slot)){
   Show(RiftBlessings.PendingCount>0?Screen.Blessings:Screen.Play);
  }
 }
 public void TryOrBufferSkill(int slot){
  if(UseSkill(slot)){bufferedSkill=-1;return;}
  if(SkillRuntime&&SkillRuntime.Busy&&cooldown[slot]<=.05f&&energy>=EffectiveSkillMp(slot)){
   bufferedSkill=slot;bufferedSkillUntil=Time.time+.26f;
  }
 }
 public void Move(Vector2 input,float dt,bool sprint=false){
  if(!controller)return;
  if(!sprint)sprint=Held(Key.LeftShift)||Held(Key.RightShift);
  float actionMoveScale=SkillRuntime&&SkillRuntime.Busy?SkillRuntime.MoveScale:1f;
  var dir=Quaternion.Euler(0,yaw,0)*new Vector3(input.x,0,input.y);
  velocity=Vector3.MoveTowards(velocity,dir*(sprint&&actionMoveScale>.9f?6.2f:WalkSpeed)*SpeedMultiplier*actionMoveScale,dt*26);
  player.transform.rotation=Quaternion.Slerp(player.transform.rotation,Quaternion.Euler(0,yaw,0),1-Mathf.Exp(-20*dt));
  if(controller.isGrounded&&vertical<=0){
   lastGroundedAt=Time.time;vertical=-2;
   if(airborne&&Time.time-jumpedAt>.1f){
    airborne=false;landedUntil=Time.time+.16f;motion?.Play("Jump_Land",3);
    CombatFX.Ring(player.transform.position,.62f,new Color(.75f,.82f,.95f,.45f),.24f);
    Chime(.18f,CombatAudio.Get("Footstep"));
   }
   if(!airborne&&velocity.magnitude>3.2f&&Time.time>=nextFootstepAt){
    nextFootstepAt=Time.time+(sprint?.24f:.34f);
    SkillVFX.Sparks(player.transform.position+Vector3.up*.06f,new Color(.78f,.82f,.92f,.4f),2,1.1f);
    if(!CampaignProgress.TestMode)Chime(sprint?.14f:.09f,CombatAudio.Get("Footstep"));
   }
  }
  TryJump();vertical=Mathf.Max(-20,vertical-Gravity*dt);
  var movement=Time.time<dashEnd?dashDirection*17:velocity;
  var collision=controller.Move((movement+Vector3.up*vertical)*dt);
  if((collision&CollisionFlags.Above)!=0&&vertical>0)vertical=0;
  var pos=player.transform.position;
  if(pos.y< -3){controller.enabled=false;player.transform.position=CheckpointPosition(activeCheckpoint);controller.enabled=true;vertical=0;airborne=false;jumpBufferedUntil=lastGroundedAt=float.NegativeInfinity;}
  pos=player.transform.position;var limits=layout?layout.limits:new Vector4(-6.4f,6.4f,-6,63);pos.x=Mathf.Clamp(pos.x,limits.x,limits.y);pos.z=Mathf.Clamp(pos.z,limits.z,limits.w);
  if(pos!=player.transform.position){controller.enabled=false;player.transform.position=pos;controller.enabled=true;}
 }
 public bool Jump(){
  if(screen!=Screen.Play||!controller||(SkillRuntime&&SkillRuntime.Busy&&!SkillRuntime.CanMoveJump))return false;
  if(SkillRuntime&&SkillRuntime.Busy)SkillRuntime.Cancel();
  jumpBufferedUntil=Time.time+.12f;
  if(controller.isGrounded&&vertical<=0)lastGroundedAt=Time.time;
  return TryJump();
 }
 bool TryJump(){
  if(airborne||Time.time>jumpBufferedUntil||Time.time-lastGroundedAt>.1f)return false;
  jumpBufferedUntil=lastGroundedAt=float.NegativeInfinity;
  vertical=Mathf.Sqrt(2*Gravity*jumpHeight);airborne=true;jumpedAt=Time.time;
  motion?.Play("Jump_Start",3.5f);Chime(.4f,CombatAudio.Get("Jump"));return true;
 }
 public void ApplyLook(Vector2 delta){if(!pointerCaptured&&!TouchPresentation.Enabled)return;yaw+=delta.x*mouseSensitivity;pitch=Mathf.Clamp(pitch-delta.y*mouseSensitivity*.75f,-12,28);}
 public void SoftAssistYaw(Vector3 direction,float blend){direction.y=0;if(direction.sqrMagnitude<.001f||!player)return;float targetYaw=Quaternion.LookRotation(direction.normalized).eulerAngles.y;yaw=Mathf.LerpAngle(yaw,targetYaw,Mathf.Clamp01(blend));player.transform.rotation=Quaternion.Euler(0,yaw,0);}
 void SyncPointer(){
  bool capture=!TouchPresentation.Enabled&&screen==Screen.Play&&windowFocused&&!AltHeld&&!StandaloneSmoke.Active;
  if(capture!=pointerCaptured){pointerCaptured=capture;skipLookFrame=true;}
  var mode=capture?CursorLockMode.Locked:CursorLockMode.None;
  if(Cursor.lockState!=mode)Cursor.lockState=mode;
  Cursor.visible=!capture;
 }
 void OnApplicationFocus(bool focused){windowFocused=focused;skipLookFrame=true;if(!focused&&!Application.isBatchMode&&IsPlaying)Show(Screen.Pause);SyncPointer();}
 void OnDisable(){pointerCaptured=false;Cursor.lockState=CursorLockMode.None;Cursor.visible=true;}
 bool CheckPerfectDodgeWindow(){
  if(!player)return false;
  Vector3 p=player.transform.position;
  float win=.30f+CombatRelics.PerfectWindowBonus;
  foreach(var f in foes){
   if(f.dead||!f.go||!f.attacking)continue;
   float dist=Vector3.Distance(p,f.go.transform.position);
   float threatRange=f.boss?(f.pattern==0?6.2f:13.5f):(f.skin?f.skin.attackReach+2.4f:4.6f);
   if(dist>threatRange)continue;
   if(!f.resolved&&(f.windup-Time.time)<=win&&(f.windup-Time.time)>=-.05f)return true;
   if(f.resolved&&!f.didHit&&Time.time<f.activeUntil&&dist<(f.boss?6.5f:3.9f))return true;
  }
  return EnemyVenomShot.AnyNear(p+Vector3.up*.85f,3.2f+CombatRelics.PerfectWindowBonus*4f);
 }
 public void Dodge(){
  if(!IsPlaying||!player||Time.time<dashAt||energy<15||SkillRuntime&&!SkillRuntime.CanCancel)return;
  SkillRuntime?.Cancel();
  bool perfect=CheckPerfectDodgeWindow();
  dashAt=Time.time+(perfect?.58f:.8f);dashEnd=Time.time+.24f;
  invulnerable=Time.time+(perfect?.68f:.4f);
  if(perfect){
   energy=Mathf.Min(100f,energy+8f+(RiftBlessings.Has(0)?12f*RiftBlessings.Stacks(0):0f));
   TriggerPerfectDodgeWindow(2.5f);
   CombatFX.Ring(player.transform.position,1.45f,new Color(.35f,.96f,1f),.48f);
   PixelFX.SpawnFlipbook("spark",player.transform.position+Vector3.up*.95f,new Color(.35f,.96f,1f),1.85f,.42f);
   Chime(.65f,CombatAudio.Get("PerfectDodge"));
   if(RiftBlessings.Has(0)){
    var nearFoe=FindCombatTarget(11f);
    if(nearFoe!=null&&nearFoe.go){
     Vector3 hitPos=CombatHit.Center(nearFoe);
     PixelFX.SpawnFlipbook("lightning-strike",hitPos,new Color(.35f,.95f,1f),2.0f,.45f);
     ApplyCombatHit(nearFoe,48f*RiftBlessings.Stacks(0),2.5f,.3f);
    }
   }
   TriggerMicroHitstop(.045f);
   Notify("⚡ NÉ HOÀN HẢO! Nhấn [J] Phản Kích hoặc [1·2·3] Hợp Kích!");
  }else{
   energy-=15;
   CombatFX.Ring(player.transform.position,.8f,HeroColor,.35f);
   Chime(.5f,CombatAudio.Get("Dash"));
  }
  dashDirection=velocity.magnitude>.1f?velocity.normalized:player.transform.forward;
  motion?.Play("Roll",4);attackEnd=Time.time+.22f;
 }
 public void Attack(){if(!IsPlaying||!player||!SkillRuntime)return;if(SkillRuntime.Busy&&(SkillRuntime.ActionIsBasic||!SkillRuntime.CanCancel)){SkillRuntime.BufferBasic();return;}if(!SkillRuntime.Busy&&Time.time<attackAt)return;if(Time.time>comboUntil){combo=0;basicChain=0;}int step=(basicChain%3)+1;if(!SkillRuntime.Basic(step))return;basicChain=step;comboUntil=Time.time+2.5f;attackAt=Time.time+.38f/AttackSpeed;attackEnd=Time.time+.48f/AttackSpeed;}
 public void Strike(float range,float damage,bool skill){if(!player)return;foreach(var f in foes){if(f.dead||!f.go)continue;var d=f.go.transform.position-player.transform.position;if(d.magnitude<range&&(skill||Vector3.Dot(player.transform.forward,d.normalized)>-.1f))Damage(f,damage);}}
 void Damage(Foe f,float amount){
  if(f.dead||!f.go||IsFinishing)return;
  bool broken=f.boss&&Time.time<f.brokenUntil;
  if(broken&&amount<5000f)amount*=RiftBlessings.BrokenDamageMult;
  f.hp-=amount;f.revealUntil=Time.time+5;if(!f.boss){CancelEnemyAttack(f);f.recoverUntil=Time.time+.4f;}
  f.stagger=Time.time+(f.boss?.12f:.4f);f.flash=Time.time+.16f;
  SkillVFX.Sparks(f.go.transform.position+Vector3.up,HeroColor,12,4);
  Chime(amount>50?.32f:.25f,CombatAudio.Get(amount>50?"HeavyImpact":"Impact"));
  numbers.Add(new DamageNumber{pos=f.go.transform.position+Vector3.up*(f.boss?3:1.8f),text=amount.ToString("0"),color=broken?new Color(.35f,.96f,1f):amount>50?new Color(1,.8f,.35f):Color.white,expires=Time.time+1});
  CombatShake(.06f);
  if(f.hp<=0){
   f.dead=true;f.brain=EnemyBrainState.Dead;CancelEnemyAttack(f);kills++;RunDefeated++;CombatLoot.Drop(this,f.go.transform.position,f.boss);f.controller.enabled=false;energy=Mathf.Min(100,energy+9);
   if(RiftBlessings.Has(2)&&hp>0)hp=Mathf.Min(maxHp,hp+8f*RiftBlessings.Stacks(2));
   if(f.boss&&IsPlaying){BeginBossFinisher(f);}else{SkillVFX.Smoke(f.go.transform.position+Vector3.up*.7f,FoeColor(f));Chime(.3f,EnemySound.Roar(LevelIndex));AnimateFoe(f,"deathNormal","death");Destroy(f.go,2.8f);}
  }else{
   CheckBossPhaseAndBreak(f);
   if(!f.boss||!f.attacking)AnimateFoe(f,"getHitNormal","hit");
  }
 }
 public void Hurt(float amount){
  if(!IsPlaying||!player||Time.time<invulnerable||testing)return;
  SkillRuntime?.Interrupt();
  float shieldMult=Time.time<swapShieldUntil?.85f:1f;
  amount*=CombatInventory.Defense*(Buffs?Buffs.Defense:1)*RiftBlessings.DefenseMult*shieldMult;
  float before=hp;hp=Mathf.Max(0,hp-amount);
  RecordDamageTaken(before-hp);
  hitFlash=.4f;CombatShake(.16f);Chime(.6f,CombatAudio.Get("Hurt"));motion?.Play("Hit_Chest",1.5f);attackEnd=Time.time+.23f;invulnerable=Time.time+.35f;
  if(hp>0&&RiftBlessings.Has(7)){
   CombatFX.Ring(player.transform.position,2.8f,new Color(.68f,.48f,1f),.4f);
   foreach(var f in foes)if(!f.dead&&f.go&&!f.boss&&Vector3.Distance(f.go.transform.position,player.transform.position)<3.6f){
    Vector3 push=(f.go.transform.position-player.transform.position);push.y=0;
    f.knockVelocity+=push.normalized*5.5f;f.stagger=Mathf.Max(f.stagger,Time.time+.35f);
   }
  }
  if(hp<=0){motion?.Play("Death01");Show(Screen.Lost);}
 }
 void LateUpdate(){if(IsFinishing)FinisherCamera();else if(screen==Screen.Play&&player)UpdateCamera(false);}
 public void UpdateCamera(bool snap){if(!player)return;var target=player.transform.position+Vector3.up*1.35f;var offset=Quaternion.Euler(pitch,yaw,0)*new Vector3(.5f,.3f,-4.3f);var desired=target+offset;if(Physics.SphereCast(target,.2f,offset.normalized,out var hit,offset.magnitude,1<<0,QueryTriggerInteraction.Ignore))desired=target+offset.normalized*Mathf.Max(.02f,hit.distance-.03f);view.transform.position=snap?desired:Vector3.Lerp(view.transform.position,desired,1-Mathf.Exp(-14*Time.deltaTime));
 var cameraOffset=view.transform.position-target;if(cameraOffset.sqrMagnitude>.0001f&&Physics.SphereCast(target,.18f,cameraOffset.normalized,out var cameraWall,cameraOffset.magnitude,1<<0,QueryTriggerInteraction.Ignore))view.transform.position=target+cameraOffset.normalized*Mathf.Max(.02f,cameraWall.distance-.03f);
 view.transform.LookAt(CombatCameraFocus(target+Quaternion.Euler(0,yaw,0)*Vector3.forward*1.7f));
 float targetFov=Time.time<dashEnd?67f:(Time.time<PerfectCounterUntil?61f:58f);
 view.fieldOfView=Mathf.Lerp(view.fieldOfView,targetFov,Time.deltaTime*8);
 if(!GamePreferences.CameraShake)shake=0;
 if(shake>0){view.transform.position+=UnityEngine.Random.insideUnitSphere*shake;shake=Mathf.MoveTowards(shake,0,Time.deltaTime*.6f);}
 if(playerRenderers!=null){bool showSelf=Vector3.Distance(view.transform.position,target)>=.62f;for(int i=0;i<playerRenderers.Length;i++)if(playerRenderers[i]&&playerRenderers[i].name!="Kusanagi / hand-mounted blade")playerRenderers[i].enabled=showSelf;}}
 public bool RequiredEnemiesAlive()=>HasRequiredEnemies();
 public void ExpansionCheckpoint(int phase)=>SaveCheckpoint(phase);
 public void Notify(string text){notice=text;noticeUntil=Time.time+4;}
 void SetupAudio(){
  sfxPool=new AudioSource[4];
  for(int i=0;i<sfxPool.Length;i++){
   var src=gameObject.AddComponent<AudioSource>();
   src.playOnAwake=false;src.volume=GamePreferences.Effects;
   sfxPool[i]=src;
  }
  audioSource=sfxPool[0];
  windupSource=gameObject.AddComponent<AudioSource>();
  windupSource.playOnAwake=false;windupSource.volume=GamePreferences.Effects;
  gameObject.AddComponent<DungeonSoundscape>();
 }
 void Chime(float volume,AudioClip clip,float pitch=1f,float jitter=.04f){
  if(!clip||sfxPool==null||sfxPool.Length==0)return;
  float now=Time.unscaledTime;
  if(lastClipTime.TryGetValue(clip,out float prev)){
   float gap=now-prev;
   if(gap<.028f)return;
   if(gap<.075f)volume*=.52f;
  }
  lastClipTime[clip]=now;
  var src=sfxPool[sfxCursor++%sfxPool.Length];
  if(!src)return;
  src.volume=GamePreferences.Effects;
  src.pitch=Mathf.Clamp(pitch+(jitter>0f?UnityEngine.Random.Range(-jitter,jitter):0f),.65f,1.65f);
  src.PlayOneShot(clip,volume);
 }
 public void PlayWindupSound(string sound,float volume=.55f){
  if(!windupSource||string.IsNullOrEmpty(sound))return;
  var clip=CombatAudio.Get(sound);if(!clip)return;
  windupSource.Stop();
  windupSource.volume=GamePreferences.Effects*volume;
  windupSource.pitch=UnityEngine.Random.Range(.97f,1.03f);
  windupSource.clip=clip;
  windupSource.Play();
 }
 public void StopWindupSound(){if(windupSource&&windupSource.isPlaying)windupSource.Stop();}
 public void TogglePause(){if(screen==Screen.Play)Show(Screen.Pause);else if(screen==Screen.Pause)Show(Screen.Play);}
 void OnDestroy(){CancelFinisher();RiftCrystal.ClearAll();Time.timeScale=1;if(ui&&ui.gameObject!=gameObject)Destroy(ui.gameObject);if(previewCamera)Destroy(previewCamera.gameObject);if(previewTexture){previewTexture.Release();Destroy(previewTexture);}if(fallbackProfile)Destroy(fallbackProfile);}
}
}
