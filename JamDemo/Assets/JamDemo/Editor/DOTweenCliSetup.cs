using System;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace JamDemo.EditorTools
{
    /// <summary>
    /// DOTween Utility Panel'deki "Setup DOTween" adımını batchmode'da yapar: DOTweenSettings asset'i,
    /// Unity modülleri (UI, UI Toolkit, Physics, Physics2D, Sprite, Audio) ve DOTween.Modules ASMDEF.
    /// DOTweenEditor.dll'in public API'si olmadığı için reflection kullanılır.
    /// CLI: -executeMethod JamDemo.EditorTools.DOTweenCliSetup.Setup
    /// </summary>
    public static class DOTweenCliSetup
    {
        const BindingFlags All = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance;

        static readonly string[] EnabledModules =
        {
            "audioEnabled", "physicsEnabled", "physics2DEnabled", "spriteEnabled", "uiEnabled", "uiToolkitEnabled"
        };

        [MenuItem("Jam Demo/DOTween Kurulumu (Setup)", priority = 41)]
        public static void Setup()
        {
            try
            {
                var asm = AppDomain.CurrentDomain.GetAssemblies().FirstOrDefault(a => a.GetName().Name == "DOTweenEditor");
                if (asm == null) throw new InvalidOperationException("DOTweenEditor.dll yüklenmemiş; DOTween Assets/Plugins/Demigiant altında mı?");

                var window = asm.GetType("DG.DOTweenEditor.UI.DOTweenUtilityWindow", true);
                var modulesWindow = asm.GetType("DG.DOTweenEditor.UI.DOTweenUtilityWindowModules", true);
                var asmdefManager = asm.GetType("DG.DOTweenEditor.ASMDEFManager", true);

                // 1) Settings asset (yoksa oluştur, tam kurulum)
                var settings = window.GetMethod("ConnectToSource", All).Invoke(null, new object[] { null, true, true });
                if (settings == null) throw new InvalidOperationException("DOTweenSettings oluşturulamadı.");
                Debug.Log($"[DOTweenCli] Settings: {AssetDatabase.GetAssetPath((UnityEngine.Object)settings)}");

                // 2) Modüller
                var modulesField = settings.GetType().GetField("modules", All);
                var modules = modulesField.GetValue(settings);
                foreach (var field in modules.GetType().GetFields(All).Where(f => f.FieldType == typeof(bool)))
                {
                    if (EnabledModules.Contains(field.Name)) field.SetValue(modules, true);
                    Debug.Log($"[DOTweenCli] modül {field.Name} = {field.GetValue(modules)}");
                }
                modulesField.SetValue(settings, modules);
                EditorUtility.SetDirty((UnityEngine.Object)settings);

                modulesWindow.GetMethod("RefreshDOTweenSettings", All).Invoke(null, new[] { settings });
                modulesWindow.GetMethod("ApplyModulesSettings", All).Invoke(null, null);

                // 3) Modüller için ASMDEF (asmdef'li kodumuz DOTween.Modules'e referans verebilsin)
                var asmdefType = asm.GetType("DG.DOTweenEditor.ASMDEFManager+ASMDEFType", false)
                                 ?? asmdefManager.GetNestedTypes(All).First(t => t.IsEnum && t.Name == "ASMDEFType");
                var modulesValue = Enum.Parse(asmdefType, "Modules");
                asmdefManager.GetMethod("CreateASMDEF", All).Invoke(null, new[] { modulesValue, (object)true });

                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();
                Debug.Log("[DOTweenCli] DOTween kurulumu tamam.");
            }
            catch (Exception e)
            {
                Debug.LogError($"[DOTweenCli] Kurulum hatası: {(e.InnerException ?? e)}");
                if (Application.isBatchMode) EditorApplication.Exit(1);
            }
        }
    }
}
