using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

namespace JamDemo
{
    /// <summary>UXML'deki listeye her demo sahnesi için bir buton ekler.</summary>
    [RequireComponent(typeof(UIDocument))]
    public class MenuController : MonoBehaviour
    {
        [Serializable]
        public struct Entry
        {
            public string sceneName;
            public string label;
        }

        [SerializeField] Entry[] entries = Array.Empty<Entry>();

        void OnEnable()
        {
            Time.timeScale = 1f;
            var root = GetComponent<UIDocument>().rootVisualElement;
            var list = root?.Q<VisualElement>("scene-list");
            if (list == null) return;

            list.Clear();
            foreach (var entry in entries)
            {
                string sceneName = entry.sceneName;
                var button = new Button(() => SceneManager.LoadScene(sceneName)) { text = entry.label };
                button.AddToClassList("menu-button");
                list.Add(button);
            }

            var first = list.Q<Button>();
            first?.Focus();
        }
    }
}
