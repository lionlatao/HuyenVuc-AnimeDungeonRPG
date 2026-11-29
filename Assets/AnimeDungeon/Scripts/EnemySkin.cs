using UnityEngine;
namespace AnimeDungeon {
public class EnemySkin:MonoBehaviour {
 public string displayName="Rift Mutant";
 public bool zombieMotion;
 public bool proceduralCreature,ranged;
 public EnemyRank rank;
 public float speed=2,damage=14,healthScale=1,attackReach=2.5f,windup=.65f,attackCooldown=1.6f;
}
public enum EnemyRank { Normal,Elite,MiniBoss,Boss }
public enum EnemyBrainState { Idle,Patrol,Detect,Chase,Attack,Retreat,Return,Stunned,Dead }
}
