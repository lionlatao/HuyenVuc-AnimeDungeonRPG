using System.Collections.Generic;
using UnityEngine;
namespace AnimeDungeon {
public static class EnemyRoster {
 static readonly Dictionary<string,GameObject> templates=new();
 public static GameObject Prefab(DungeonGame game,GameObject original,int index){
  if(game.LevelIndex==2&&index>=2){string[] names={"Alien_Cyclop","Alien_Scolitex","Alien_Oculichrysalis"};string name=names[(index+game.wave)%names.Length];if(templates.TryGetValue(name,out var cached)&&cached)return cached;var source=Resources.Load<GameObject>("EnemyExpansion/"+name);if(!source)return original;
   var root=new GameObject(name+" / encounter template");root.SetActive(false);root.hideFlags=HideFlags.HideAndDontSave;var model=Object.Instantiate(source,root.transform);model.transform.localPosition=Vector3.zero;var renderers=model.GetComponentsInChildren<Renderer>();if(renderers.Length>0){var bounds=renderers[0].bounds;foreach(var renderer in renderers)bounds.Encapsulate(renderer.bounds);float scale=1.9f/Mathf.Max(.01f,bounds.size.y);model.transform.localScale*=scale;model.transform.localPosition-=Vector3.up*bounds.min.y*scale;}
   foreach(var renderer in renderers){var materials=renderer.sharedMaterials;for(int i=0;i<materials.Length;i++){var mat=new Material(Shader.Find("Universal Render Pipeline/Lit"));mat.color=name.Contains("Cyclop")?new Color(.24f,.52f,.62f):name.Contains("Scolitex")?new Color(.44f,.25f,.62f):new Color(.58f,.31f,.16f);mat.SetFloat("_Smoothness",.35f);materials[i]=mat;}renderer.sharedMaterials=materials;}
   var skin=root.AddComponent<EnemySkin>();skin.proceduralCreature=true;skin.ranged=name.Contains("Oculi");skin.displayName=name.Contains("Cyclop")?"Độc Nhãn Tinh Vân":skin.ranged?"Ấu Trùng Pháo Tơ":"Scolitex Hư Không";skin.speed=skin.ranged?1.9f:3.2f;skin.attackReach=skin.ranged?9:2.7f;skin.damage=18;skin.healthScale=1.1f;templates[name]=root;return root;
  }
  // Existing chapter models remain the base roster; distinct elite behaviors are added below.
  return original;
 }
 public static void Configure(DungeonGame game,DungeonGame.Foe foe,int index){foe.level=1+game.LevelIndex*5+game.wave*2;foe.rank=foe.boss?EnemyRank.Boss:foe.skin?foe.skin.rank:EnemyRank.Normal;
  if(!foe.boss&&game.wave==2&&index==1)foe.rank=EnemyRank.Elite;
  if(!foe.boss&&game.LevelIndex==1&&game.wave==2&&index==3)foe.rank=EnemyRank.MiniBoss;
  if(foe.rank==EnemyRank.Elite){foe.hp*=1.6f;foe.max=foe.hp;foe.go.name="Tinh Anh · "+(foe.skin?foe.skin.displayName:game.LevelIndex==1?"Nhện Độc":"Huyết Khuyển");}
  if(foe.rank==EnemyRank.MiniBoss){foe.hp*=2.3f;foe.max=foe.hp;foreach(Transform child in foe.go.transform)child.localScale*=1.25f;foe.go.name="Nhện Chúa Canh Gác";}
 }
}
public class CreatureDeformer:MonoBehaviour {
 class Part {public Mesh mesh;public Vector3[] rest,vertices;public Transform transform;public Vector3 position;public Quaternion rotation;public Bounds bounds;}
 readonly List<Part> parts=new();public string state="idle";public float speed;float age;
 void Awake(){
  foreach(var skin in GetComponentsInChildren<SkinnedMeshRenderer>()){
   Bounds targetBounds=skin.bounds;
   var baked=new Mesh();
   skin.BakeMesh(baked,true);
   baked.RecalculateBounds();
   var child=new GameObject("Deformable alien skin");
   child.layer=skin.gameObject.layer;
   child.transform.SetParent(transform,true);
   child.transform.SetPositionAndRotation(skin.transform.position,skin.transform.rotation);
   child.transform.localScale=Vector3.one;
   child.AddComponent<MeshFilter>().sharedMesh=baked;
   var mr=child.AddComponent<MeshRenderer>();
   mr.sharedMaterials=skin.sharedMaterials;
   skin.enabled=false;
   if(mr.bounds.size.y>.001f&&targetBounds.size.y>.001f){
    float fix=targetBounds.size.y/mr.bounds.size.y;
    child.transform.localScale*=fix;
    child.transform.position+=new Vector3(targetBounds.center.x-mr.bounds.center.x,targetBounds.min.y-mr.bounds.min.y,targetBounds.center.z-mr.bounds.center.z);
   }
  }
  foreach(var filter in GetComponentsInChildren<MeshFilter>()){if(!filter.sharedMesh||!filter.sharedMesh.isReadable)continue;var part=new Part{mesh=Object.Instantiate(filter.sharedMesh),transform=filter.transform,position=filter.transform.localPosition,rotation=filter.transform.localRotation};part.mesh.MarkDynamic();filter.sharedMesh=part.mesh;part.bounds=part.mesh.bounds;part.rest=part.mesh.vertices;part.vertices=new Vector3[part.rest.Length];parts.Add(part);}}
 void LateUpdate(){age+=Time.deltaTime;foreach(var part in parts){var bounds=part.bounds;float height=Mathf.Max(.01f,bounds.size.y),time=age*(state=="walk"?8:2);for(int i=0;i<part.rest.Length;i++){var v=part.rest[i];float y=(v.y-bounds.min.y)/height;float lower=1-Mathf.SmoothStep(.25f,.65f,y),side=v.x>=bounds.center.x?1:-1;var offset=Vector3.zero;
    if(state=="walk"){offset.z=Mathf.Sin(time+side*Mathf.PI+v.z*2)*lower*height*.09f*Mathf.Clamp01(speed);offset.y=Mathf.Max(0,Mathf.Cos(time+side*Mathf.PI))*lower*height*.035f;}
    else if(state=="attack")offset.z=Mathf.Sin(time*2)*Mathf.Clamp01(y)*height*.12f;
    else if(state=="hit")offset.z=-Mathf.Sin(time*4)*height*.045f*y;
    else offset.x=(v.x-bounds.center.x)*Mathf.Sin(time)*.02f*y;
    part.vertices[i]=v+offset;
   }part.mesh.vertices=part.vertices;part.mesh.RecalculateBounds();if(state=="death")part.transform.localRotation=Quaternion.Slerp(part.transform.localRotation,part.rotation*Quaternion.Euler(0,0,78),Time.deltaTime*5);
  }}
 void OnDestroy(){foreach(var p in parts)if(p.mesh)Destroy(p.mesh);}
}
}
