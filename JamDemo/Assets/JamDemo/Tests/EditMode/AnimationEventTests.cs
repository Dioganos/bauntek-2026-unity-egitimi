using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace JamDemo.Tests
{
    /// <summary>
    /// Animation Event'ler string ile metot adı tutar; yanlış yazılırsa yalnız oyun anında hata verir.
    /// Bu testler klipteki event'in hedef component'te gerçekten bir metot bulduğunu kontrol eder.
    /// Klipler Jam Demo/Sahneleri Oluştur ile üretilir/ayarlanır.
    /// </summary>
    public class AnimationEventTests
    {
        const string HammerClipPath = "Assets/JamDemo/Generated/Animations/Hammer_Strike.anim";
        const string WalkFbxPath = "Assets/JamDemo/ThirdParty/KenneyAnimatedCharacters/Animations/walk.fbx";

        [Test]
        public void HammerStrike_EventCallsHammerImpactMethod()
        {
            var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(HammerClipPath);
            Assert.IsNotNull(clip, $"{HammerClipPath} yok; önce Jam Demo/Sahneleri Oluştur");

            var events = AnimationUtility.GetAnimationEvents(clip);
            Assert.AreEqual(1, events.Length, "Çekiç klibinde tek vuruş event'i olmalı");
            Assert.That(events[0].time, Is.InRange(0f, clip.length));
            AssertReceiverHasMethod(typeof(HammerImpact), events[0].functionName);
        }

        [Test]
        public void Walk_FootstepEventsCallFootstepAudioMethod()
        {
            var clip = AssetDatabase.LoadAllAssetsAtPath(WalkFbxPath).OfType<AnimationClip>()
                .FirstOrDefault(c => c.name == "Walk");
            Assert.IsNotNull(clip, $"{WalkFbxPath} içinde 'Walk' klibi yok; önce Jam Demo/Sahneleri Oluştur");

            var events = AnimationUtility.GetAnimationEvents(clip);
            Assert.AreEqual(2, events.Length, "Yürüme döngüsünde iki adım event'i olmalı");
            foreach (var e in events) AssertReceiverHasMethod(typeof(FootstepAudio), e.functionName);
        }

        static void AssertReceiverHasMethod(System.Type receiver, string functionName)
        {
            var method = receiver.GetMethod(functionName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            Assert.IsNotNull(method, $"{receiver.Name} içinde '{functionName}' metodu yok");
            Assert.LessOrEqual(method.GetParameters().Length, 1, "Animation Event metodu en fazla bir parametre alır");
        }
    }
}
