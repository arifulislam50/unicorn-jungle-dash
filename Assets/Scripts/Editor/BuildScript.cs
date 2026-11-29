using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace UnicornJungle.EditorTools
{
    /// <summary>
    /// Builds the Android APK without opening the editor.
    /// Used by the GitHub Actions workflow (.github/workflows/build-android.yml),
    /// and from the menu: Unicorn Jungle > Build Android APK.
    /// </summary>
    public static class BuildScript
    {
        const string DefaultPath = "build/Android/UnicornJungleDash.apk";

        [MenuItem("Unicorn Jungle/Build Android APK")]
        public static void BuildAndroidMenu()
        {
            Build(DefaultPath, false);
        }

        /// <summary>Entry point for command-line / CI builds.</summary>
        public static void BuildAndroid()
        {
            string path = ArgValue("-customBuildPath");
            if (string.IsNullOrEmpty(path)) path = DefaultPath;
            if (!path.EndsWith(".apk") && !path.EndsWith(".aab")) path = Path.Combine(path, "UnicornJungleDash.apk");
            Build(path, Application.isBatchMode);
        }

        static void Build(string path, bool exitWhenDone)
        {
            ProjectSetup.Run();

            if (!string.IsNullOrEmpty(Path.GetDirectoryName(path)))
                Directory.CreateDirectory(Path.GetDirectoryName(path));

            EditorUserBuildSettings.buildAppBundle = path.EndsWith(".aab");
            PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            if (PlayerSettings.GetApplicationIdentifier(BuildTargetGroup.Android).Contains("DefaultCompany")
                || string.IsNullOrEmpty(PlayerSettings.GetApplicationIdentifier(BuildTargetGroup.Android)))
                PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.arifulislam50.unicornjungledash");

            var options = new BuildPlayerOptions
            {
                scenes = new[] { "Assets/Scenes/Main.unity" },
                locationPathName = path,
                target = BuildTarget.Android,
                options = BuildOptions.None,
            };
            BuildReport report = BuildPipeline.BuildPlayer(options);
            bool ok = report.summary.result == BuildResult.Succeeded;
            Debug.Log("Unicorn Jungle Dash build " + (ok ? "succeeded: " + path : "FAILED: " + report.summary.result));

            if (exitWhenDone) EditorApplication.Exit(ok ? 0 : 1);
        }

        static string ArgValue(string name)
        {
            var args = Environment.GetCommandLineArgs();
            for (int i = 0; i < args.Length - 1; i++)
                if (args[i] == name) return args[i + 1];
            return null;
        }
    }
}
