using UnityEngine;
namespace AnimeDungeon {
public class MenuAudio:MonoBehaviour {
 static MenuAudio current;AudioSource music,effects;DungeonGame game;float mix;
 void Awake(){current=this;game=GetComponent<DungeonGame>();effects=gameObject.AddComponent<AudioSource>();effects.playOnAwake=false;music=gameObject.AddComponent<AudioSource>();music.playOnAwake=false;music.loop=true;music.clip=Resources.Load<AudioClip>("UIAudio/FantasyTheme");music.volume=0;if(music.clip)music.Play();}
 void Update(){bool audible=game&&(game.screen==DungeonGame.Screen.Menu||game.screen==DungeonGame.Screen.Chapters||game.screen==DungeonGame.Screen.Select||game.screen==DungeonGame.Screen.Settings&&!game.CombatSession||game.screen==DungeonGame.Screen.Help&&!game.CombatSession);mix=Mathf.MoveTowards(mix,audible?1:0,Time.unscaledDeltaTime*.8f);music.volume=mix*GamePreferences.Music*.5f;effects.volume=GamePreferences.Effects*.65f;}
 public static void Play(string name){if(!current)return;var clip=Resources.Load<AudioClip>("UIAudio/"+name);if(clip)current.effects.PlayOneShot(clip,name=="Hover"?.35f:.65f);}
 void OnDestroy(){if(current==this)current=null;}
}
}
