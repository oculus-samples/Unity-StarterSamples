// Copyright (c) Meta Platforms, Inc. and affiliates.

using System.Collections.Generic;
using UnityEditor;
using System.IO;
using Meta.XR.Samples;
using UnityEngine;

[MetaCodeSample("StarterSample.Core-Video.Editor")]
public class AndroidVideoEditorUtil
{
    private static readonly string[] VideoPluginNames = {
        "NativeVideoPlayer", "audio360"
    };
    private const string ExoPlayerPackageName = "com.google.android.exoplayer:exoplayer";
    private const string ExoPlayerVersion = "2.18.2";
    private const string AndroidXPropertyName = "android.useAndroidX";
    private const string AndroidXPropertyValue = "true";
    private const AndroidSdkVersions MinimumTargetAndroidSdkVersion = (AndroidSdkVersions)31;

    // UnityEditor.Android.AndroidExternalToolsSettings ships with the Android module, so referencing
    // it directly stops this sample compiling in editors that do not have that module installed.
    // EditorPrefs and BuildPipeline expose the same locations and are always available.
    private static string GetAndroidSdkRootPath()
    {
        var configuredRoot = EditorPrefs.GetString("AndroidSdkRoot");
        if (!EditorPrefs.GetBool("SdkUseEmbedded") && !string.IsNullOrEmpty(configuredRoot))
        {
            return configuredRoot;
        }

        try
        {
            var engineDir = BuildPipeline.GetPlaybackEngineDirectory(BuildTarget.Android, BuildOptions.None);
            return string.IsNullOrEmpty(engineDir) ? string.Empty : Path.Combine(engineDir, "SDK");
        }
        catch (System.Exception)
        {
            // No Android module installed, so there is no embedded SDK to fall back to.
            return string.Empty;
        }
    }

    private static void SetPluginCompatibility(bool enabled)
    {
        string[] searchFolders = { OculusBuildSamples.GetSamplesRootPath() };

        // Enable or Disable Android Video Plugins
        foreach (var pluginName in VideoPluginNames)
        {
            foreach (var guid in AssetDatabase.FindAssets(pluginName, searchFolders))
            {
                string pluginPath = AssetDatabase.GUIDToAssetPath(guid);
                PluginImporter pluginImporter = AssetImporter.GetAtPath(pluginPath) as PluginImporter;
                if (pluginImporter != null)
                {
                    Debug.Log($"Setting Android Compatibility for {pluginPath} to {enabled}");
                    pluginImporter.SetCompatibleWithPlatform(BuildTarget.Android, enabled);
                    pluginImporter.SaveAndReimport();
                }
            }
        }
    }

    [MenuItem("Window/Meta/Samples/Video/Enable Native Android Video Player")]
    public static void EnableNativeVideoPlayer()
    {
        // Enable video plugins
        SetPluginCompatibility(true);

        // Enable gradle build with exoplayer
        Gradle.Configuration.UseGradle();
        var template = Gradle.Configuration.OpenTemplate();
        template.AddDependency(ExoPlayerPackageName, ExoPlayerVersion);
        template.Save();

        var properties = Gradle.Configuration.OpenProperties();
        properties.SetProperty(AndroidXPropertyName, AndroidXPropertyValue);
        properties.Save();

        // Set the target sdk version to the required minimum for the NativeVideoPlayer plugin
        var currentTargetSDK = PlayerSettings.Android.targetSdkVersion;
        if (currentTargetSDK == 0)
        {
            var platformPath = Path.Combine(GetAndroidSdkRootPath(), "platforms");
            if (Directory.Exists(platformPath))
            {
                var allSubDir = Directory.GetDirectories(platformPath);
                foreach (var dir in allSubDir)
                {
                    // in this case the filename is the directory name
                    var dirName = Path.GetFileName(dir);
                    // directory format is android-29, android-30, etc.
                    if (int.TryParse(dirName.Replace("android-", ""), out var sdkValue))
                    {
                        var sdkVersion = (AndroidSdkVersions)sdkValue;
                        if (sdkVersion > currentTargetSDK)
                        {
                            currentTargetSDK = sdkVersion;
                        }
                    }
                }
            }
            else
            {
                Debug.LogError($"{platformPath} doesn't exists, the android build might not work as expected.");
            }
        }
        if (currentTargetSDK < MinimumTargetAndroidSdkVersion)
        {
            PlayerSettings.Android.targetSdkVersion = MinimumTargetAndroidSdkVersion;
            Debug.Log($"Update settings to match minimum android target API level to {MinimumTargetAndroidSdkVersion}");
        }
    }

    [MenuItem("Window/Meta/Samples/Video/Disable Native Android Video Player")]
    public static void DisableNativeVideoPlayer()
    {
        // Disable video plugins
        SetPluginCompatibility(false);

        // remove exoplayer from gradle file (leave other changes since they are potentially shared).
        if (Gradle.Configuration.IsUsingGradle())
        {
            var template = Gradle.Configuration.OpenTemplate();
            template.RemoveDependency(ExoPlayerPackageName);
            template.Save();
        }
    }
}
