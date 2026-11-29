using System;
using UnityEngine;
namespace AnimeDungeon {
// Optional Luffy integration module. It is never added to the current three-hero roster.
[DefaultExecutionOrder(110)] public class ElasticLimb:MonoBehaviour {
 public Transform shoulder,elbow,hand;public Material skinMaterial;public float maxReach=16;public Action<Vector3,Vector3> activeSweep;
 Vector3 elbowRest,handRest,target,last;float age,duration;bool extending;Mesh mesh;MeshFilter filter;
 public bool Punch(Vector3 destination,float seconds=.55f){if(!shoulder||!elbow||!hand||extending)return false;elbowRest=elbow.localPosition;handRest=hand.localPosition;target=destination;last=hand.position;duration=seconds;age=0;extending=true;if(!filter){var go=new GameObject("Continuous rubber arm mesh");go.transform.SetParent(transform,false);filter=go.AddComponent<MeshFilter>();mesh=new Mesh();mesh.MarkDynamic();filter.sharedMesh=mesh;go.AddComponent<MeshRenderer>().sharedMaterial=skinMaterial;}filter.gameObject.SetActive(true);return true;}
 void LateUpdate(){if(!extending)return;age+=Time.deltaTime;float t=Mathf.Clamp01(age/duration),stretch=t<.2f?-Mathf.Sin(t/.2f*Mathf.PI)*.2f:t<.58f?Mathf.SmoothStep(0,1,(t-.2f)/.38f):1-Mathf.SmoothStep(0,1,(t-.58f)/.42f);var end=Vector3.Lerp(shoulder.position+shoulder.forward*.55f,target,stretch);end=shoulder.position+Vector3.ClampMagnitude(end-shoulder.position,maxReach);elbow.position=Vector3.Lerp(shoulder.position,end,.5f);hand.position=end;Build(shoulder.position,end);if(t>.35f&&t<.63f)activeSweep?.Invoke(last,end);last=end;if(t>=1)ResetArm();}
 void Build(Vector3 a,Vector3 b){const int rings=12,sides=10;var vertices=new Vector3[(rings+1)*sides];var triangles=new int[rings*sides*6];var axis=(b-a).normalized;var side=Vector3.Cross(axis,Vector3.up).normalized;if(side.sqrMagnitude<.1f)side=Vector3.right;var up=Vector3.Cross(axis,side);int n=0;
  for(int r=0;r<=rings;r++){float u=r/(float)rings;float radius=Mathf.Lerp(.09f,.07f,u);for(int s=0;s<sides;s++){float angle=s*Mathf.PI*2/sides;vertices[r*sides+s]=transform.InverseTransformPoint(Vector3.Lerp(a,b,u)+(side*Mathf.Cos(angle)+up*Mathf.Sin(angle))*radius);if(r<rings){int i=r*sides+s,j=r*sides+(s+1)%sides;triangles[n++]=i;triangles[n++]=j;triangles[n++]=i+sides;triangles[n++]=j;triangles[n++]=j+sides;triangles[n++]=i+sides;}}}mesh.Clear();mesh.vertices=vertices;mesh.triangles=triangles;mesh.RecalculateNormals();}
 void ResetArm(){if(!extending)return;extending=false;if(elbow)elbow.localPosition=elbowRest;if(hand)hand.localPosition=handRest;if(filter)filter.gameObject.SetActive(false);}
 void OnDisable()=>ResetArm();void OnDestroy(){if(mesh)Destroy(mesh);}
}
}
