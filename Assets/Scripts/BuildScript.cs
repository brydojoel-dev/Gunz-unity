// Gunz — fresh Unity restart. CI build entry point.
// Called by GameCI / Unity Build Automation:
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
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel24;
            PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevel35;
            PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            EditorUserBuildSettings.SwitchActiveBuildTarget(
                BuildTargetGroup.Android, BuildTarget.Android);

            var scenes = new[] { "Assets/Scenes/DuelHall.unity", "Assets/Scenes/Lobby.unity" };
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
