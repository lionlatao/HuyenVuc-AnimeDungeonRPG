using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
namespace AnimeDungeon {
public static class CharacterSelectUpgrade {
 public static void Apply(){
 const string root="Assets/AnimeDungeon/";
 var scene=EditorSceneManager.OpenScene(root+"Scenes/MainMenu.unity");
 var host=new GameObject("CharacterSelectUI",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster),typeof(DungeonUI));
 var canvas=host.GetComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceCamera;canvas.planeDistance=.6f;canvas.sortingOrder=20;canvas.pixelPerfect=true;
 var scaler=host.GetComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(1280,720);scaler.matchWidthOrHeight=.5f;
 var prefab=PrefabUtility.SaveAsPrefabAsset(host,root+"Prefabs/CharacterSelectUI.prefab");Object.DestroyImmediate(host);
 var game=Object.FindFirstObjectByType<DungeonGame>();game.interfacePrefab=prefab.GetComponent<DungeonUI>();game.jumpHeight=1.45f;game.mouseSensitivity=.16f;EditorUtility.SetDirty(game);
 EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();Debug.Log("CHARACTER_SELECT_SCENE_PREFAB_UPDATED");
 }
}
}
