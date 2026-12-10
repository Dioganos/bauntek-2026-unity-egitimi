using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace JamDemo.Tests
{
    /// <summary>
    /// 08_Karakter'deki insansı controller'da Speed parametresi ve Idle/Walk/Run karıştıran 1D Blend Tree var mı.
    /// Controller Jam Demo/Sahneleri Oluştur ile üretilir.
    /// </summary>
    public class BlendTreeTests
    {
        const string ControllerPath = "Assets/JamDemo/Generated/Animations/Humanoid.controller";

        [Test]
        public void Humanoid_HasSpeedParameterAnd1DBlendTreeWithThreeMotions()
        {
            var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath);
            Assert.IsNotNull(controller, $"{ControllerPath} yok; önce Jam Demo/Sahneleri Oluştur");

            var speed = controller.parameters.FirstOrDefault(p => p.name == "Speed");
            Assert.IsNotNull(speed, "Speed parametresi yok");
            Assert.AreEqual(AnimatorControllerParameterType.Float, speed.type, "Speed float olmalı");

            var state = controller.layers[0].stateMachine.states.Select(s => s.state)
                .FirstOrDefault(s => s.motion is BlendTree);
            Assert.IsNotNull(state, "Blend Tree'li state yok");
            Assert.AreEqual("Locomotion", state.name);

            var tree = (BlendTree)state.motion;
            Assert.AreEqual(BlendTreeType.Simple1D, tree.blendType);
            Assert.AreEqual("Speed", tree.blendParameter);
            Assert.AreEqual(3, tree.children.Length, "Idle, Walk, Run: 3 motion");
            Assert.IsTrue(tree.children.All(c => c.motion != null), "Boş motion var");

            var thresholds = tree.children.Select(c => c.threshold).ToArray();
            for (int i = 1; i < thresholds.Length; i++)
                Assert.Greater(thresholds[i], thresholds[i - 1], "Eşikler artan sırada olmalı");
        }
    }
}
