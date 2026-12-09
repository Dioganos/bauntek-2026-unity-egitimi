using System.Collections.Generic;
using NUnit.Framework;
using Unity.Properties;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace JamDemo.Tests
{
    /// <summary>Hud.uxml'deki runtime data binding tanımı ve HudData kaynağı.</summary>
    public class HudBindingTests
    {
        const string HudPath = "Assets/JamDemo/UI/Hud.uxml";
        const string DataPath = "Assets/JamDemo/UI/HudData.asset";

        [TestCase("bound-score", "Score")]
        [TestCase("bound-health", "Health")]
        public void Uxml_LabelTextIsBoundToHudData(string labelName, string path)
        {
            var tree = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(HudPath);
            var data = AssetDatabase.LoadAssetAtPath<HudData>(DataPath);
            Assert.IsNotNull(tree, HudPath);
            Assert.IsNotNull(data, DataPath);

            var root = tree.CloneTree();
            var label = root.Q<Label>(labelName);
            Assert.IsNotNull(label, labelName);

            Assert.IsTrue(label.TryGetBinding(new BindingId(nameof(Label.text)), out var binding), "text binding yok");
            var dataBinding = binding as DataBinding;
            Assert.IsNotNull(dataBinding, "DataBinding bekleniyordu");
            Assert.AreEqual(path, dataBinding.dataSourcePath.ToString());
            Assert.AreEqual(BindingMode.ToTarget, dataBinding.bindingMode);
            Assert.AreSame(data, label.GetHierarchicalDataSourceContext().dataSource, "Data source HudData asset'i olmalı");
        }

        [Test]
        public void HudData_ScoreChange_NotifiesAndIsReadableByPath()
        {
            var data = ScriptableObject.CreateInstance<HudData>();
            try
            {
                var changed = new List<string>();
                data.propertyChanged += (_, e) => changed.Add(e.propertyName.ToString());

                data.Score = 30;
                data.Score = 30; // aynı değer: bildirim yok

                CollectionAssert.AreEqual(new[] { nameof(HudData.Score) }, changed);
                Assert.IsTrue(PropertyContainer.TryGetValue<HudData, int>(ref data, new PropertyPath(nameof(HudData.Score)), out var value),
                    "Score [CreateProperty] ile görünür olmalı");
                Assert.AreEqual(30, value);
            }
            finally
            {
                Object.DestroyImmediate(data);
            }
        }
    }
}
