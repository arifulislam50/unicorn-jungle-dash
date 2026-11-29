using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace UnicornJungle.EditorTools
{
    /// <summary>
    /// Runs once when the project is opened in the Unity Editor:
    /// creates the main scene, the GameArt slots asset, the sky material,
    /// adds the scene to Build Settings and sets landscape orientation for phones.
    /// You can run it again any time from the menu: Unicorn Jungle > Set Up Project.
    /// </summary>
    [InitializeOnLoad]
    public static class ProjectSetup
    {
        const string ScenePath = "Assets/Scenes/Main.unity";
        const string ArtPath = "Assets/Resources/GameArt.asset";
        const string SkyPath = "Assets/Resources/JungleSky.mat";
        const string GlowPath = "Assets/Resources/GlowReference.mat";

        static ProjectSetup()
        {
            EditorApplication.delayCall += () =>
            {
                if (!File.Exists(ScenePath) || !File.Exists(ArtPath) || !File.Exists(SkyPath) || !File.Exists(GlowPath)) Run();
            };
        }

        [MenuItem("Unicorn Jungle/Set Up Project")]
        public static void Run()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            Directory.CreateDirectory("Assets/Scenes");
            Directory.CreateDirectory("Assets/Resources");

            if (!File.Exists(ArtPath))
            {
                var art = ScriptableObject.CreateInstance<GameArt>();
                AssetDatabase.CreateAsset(art, ArtPath);
            }

            if (!File.Exists(SkyPath))
            {
                var shader = Shader.Find("Skybox/Procedural");
                if (shader != null)
                {
                    var mat = new Material(shader);
                    AssetDatabase.CreateAsset(mat, SkyPath);
                }
            }

            if (!File.Exists(GlowPath))
            {
                // A material with emission turned on, so glowing shader variants are kept in phone builds.
                var tmp = GameObject.CreatePrimitive(PrimitiveType.Cube);
                var glow = new Material(tmp.GetComponent<Renderer>().sharedMaterial);
                Object.DestroyImmediate(tmp);
                glow.EnableKeyword("_EMISSION");
                glow.SetColor("_EmissionColor", Color.white);
                glow.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
                AssetDatabase.CreateAsset(glow, GlowPath);
            }

            if (!File.Exists(ScenePath))
            {
                if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
                var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                // Linear fog is switched on in the scene so fog shader variants are kept in phone builds.
                RenderSettings.fog = true;
                RenderSettings.fogMode = FogMode.Linear;
                var skyMat = AssetDatabase.LoadAssetAtPath<Material>(SkyPath);
                if (skyMat != null) RenderSettings.skybox = skyMat;
                EditorSceneManager.SaveScene(scene, ScenePath);
            }

            var scenes = EditorBuildSettings.scenes;
            bool listed = false;
            foreach (var s in scenes) if (s.path == ScenePath) listed = true;
            if (!listed)
            {
                var list = new System.Collections.Generic.List<EditorBuildSettingsScene>(scenes);
                list.Insert(0, new EditorBuildSettingsScene(ScenePath, true));
                EditorBuildSettings.scenes = list.ToArray();
            }

            PlayerSettings.companyName = string.IsNullOrEmpty(PlayerSettings.companyName) || PlayerSettings.companyName == "DefaultCompany"
                ? "YourStudio" : PlayerSettings.companyName;
            PlayerSettings.productName = "Unicorn Jungle Dash";
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
            PlayerSettings.allowedAutorotateToPortrait = false;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true;
            PlayerSettings.allowedAutorotateToLandscapeRight = true;

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            if (!Application.isBatchMode && EditorSceneManager.GetActiveScene().path != ScenePath && File.Exists(ScenePath))
            {
                if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                    EditorSceneManager.OpenScene(ScenePath);
            }
            Debug.Log("Unicorn Jungle Dash: project is set up. Press Play!");
        }
    }
}
