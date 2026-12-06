// Gunz — fresh Unity restart. CI build entry point for GameCI.
// (Unity Build Automation does NOT call this — it runs
// UnityEditor.CloudBuild.Builder.Build, which reads the scene list
// from ProjectSettings/EditorBuildSettings.asset instead.)
//   Unity -batchmode -nographics -quit -projectPath . -buildTarget Android
//         -executeMethod Gunz.BuildScript.BuildAndroid
// PlayerSettings are set here in code (not hand-written ProjectSettings)
// so the build is reproducible from a clean checkout.
#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace Gunz
{
    public static class BuildScript
    {
        public static void BuildAndroid()
        {
            PlayerSettings.SetApplicationIdentifier(
                BuildTargetGroup.Android, "com.lildog.gunz");
            PlayerSettings.productName = "Gunz";
            PlayerSettings.companyName = "LIL DOG";
            PlayerSettings.bundleVersion = "1.0-m1";
            PlayerSettings.Android.bundleVersionCode = 1;
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
            PlayerSettings.allowedAutorotateToPortrait = true;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = true;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true;
            PlayerSettings.allowedAutorotateToLandscapeRight = true;
            // Unity 6000.3 minimum supported Android API is 25
            // (API 24 is obsolete and warned as such in Build #1).
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel25;
            PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevel35;
            PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            EditorUserBuildSettings.SwitchActiveBuildTarget(
                BuildTargetGroup.Android, BuildTarget.Android);

            // Scene order matters: Lobby is the startup scene (index 0).
            // Its PLAY button loads "DuelHall" by name, so DuelHall is
            // second. Also write the same list into EditorBuildSettings
            // so any build path that reads Build Settings (Unity Build
            // Automation runs UnityEditor.CloudBuild.Builder.Build, NOT
            // this method) finds scenes configured. Build #1 failed with
            // "There were no scenes configured to build!" because
            // ProjectSettings/EditorBuildSettings.asset did not exist.
            var scenes = new[] { "Assets/Scenes/Lobby.unity", "Assets/Scenes/DuelHall.unity" };
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene("Assets/Scenes/Lobby.unity", true),
                new EditorBuildSettingsScene("Assets/Scenes/DuelHall.unity", true),
            };
            var options = new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = "Builds/Android/gunz.apk",
                target = BuildTarget.Android,
                options = BuildOptions.None,
            };
            var report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded)
            {
                Debug.LogError("Android build failed: " + report.summary.result);
                EditorApplication.Exit(1);
            }
        }
    }
}
#endif
