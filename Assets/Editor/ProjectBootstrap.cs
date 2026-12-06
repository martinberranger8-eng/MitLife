using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;

namespace MitLife.Editor
{
    /// <summary>
    /// Configure le projet au chargement (PlayerSettings, BuildSettings)
    /// pour rendre le projet buildable par Unity Cloud Build / CI.
    /// S'exécute via [InitializeOnLoad] au démarrage du projet.
    /// </summary>
    [InitializeOnLoad]
    public static class ProjectBootstrap
    {
        private const string BundleId = "com.martinberranger.mitlife";
        private const string ScenePath = "Assets/Scenes/Main.unity";

        static ProjectBootstrap()
        {
            // Recharge à chaque ouverture du projet
            EditorApplication.delayCall += Configure;
        }

        private static void Configure()
        {
            try
            {
                // --- PlayerSettings ---
                PlayerSettings.productName = "MitLife";
                PlayerSettings.companyName = "martinberranger";
                PlayerSettings.bundleIdentifier = BundleId;
                PlayerSettings.bundleVersion = "1.0.0";

                // --- iOS-specific settings ---
                PlayerSettings.SetPropertyBool("iOS_launchScreen", true);
                PlayerSettings.SetPropertyBool("iOS_useRequiredCapabilities", false);

                // --- Build settings : ajouter la scène ---
                var scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
                bool found = false;
                foreach (var s in scenes)
                {
                    if (s.path == ScenePath) { found = true; break; }
                }
                if (!found)
                {
                    scenes.Add(new EditorBuildSettingsScene(ScenePath, true));
                    EditorBuildSettings.scenes = scenes;
                    Debug.Log("[ProjectBootstrap] Scène ajoutée au build: " + ScenePath);
                }

                // --- Target platform iOS ---
                if (EditorUserBuildSettings.selectedBuildTargetGroup != BuildTargetGroup.iOS)
                {
                    EditorUserBuildSettings.SwitchBuildTarget(BuildTargetGroup.iOS,
                        EditorUserBuildSettings.selectedBuildTarget);
                }

                Debug.Log("[ProjectBootstrap] Projet MitLife configuré: bundle=" + BundleId);
            }
            catch (System.Exception e)
            {
                Debug.LogWarning("[ProjectBootstrap] Erreur configuration: " + e.Message);
            }
        }
    }
}
