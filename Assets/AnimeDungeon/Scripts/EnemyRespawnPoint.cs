using UnityEngine;
namespace AnimeDungeon {
// Optional encounters respawn without blocking story wave completion.
public class EnemyRespawnPoint:MonoBehaviour {
 public DungeonGame game;public float delay=40;DungeonGame.Foe occupant;float next;int chapter;GameObject actor;
 public void Initialize(DungeonGame owner){game=owner;actor=owner.player;chapter=owner.LevelIndex;next=Time.time+5;}
 void Update(){if(!game||!game.CombatSession||game.LevelIndex!=chapter||game.player!=actor){Destroy(gameObject);return;}if(!game.IsPlaying||game.wave>=3)return;
  if(occupant!=null&&!occupant.dead&&occupant.go)return;
  if(occupant!=null){occupant=null;next=Time.time+delay;}if(Time.time<next||Vector3.Distance(game.player.transform.position,transform.position)<5)return;
  game.SpawnEnemy(transform.position,false,7);occupant=game.foes[game.foes.Count-1];occupant.optional=true;next=Time.time+delay;
 }
}
}
