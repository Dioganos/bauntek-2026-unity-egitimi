using NUnit.Framework;
using UnityEngine;

namespace JamDemo.Tests
{
    public class HealthTests
    {
        GameObject go;
        Health health;

        [SetUp]
        public void SetUp()
        {
            go = new GameObject("HealthTest");
            health = go.AddComponent<Health>();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(go);
        }

        [Test]
        public void TakeDamage_ReducesHealth()
        {
            int before = health.Current;

            bool applied = health.TakeDamage(10);

            Assert.IsTrue(applied);
            Assert.AreEqual(before - 10, health.Current);
        }

        [Test]
        public void TakeDamage_BelowZero_ClampsAndFiresDied()
        {
            bool died = false;
            health.onDied.AddListener(() => died = true);

            health.TakeDamage(health.Max + 50);

            Assert.AreEqual(0, health.Current);
            Assert.IsTrue(health.IsDead);
            Assert.IsTrue(died);
        }

        [Test]
        public void ResetHealth_RestoresMax()
        {
            health.TakeDamage(30);

            health.ResetHealth();

            Assert.AreEqual(health.Max, health.Current);
        }
    }
}
