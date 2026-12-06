using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.iOS.Xcode;
using UnityEngine;

namespace MitLife.Editor
{
    /// <summary>
    /// Script de build pour générer un IPA MitLife via GitHub Actions.
    /// Lance le build Unity iOS, exporte le projet Xcode, et prépare l'archivage.
    /// </summary>
    public static class BuildMitLife
    {
        private const string BuildFolderName = "Build";
        private const string XcodeProjectPath = "XcodeProject";
        private const string IpaOutputPath = "MitLife.ipa";

        /// <summary>
        /// Menu: MitLife/Build/Build iOS IPA
        /// </summary>
        [MenuItem("MitLife/Build/Build iOS IPA")]
        public static void BuildIPA()
        {
            string rootPath = Directory.GetCurrentDirectory();
            string buildPath = Path.Combine(rootPath, BuildFolderName);

            if (Directory.Exists(buildPath))
                Directory.Delete(buildPath, true);
            Directory.CreateDirectory(buildPath);

            Debug.Log("[MitLife Build] Début du build iOS IPA");
            Debug.Log("[MitLife Build] Build path: " + buildPath);

            // 1. Compile et build Unity pour iOS
            Debug.Log("[MitLife Build] Lancement du build Unity iOS...");
            BuildPipeline.BuildPlayer(
                new string[0], // pas de scènes spécifiques, utilise les scènes du build settings
                Path.Combine(buildPath, XcodeProjectPath),
                BuildTarget.iOS,
                BuildOptions.None);

            Debug.Log("[MitLife Build] Build Unity iOS terminé. Projet Xcode généré.");

            // 2. Préparer l'archivage
            string xcodeProjectPath = Path.Combine(buildPath, XcodeProjectPath);
            string xcarchivePath = Path.Combine(buildPath, "MitLife.xcarchive");

            // Le build Xcode et l'export IPA sont gérés par le script shell
            // dans le workflow GitHub Actions (build_ios.sh)
            Debug.Log("[MitLife Build] Project Xcode prêt: " + xcodeProjectPath);
            Debug.Log("[MitLife Build] L'archivage Xcode et export IPA sont exécutés par le script shell.");
            Debug.Log("[MitLife Build] Build Unity terminé avec succès.");
        }

        /// <summary>
        /// Build batch pour GitHub Actions.
        /// Retourne 0 en cas de succès, 1 en cas d'échec.
        /// </summary>
        public static int BuildIPABatch()
        {
            try
            {
                BuildIPA();
                return 0;
            }
            catch (Exception e)
            {
                Debug.LogError("[MitLife Build] Build batch échoué: " + e.Message);
                Debug.LogError(e.StackTrace);
                return 1;
            }
        }
    }
}
