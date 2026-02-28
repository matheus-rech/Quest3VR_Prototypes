using UnityEditor;
using UnityEngine;
using System;
using System.IO;
using System.Linq;

namespace Quest3VR.Editor
{
    /// <summary>
    /// Build script for CI/CD pipeline
    /// Usage: Unity -batchmode -quit -executeMethod BuildScript.BuildQuest3
    /// </summary>
    public static class BuildScript
    {
        private static readonly string BuildPath = "build/Android";
        private static readonly string AppName = "Quest3VR_Prototype";
        
        [MenuItem("Build/Build Quest 3 APK")]
        public static void BuildQuest3()
        {
            Debug.Log("[BuildScript] Starting Quest 3 build...");
            
            // Ensure build directory exists
            if (!Directory.Exists(BuildPath))
            {
                Directory.CreateDirectory(BuildPath);
            }
            
            // Configure build settings
            ConfigureAndroidSettings();
            
            // Setup scenes
            string[] scenes = GetEnabledScenes();
            if (scenes.Length == 0)
            {
                throw new Exception("No scenes found in Build Settings!");
            }
            
            Debug.Log($"[BuildScript] Building scenes: {string.Join(", ", scenes)}");
            
            // Build
            string apkPath = Path.Combine(BuildPath, $"{AppName}.apk");
            
            BuildPlayerOptions buildOptions = new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = apkPath,
                target = BuildTarget.Android,
                options = BuildOptions.None
            };
            
            BuildReport report = BuildPipeline.BuildPlayer(buildOptions);
            BuildSummary summary = report.summary;
            
            if (summary.result == BuildResult.Succeeded)
            {
                Debug.Log($"[BuildScript] Build succeeded! Size: {summary.totalSize / 1024 / 1024} MB");
                Debug.Log($"[BuildScript] APK location: {apkPath}");
            }
            else if (summary.result == BuildResult.Failed)
            {
                throw new Exception($"Build failed with {summary.totalErrors} errors!");
            }
        }
        
        [MenuItem("Build/Build Quest 3 AAB")]
        public static void BuildQuest3AAB()
        {
            Debug.Log("[BuildScript] Starting Quest 3 AAB build...");
            
            if (!Directory.Exists(BuildPath))
            {
                Directory.CreateDirectory(BuildPath);
            }
            
            ConfigureAndroidSettings();
            EditorUserBuildSettings.buildAppBundle = true;
            
            string[] scenes = GetEnabledScenes();
            string aabPath = Path.Combine(BuildPath, $"{AppName}.aab");
            
            BuildPlayerOptions buildOptions = new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = aabPath,
                target = BuildTarget.Android,
                options = BuildOptions.None
            };
            
            BuildReport report = BuildPipeline.BuildPlayer(buildOptions);
            BuildSummary summary = report.summary;
            
            EditorUserBuildSettings.buildAppBundle = false;
            
