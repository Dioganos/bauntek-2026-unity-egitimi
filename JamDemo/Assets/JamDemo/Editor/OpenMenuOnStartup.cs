using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace JamDemo.EditorTools
{
    /// <summary>Editör açılışında boş (Untitled) sahne varsa 00_Menu'yü açar. Oturum başına bir kez çalışır.</summary>
    [InitializeOnLoad]
    static class OpenMenuOnStartup
    {
        const string MenuScene = "Assets/JamDemo/Scenes/00_Menu.unity";
        const string SessionKey = "JamDemo.OpenMenuOnStartup";

        static OpenMenuOnStartup()
        {
            if (Application.isBatchMode || SessionState.GetBool(SessionKey, false)) return;
            SessionState.SetBool(SessionKey, true);
            EditorApplication.delayCall += OpenMenuIfUntitled;
        }

        static void OpenMenuIfUntitled()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            var active = EditorSceneManager.GetActiveScene();
            if (!string.IsNullOrEmpty(active.path) || active.isDirty) return;
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(MenuScene) == null) return;
            EditorSceneManager.OpenScene(MenuScene);
        }
    }
}
