using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Ryugeki.EditorTools
{
    /// <summary>
    /// Builds a test APK (the Android app file) for a phone.
    /// Use the menu Ryugeki > Build Test APK, or run it from the command line with
    /// -executeMethod Ryugeki.EditorTools.AndroidBuild.BuildDevelopmentApk
    /// </summary>
    public static class AndroidBuild
    {
        // The Builds folder is ignored by Git.
        private const string OutputPath = "Builds/ryugeki-dev.apk";

        [MenuItem("Ryugeki/Build Test APK", priority = 100)]
        public static void BuildDevelopmentApk()
        {
            string[] scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
            if (scenes.Length == 0)
                throw new BuildFailedException("[Ryugeki] No scenes in the build list. Run Ryugeki > Build Fight Test Scene first.");

            Directory.CreateDirectory(Path.GetDirectoryName(OutputPath));

            // Phones install APK files. The Play Store wants an AAB, which we set up in Phase 13.
            EditorUserBuildSettings.buildAppBundle = false;

            BuildReport report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = OutputPath,
                targetGroup = BuildTargetGroup.Android,
                target = BuildTarget.Android,
                // Development builds show the FPS counter and send detailed logs to Logcat.
                options = BuildOptions.Development
            });

            // Throwing makes a command-line build exit with an error instead of looking successful.
            if (report.summary.result != BuildResult.Succeeded)
                throw new BuildFailedException($"[Ryugeki] Build {report.summary.result}: {report.summary.totalErrors} error(s).");

            Debug.Log($"[Ryugeki] APK ready: {Path.GetFullPath(OutputPath)}");
        }
    }
}
