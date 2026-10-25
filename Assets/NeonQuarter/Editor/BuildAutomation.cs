using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
namespace NeonQuarter.Editor
{
    public static class BuildAutomation
    {
        [MenuItem("Neon Quarter/Build/Android ARM64 AAB")]
        public static void Android()
        {
            ProjectSetup.Configure();EditorUserBuildSettings.buildAppBundle=true;
            Build(BuildTarget.Android,"Builds/Android/NeonQuarter.aab");
        }
        [MenuItem("Neon Quarter/Build/iOS Xcode Project")]
        public static void IOS()
        {
            ProjectSetup.Configure();Build(BuildTarget.iOS,"Builds/iOS");
        }
        private static void Build(BuildTarget target,string output)
        {
            if(!BuildPipeline.IsBuildTargetSupported(BuildTargetGroupFor(target),target))
                throw new BuildFailedException("Required Unity platform module unavailable: "+target);
            Directory.CreateDirectory(Path.GetDirectoryName(output));
            var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {scenes=new[]{ProjectSetup.Scene},target=target,locationPathName=output,options=BuildOptions.StrictMode});
            if(report.summary.result!=BuildResult.Succeeded)throw new BuildFailedException("Build failed: "+report.summary.result);
        }
        private static BuildTargetGroup BuildTargetGroupFor(BuildTarget target)=>target==BuildTarget.iOS?BuildTargetGroup.iOS:BuildTargetGroup.Android;
    }
}
