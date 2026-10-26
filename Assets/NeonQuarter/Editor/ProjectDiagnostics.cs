using System;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.UI;
namespace NeonQuarter.Editor
{
    /// <summary>Read-only configuration/runtime inspection; does not run tests or mutate saves.</summary>
    public static class ProjectDiagnostics
    {
        private static T[] SceneObjects<T>(bool includeInactive) where T:UnityEngine.Object
        {
            var inactive=includeInactive?FindObjectsInactive.Include:FindObjectsInactive.Exclude;
#if UNITY_6000_6_OR_NEWER
            return UnityEngine.Object.FindObjectsByType<T>(inactive);
#else
            return UnityEngine.Object.FindObjectsByType<T>(inactive,FindObjectsSortMode.None);
#endif
        }
        [MenuItem("Neon Quarter/Validation/Export Current Report")]
        public static void Export()
        {
            var report=new StringBuilder();int passed=0,failed=0;
            report.AppendLine("NEON QUARTER CONFIGURATION REPORT");
            report.AppendLine("UTC: "+DateTime.UtcNow.ToString("O"));
            report.AppendLine("Unity: "+Application.unityVersion+" / "+Application.platform);
            report.AppendLine("Mode: "+(EditorApplication.isPlaying?"Play Mode":"Edit Mode"));
            Action<string,bool> check=(name,ok)=>{report.AppendLine((ok?"PASS ":"FAIL ")+name);if(ok)passed++;else failed++;};
            check("Render pipeline assigned",GraphicsSettings.currentRenderPipeline!=null);
            var material=Resources.Load<Material>("PixelSprite");
            check("Pixel material with supported shader",material!=null&&material.shader!=null&&material.shader.isSupported);
            foreach(string name in new[]{"coupe","muscle","hatch","sunset","workshop","white","finish"})
            {
                var sprite=Resources.Load<Sprite>("Art/"+name);
                check("Sprite Art/"+name,sprite!=null);
                if(sprite!=null)
                {
                    check("Point filter "+name,sprite.texture.filterMode==FilterMode.Point);
                    if(name=="coupe"||name=="muscle"||name=="hatch")check("Readable car texture "+name,sprite.texture.isReadable);
                }
            }
            foreach(string name in new[]{"engine","shift","finish","afterhours"})check("Audio/"+name,Resources.Load<AudioClip>("Audio/"+name)!=null);
            var input=Resources.Load<InputActionAsset>("DragControls");check("Input action asset",input!=null);
            if(input!=null)foreach(string name in new[]{"Throttle","Brake","Clutch","Nos","ShiftUp","ShiftDown","Pause"})check("Drive/"+name,input.FindAction("Drive/"+name,false)!=null);
            check("Startup scene exists",File.Exists(ProjectSetup.Scene));
            bool enabled=false;foreach(var scene in EditorBuildSettings.scenes)if(scene.enabled&&scene.path==ProjectSetup.Scene)enabled=true;
            check("Startup scene enabled in build",enabled);
            if(EditorApplication.isPlaying)
            {
                var directors=SceneObjects<RaceDirector>(false);
                check("Exactly one race director",directors.Length==1);
                check("No startup error overlay",GameObject.Find("Startup error")==null);
                check("Race HUD present",UnityEngine.Object.FindAnyObjectByType<GameHud>()!=null);
                check("Race overlay present",UnityEngine.Object.FindAnyObjectByType<RaceOverlay>()!=null);
                if(directors.Length==1)check("Player and rival initialized",directors[0].Player!=null&&directors[0].Rival!=null&&directors[0].Player.Simulation!=null&&directors[0].Rival.Simulation!=null);
                bool unique=true;foreach(var graphic in SceneObjects<Graphic>(true))if(graphic.GetComponents<Graphic>().Length!=1)unique=false;
                check("One Graphic per UI GameObject",unique);
            }
            else report.AppendLine("NOT RUN: runtime composition/UI checks; export again in Play Mode.");
            report.AppendLine("INFO Android module available: "+BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Android,BuildTarget.Android));
            report.AppendLine("INFO iOS module available: "+BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.iOS,BuildTarget.iOS));
            report.AppendLine("NOT RUN: Unity test suite, interactive gameplay, performance profiling, Android/iOS build.");
            report.AppendLine("RESULT: "+passed+" passed / "+failed+" failed. Configuration inspection only.");
            Directory.CreateDirectory("Logs");string path=Path.GetFullPath("Logs/NeonQuarter-validation.txt");File.WriteAllText(path,report.ToString());
            Debug.Log("Neon Quarter validation report: "+path+" ("+failed+" failures)");
            if(!Application.isBatchMode)EditorUtility.RevealInFinder(path);
        }
    }
}

