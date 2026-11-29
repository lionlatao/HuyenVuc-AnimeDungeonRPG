using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using Object=UnityEngine.Object;
namespace AnimeDungeon {
public static class MenuAssetBaker {
 const string Root="Assets/AnimeDungeon/Resources/";
 public static void Build(){Directory.CreateDirectory(Root+"UI");Directory.CreateDirectory(Root+"UIAudio");foreach(string name in new[]{"Rounded","Border","SoftGlow","MenuScrim","Emblem","Lock"})BakeSprite(name);foreach(string name in new[]{"Hover","Click","Back","Start","FantasyTheme"})BakeAudio(name);
 var prefab=PrefabUtility.LoadPrefabContents("Assets/AnimeDungeon/Prefabs/CharacterSelectUI.prefab");if(!prefab.GetComponent<CanvasGroup>())prefab.AddComponent<CanvasGroup>();var scaler=prefab.GetComponent<CanvasScaler>();scaler.referenceResolution=new Vector2(1280,720);scaler.matchWidthOrHeight=.5f;PrefabUtility.SaveAsPrefabAsset(prefab,"Assets/AnimeDungeon/Prefabs/CharacterSelectUI.prefab");PrefabUtility.UnloadPrefabContents(prefab);AssetDatabase.SaveAssets();Debug.Log("MENU_ART_AUDIO_PREFAB_BAKED");}
 static float RoundedDistance(Vector2 p,float half,float radius){var q=new Vector2(Mathf.Abs(p.x),Mathf.Abs(p.y))-Vector2.one*(half-radius);return new Vector2(Mathf.Max(q.x,0),Mathf.Max(q.y,0)).magnitude+Mathf.Min(Mathf.Max(q.x,q.y),0)-radius;}
 static void BakeSprite(string name){int width=name=="MenuScrim"?256:64,height=name=="MenuScrim"?4:64;var texture=new Texture2D(width,height,TextureFormat.RGBA32,false);for(int y=0;y<height;y++)for(int x=0;x<width;x++){Vector2 p=new Vector2(x+.5f-width*.5f,y+.5f-height*.5f);float d=RoundedDistance(p,32,13),alpha=0;Color color=Color.white;
 if(name=="Rounded")alpha=Mathf.Clamp01(.5f-d);
 if(name=="Border")alpha=Mathf.Clamp01(.5f-d)-Mathf.Clamp01(.5f-d-2);
 if(name=="SoftGlow")alpha=Mathf.Pow(Mathf.Clamp01(1-p.magnitude/32),2.4f);
 if(name=="MenuScrim"){float t=x/255f;alpha=.90f*(1-Mathf.SmoothStep(0,1,t/.80f));color=new Color(.018f,.035f,.065f);}
 if(name=="Emblem"){float diamond=Mathf.Abs(p.x)+Mathf.Abs(p.y);alpha=Mathf.Clamp01(1.5f-Mathf.Abs(diamond-23));float angle=Mathf.Atan2(p.y,p.x);float r=p.magnitude;float star=10+7*Mathf.Pow(Mathf.Abs(Mathf.Cos(angle*2)),5);alpha=Mathf.Max(alpha,Mathf.Clamp01(star-r));}
 if(name=="Lock"){float ring=(p-new Vector2(0,9)).magnitude;float body=RoundedDistance(p-new Vector2(0,-8),17,4);alpha=p.y>=6?Mathf.Clamp01(2-Mathf.Abs(ring-11)):0;bool rectangle=Mathf.Abs(p.x)<17&&p.y>-25&&p.y<1;if(rectangle)alpha=1;if((p-new Vector2(0,-11)).magnitude<3||Mathf.Abs(p.x)<1.4f&&p.y>-18&&p.y< -11)alpha=0;}
 color.a=Mathf.Clamp01(alpha);texture.SetPixel(x,y,color);}
 texture.Apply();string path=Root+"UI/"+name+".png";File.WriteAllBytes(path,texture.EncodeToPNG());Object.DestroyImmediate(texture);AssetDatabase.ImportAsset(path);var importer=(TextureImporter)AssetImporter.GetAtPath(path);importer.textureType=TextureImporterType.Sprite;importer.spriteImportMode=SpriteImportMode.Single;importer.spriteBorder=name=="Rounded"||name=="Border"?Vector4.one*16:Vector4.zero;importer.mipmapEnabled=false;importer.alphaIsTransparency=true;importer.textureCompression=TextureImporterCompression.Uncompressed;importer.filterMode=FilterMode.Bilinear;importer.SaveAndReimport();}
 static float Hz(int midi)=>440*Mathf.Pow(2,(midi-69)/12f);
 static void BakeAudio(string name){const int rate=24000;bool theme=name=="FantasyTheme";float seconds=theme?32:name=="Hover"?.075f:name=="Click"?.14f:name=="Back"?.2f:.48f;var samples=new float[Mathf.RoundToInt(seconds*rate)];int[][] chords={new[]{50,53,57,60},new[]{46,50,53,57},new[]{48,53,57,60},new[]{48,52,55,62}};int[] melody={74,72,69,65,67,69,72,69,74,77,76,72,69,67,65,62};
 for(int i=0;i<samples.Length;i++){float t=i/(float)rate,value=0;if(theme){int bar=Mathf.FloorToInt(t/4);var chord=chords[bar%4];float within=t%4,pad=Mathf.Sin(Mathf.PI*within/4);foreach(int note in chord)value+=(Mathf.Sin(2*Mathf.PI*Hz(note-12)*t)+.25f*Mathf.Sin(2*Mathf.PI*Hz(note-12)*2*t))*.028f*pad;float pluck=t%.5f;int arpeggio=chord[Mathf.FloorToInt(t*2)%4]+12;float env=Mathf.Min(1,pluck/.012f)*Mathf.Exp(-pluck*7);value+=(Mathf.Sin(2*Mathf.PI*Hz(arpeggio)*pluck)+.32f*Mathf.Sin(2*Mathf.PI*Hz(arpeggio)*2*pluck))*.13f*env;float local=t%2;int lead=melody[Mathf.FloorToInt(t/2)%melody.Length];value+=Mathf.Sin(2*Mathf.PI*Hz(lead)*local+.015f*Mathf.Sin(local*31))*.055f*Mathf.Sin(Mathf.PI*local/2);}
 else{float u=t/seconds,env=Mathf.Sin(Mathf.PI*u)*Mathf.Exp(-u*3);float from=name=="Back"?660:name=="Start"?520:880,to=name=="Back"?330:name=="Start"?1040:1100;float frequency=Mathf.Lerp(from,to,u);value=(Mathf.Sin(2*Mathf.PI*frequency*t)+.25f*Mathf.Sin(2*Mathf.PI*frequency*1.5f*t))*.22f*env;}
 samples[i]=value;}
 if(theme){var dry=(float[])samples.Clone();int a=(int)(rate*.1875f),b=(int)(rate*.375f);for(int i=0;i<samples.Length;i++)samples[i]+=dry[(i-a+dry.Length)%dry.Length]*.22f+dry[(i-b+dry.Length)%dry.Length]*.10f;}
 float peak=.001f;foreach(float s in samples)peak=Mathf.Max(peak,Mathf.Abs(s));float gain=Mathf.Min(1.5f,.42f/peak);string path=Root+"UIAudio/"+name+".wav";using(var writer=new BinaryWriter(File.Create(path))){int count=samples.Length*2;writer.Write(System.Text.Encoding.ASCII.GetBytes("RIFF"));writer.Write(36+count);writer.Write(System.Text.Encoding.ASCII.GetBytes("WAVEfmt "));writer.Write(16);writer.Write((short)1);writer.Write((short)1);writer.Write(rate);writer.Write(rate*2);writer.Write((short)2);writer.Write((short)16);writer.Write(System.Text.Encoding.ASCII.GetBytes("data"));writer.Write(count);foreach(float s in samples)writer.Write((short)(Mathf.Clamp(s*gain,-1,1)*32767));}AssetDatabase.ImportAsset(path);}
}
}