            if (summary.result == BuildResult.Succeeded)
            {
                Debug.Log($"[BuildScript] AAB build succeeded! Size: {summary.totalSize / 1024 / 1024} MB");
            }
            else
            {
                throw new Exception($"AAB build failed with {summary.totalErrors} errors!");
            }
        }
        
        [MenuItem("Build/Configure Quest 3 Settings")]
        public static void ConfigureAndroidSettings()
        {
            Debug.Log("[BuildScript] Configuring Android settings for Quest 3...");
            
            // Switch to Android platform
            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
            {
                EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
            }
            
            // Android settings
            PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.quest3vr.prototype");
            PlayerSettings.bundleVersion = "1.0.0";
            PlayerSettings.Android.bundleVersionCode = 1;
            
            // Minimum API level for Quest 3
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel29;
            PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevel33;
            
            // Architecture (Quest 3 is ARM64)
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            
            // Scripting backend
            PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.SetApiCompatibilityLevel(BuildTargetGroup.Android, ApiCompatibilityLevel.NET_Unity_4_8);
            
            // XR Settings
            PlayerSettings.virtualRealitySupported = true;
            PlayerSettings.SetVirtualRealitySDKs(BuildTargetGroup.Android, new[] { "Oculus" });
            
            // Performance settings
            PlayerSettings.Android.useAPKExpansionFiles = false;
            PlayerSettings.Android.minifyWithR8 = true;
            PlayerSettings.Android.minifyRelease = true;
            PlayerSettings.Android.minifyDebug = false;
            
            // Rendering
            PlayerSettings.colorSpace = ColorSpace.Linear;
            PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android, true);
            
            // Splash screen
            PlayerSettings.SplashScreen.show = false;
            PlayerSettings.SplashScreen.showUnityLogo = false;
            
            // Orientation (Quest 3 uses landscape left)
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
            
            // Other settings
            PlayerSettings.SetManagedStrippingLevel(BuildTargetGroup.Android, ManagedStrippingLevel.Medium);
            PlayerSettings.Android.useCustomKeystore = false;
            
            // Save settings
            AssetDatabase.SaveAssets();
            
            Debug.Log("[BuildScript] Android settings configured!");
        }
        
        [MenuItem("Build/Deploy to Connected Device")]
        public static void DeployToDevice()
        {
            string apkPath = Path.Combine(BuildPath, $"{AppName}.apk");
            
            if (!File.Exists(apkPath))
            {
                Debug.LogError($"[BuildScript] APK not found at: {apkPath}");
                Debug.Log("[BuildScript] Please build first using 'Build Quest 3 APK'");
                return;
            }
            
            Debug.Log("[BuildScript] Deploying to connected device...");
            
            // Use ADB to install and launch
            System.Diagnostics.Process adb = new System.Diagnostics.Process();
            adb.StartInfo.FileName = GetADBPath();
            adb.StartInfo.Arguments = $"install -r \"{apkPath}\"";
            adb.StartInfo.UseShellExecute = false;
            adb.StartInfo.RedirectStandardOutput = true;
            adb.StartInfo.RedirectStandardError = true;
            
            adb.Start();
            string output = adb.StandardOutput.ReadToEnd();
            string error = adb.StandardError.ReadToEnd();
            adb.WaitForExit();
            
            if (adb.ExitCode == 0)
            {
                Debug.Log("[BuildScript] APK installed successfully!");
                Debug.Log($"[BuildScript] ADB Output: {output}");
                
                // Launch the app
                LaunchApp();
            }
            else
            {
                Debug.LogError($"[BuildScript] ADB install failed: {error}");
            }
        }
        
        private static void LaunchApp()
        {
            System.Diagnostics.Process adb = new System.Diagnostics.Process();
            adb.StartInfo.FileName = GetADBPath();
            adb.StartInfo.Arguments = "shell am start -n com.quest3vr.prototype/com.unity3d.player.UnityPlayerActivity";
            adb.StartInfo.UseShellExecute = false;
            adb.StartInfo.RedirectStandardOutput = true;
            
            adb.Start();
            adb.WaitForExit();
            
            if (adb.ExitCode == 0)
            {
                Debug.Log("[BuildScript] App launched successfully!");
            }
        }
        
        private static string GetADBPath()
        {
            // Try to find ADB in common locations
            string[] possiblePaths = new[]
            {
                Path.Combine(EditorApplication.applicationPath, "PlaybackEngines/AndroidPlayer/SDK/platform-tools/adb"),
                Path.Combine(EditorApplication.applicationPath, "PlaybackEngines/AndroidPlayer/SDK/platform-tools/adb.exe"),
                "/usr/local/bin/adb",
                "/usr/bin/adb",
                "adb" // Assume it's in PATH
            };
            
            foreach (string path in possiblePaths)
            {
                if (File.Exists(path) || path == "adb")
                {
                    return path;
                }
            }
            
            return "adb"; // Fallback to PATH
        }
        
        private static string[] GetEnabledScenes()
        {
            return EditorBuildSettings.scenes
                .Where(scene => scene.enabled)
                .Select(scene => scene.path)
                .ToArray();
        }
        
        [MenuItem("Build/Setup Build Scenes")]
        public static void SetupBuildScenes()
        {
            // Add VRStarterScene to build settings if not already there
            string scenePath = "Assets/Scenes/VRStarterScene.unity";
            
            if (!EditorBuildSettings.scenes.Any(s => s.path == scenePath))
            {
                var scenes = EditorBuildSettings.scenes.ToList();
                scenes.Add(new EditorBuildSettingsScene(scenePath, true));
                EditorBuildSettings.scenes = scenes.ToArray();
                
                Debug.Log($"[BuildScript] Added {scenePath} to build settings");
            }
            else
            {
                Debug.Log("[BuildScript] VRStarterScene already in build settings");
            }
        }
        
        // CI/CD Helper - Called from command line
        public static void CIBuild()
        {
            Debug.Log("[BuildScript] Starting CI build...");
            
            try
            {
                SetupBuildScenes();
                BuildQuest3();
                Debug.Log("[BuildScript] CI build completed successfully!");
            }
            catch (Exception e)
            {
                Debug.LogError($"[BuildScript] CI build failed: {e.Message}");
                EditorApplication.Exit(1);
            }
        }
    }
}
