#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.IO;
namespace Aquila.EditorTools {
 public static class AquilaSceneCreator {
  [MenuItem("Tools/AQUILA/Create Playable Arena Scene")]
  public static void Create(){
   const string folder="Assets/Scenes"; if(!AssetDatabase.IsValidFolder(folder)) AssetDatabase.CreateFolder("Assets","Scenes");
   var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
   var root=new GameObject("AQUILA Runtime Bootstrap"); root.AddComponent<Aquila.AquilaGameBootstrap>();
   string path=folder+"/AquilaArena.unity"; EditorSceneManager.SaveScene(scene,path);
   EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(path,true)};
   AssetDatabase.SaveAssets(); Debug.Log("AQUILA arena scene created: "+path);
  }
 }
}
#endif
