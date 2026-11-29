using UnityEngine;
namespace AnimeDungeon {
// Original synthesized ambience and percussion for all 7 realms; no external audio dependency.
public class DungeonSoundscape:MonoBehaviour {
 DungeonGame game;AudioSource ambience,battle;static AudioClip battleTrack,bossTrack;static readonly AudioClip[] rooms=new AudioClip[7];
 void Awake(){
  game=GetComponent<DungeonGame>();
  ambience=gameObject.AddComponent<AudioSource>();ambience.loop=true;
  int level=Mathf.Clamp(game.LevelIndex,0,6);
  ambience.clip=rooms[level]?rooms[level]:rooms[level]=Room(level);
  ambience.volume=0;ambience.Play();
  battle=gameObject.AddComponent<AudioSource>();battle.loop=true;
  battle.clip=battleTrack?battleTrack:battleTrack=Score(false);
  battle.volume=0;battle.Play();
 }
 void Update(){
  bool session=game.CombatSession;float duck=game.SimulationPaused?.35f:1;
  bool isBoss=game.wave>=3;
  var wantedClip=isBoss?(bossTrack?bossTrack:bossTrack=Score(true)):(battleTrack?battleTrack:battleTrack=Score(false));
  if(battle.clip!=wantedClip){float timePos=battle.time%wantedClip.length;battle.clip=wantedClip;battle.time=timePos;battle.Play();}
  ambience.volume=Mathf.MoveTowards(ambience.volume,GamePreferences.Effects*(session?.14f:0),Time.unscaledDeltaTime*.3f);
  battle.volume=Mathf.MoveTowards(battle.volume,GamePreferences.Music*(session?(isBoss?.50f:.33f)*duck:0),Time.unscaledDeltaTime*.3f);
  battle.pitch=Mathf.Lerp(battle.pitch,isBoss?1.04f:1f,Time.unscaledDeltaTime*2f);
 }
 static AudioClip Room(int level){
  if(level==0)return CombatFX.Ambience();
  const int rate=22050;var samples=new float[rate*10];var random=new System.Random(81+level*17);float wind=0;
  for(int i=0;i<samples.Length;i++){
   float t=i/(float)rate,u=i/(float)samples.Length;
   float smoothRate=level==5?.028f:level==3?.018f:level==6?.006f:.012f;
   wind=Mathf.Lerp(wind,(float)random.NextDouble()*2-1,smoothRate);
   float tone=0;
   if(level==1)tone=Mathf.Sin(t*2*Mathf.PI*38)*.018f; // Urban hollow drone
   else if(level==2)tone=Mathf.Sin(t*2*Mathf.PI*55)*.045f+Mathf.Sin(t*2*Mathf.PI*82.5f)*.025f; // Reactor hum
   else if(level==3)tone=Mathf.Sin(t*2*Mathf.PI*293.66f)*.014f*Mathf.Max(0,Mathf.Sin(t*.8f)); // Mountain bamboo breeze
   else if(level==4)tone=Mathf.Sin(t*2*Mathf.PI*65.4f)*.032f*(.6f+.4f*Mathf.Sin(t*1.2f)); // Citadel war drone
   else if(level==5)tone=Mathf.Sin(t*2*Mathf.PI*1174.6f)*.008f*Mathf.Max(0,Mathf.Sin(t*2.3f)); // Winter ice shimmer
   else tone=Mathf.Sin(t*2*Mathf.PI*41.2f)*.048f+Mathf.Sin(t*2*Mathf.PI*61.7f)*.022f; // Sealed dungeon abyssal sub
   float gust=level==5?(.65f+.35f*Mathf.Sin(t*1.7f)):1f;
   samples[i]=(wind*(level==6?.18f:.30f)*gust+tone)*Mathf.Sin(u*Mathf.PI);
  }
  return Clip("Realm ambience "+level,samples,rate);
 }
 static AudioClip Score(bool boss){
  const int rate=22050;float beat=boss?.4f:.5f;
  var samples=new float[Mathf.RoundToInt(rate*beat*32)];
  int[][] chord=boss
   ?new[]{new[]{50,57,62,68},new[]{49,56,61,67},new[]{46,53,58,65},new[]{45,52,57,64}}
   :new[]{new[]{50,57,62,65},new[]{46,53,58,62},new[]{48,55,60,64},new[]{45,52,57,61}};
  var random=new System.Random(boss?777:420);float noise=0;
  for(int i=0;i<samples.Length;i++){
   float t=i/(float)rate,b=t%beat;int n=Mathf.FloorToInt(t/beat);float v=0;
   var notes=chord[(n/8)%4];float step=beat*.5f,pluck=t%step;
   float frequency=440*Mathf.Pow(2,(notes[Mathf.FloorToInt(t/step)%4]-69)/12f);
   v+=Mathf.Sin(2*Mathf.PI*frequency*pluck)*(boss?.12f:.10f)*Mathf.Exp(-pluck*(boss?16:13));
   if(boss)v+=Mathf.Sin(2*Mathf.PI*frequency*2*pluck)*.045f*Mathf.Exp(-pluck*22);
   float bass=440*Mathf.Pow(2,(notes[0]-12-69)/12f);
   v+=Mathf.Sin(2*Mathf.PI*bass*t)*(boss?.085f:.06f);
   noise=Mathf.Lerp(noise,(float)random.NextDouble()*2-1,.25f);
   float drum=Mathf.Sin(2*Mathf.PI*(66*b-62*b*b))*(boss?.26f:.22f)*Mathf.Exp(-b*22);
   v+=(boss||n%2==0)?drum:noise*.12f*Mathf.Exp(-b*32);
   if(boss&&n%2==1)v+=noise*.14f*Mathf.Exp(-b*28);
   float hat=t%step;v+=noise*.04f*Mathf.Exp(-hat*90);
   samples[i]=Mathf.Clamp(v,-.55f,.55f);
  }
  return Clip(boss?"Huyen Vuc / boss ostinato":"Huyen Vuc / battle ostinato",samples,rate);
 }
 static AudioClip Clip(string title,float[] data,int rate){var clip=AudioClip.Create(title,data.Length,1,rate,false);clip.SetData(data,0);return clip;}
}
}
