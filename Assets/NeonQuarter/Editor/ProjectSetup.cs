using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
namespace NeonQuarter.Editor
{
    [InitializeOnLoad]
    public static class ProjectSetup
    {
        private const string Stamp="ProjectSettings/NeonQuarterSetup.json";
        public const string Scene="Assets/NeonQuarter/Scenes/DragStrip.unity";
        static ProjectSetup() { EditorApplication.delayCall+=Ensure; }
        private static void Ensure()
        {
            if(EditorApplication.isCompiling || EditorApplication.isUpdating)
            { EditorApplication.delayCall+=Ensure;return; }
            if(!File.Exists(Stamp)) Configure();
        }
        [MenuItem("Neon Quarter/Configure Project")]
        public static void Configure()
        {
            Directory.CreateDirectory("Assets/NeonQuarter/Settings");
            AssetDatabase.Refresh();
            const string rendererPath="Assets/NeonQuarter/Settings/PixelRenderer.asset";
            var renderer=AssetDatabase.LoadAssetAtPath<Renderer2DData>(rendererPath);
            if(renderer==null)
            {
                renderer=ScriptableObject.CreateInstance<Renderer2DData>();
                AssetDatabase.CreateAsset(renderer,rendererPath);
            }
            ResourceReloader.ReloadAllNullIn(renderer,"Packages/com.unity.render-pipelines.universal");
            EditorUtility.SetDirty(renderer);
            const string pipelinePath="Assets/NeonQuarter/Settings/PixelPipeline.asset";
            var pipeline=AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(pipelinePath);
            if(pipeline==null){pipeline=UniversalRenderPipelineAsset.Create(renderer);AssetDatabase.CreateAsset(pipeline,pipelinePath);}
            pipeline.msaaSampleCount=1;pipeline.supportsHDR=false;pipeline.renderScale=1;
            pipeline.supportsCameraDepthTexture=false;pipeline.supportsCameraOpaqueTexture=false;
            GraphicsSettings.defaultRenderPipeline=pipeline;
            int current=QualitySettings.GetQualityLevel();
            for(int i=0;i<QualitySettings.names.Length;i++)
            {QualitySettings.SetQualityLevel(i,false);QualitySettings.renderPipeline=pipeline;QualitySettings.antiAliasing=0;QualitySettings.vSyncCount=0;}
            QualitySettings.SetQualityLevel(current,false);
            Shader sprite=Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");
            if(sprite==null)throw new InvalidOperationException("URP 2D unlit shader was not imported.");
            const string materialPath="Assets/NeonQuarter/Resources/PixelSprite.mat";
            var material=AssetDatabase.LoadAssetAtPath<Material>(materialPath);
            if(material==null){material=new Material(sprite);AssetDatabase.CreateAsset(material,materialPath);}
            PlayerSettings.companyName="NischayGames";PlayerSettings.productName="Neon Quarter";
            PlayerSettings.bundleVersion="0.1.0";PlayerSettings.colorSpace=ColorSpace.Gamma;
            PlayerSettings.defaultInterfaceOrientation=UIOrientation.LandscapeLeft;
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android,"com.nischaygames.neonquarter");
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.iOS,"com.nischaygames.neonquarter");
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android,ScriptingImplementation.IL2CPP);
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.iOS,ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures=AndroidArchitecture.ARM64;
            PlayerSettings.Android.minSdkVersion=AndroidSdkVersions.AndroidApiLevel26;
            PlayerSettings.Android.targetSdkVersion=AndroidSdkVersions.AndroidApiLevelAuto;
            PlayerSettings.iOS.targetOSVersionString="13.0";
            PlayerSettings.SetArchitecture(NamedBuildTarget.iOS,1);
            PlayerSettings.SetManagedStrippingLevel(NamedBuildTarget.Android,ManagedStrippingLevel.Low);
            PlayerSettings.SetManagedStrippingLevel(NamedBuildTarget.iOS,ManagedStrippingLevel.Low);
            var playerSettings=new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset")[0]);
            var input=playerSettings.FindProperty("activeInputHandler");
            if(input==null)throw new InvalidOperationException("Input System setting was not found.");
            input.intValue=1;playerSettings.ApplyModifiedPropertiesWithoutUndo();
            EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(Scene,true)};
            EditorUtility.SetDirty(pipeline);AssetDatabase.SaveAssets();
            File.WriteAllText(Stamp,"{\"setupVersion\":1}");
            Debug.Log("Neon Quarter project configured: URP 2D, Input System, Android ARM64/iOS IL2CPP.");
            if(!Application.isBatchMode && !EditorApplication.isPlayingOrWillChangePlaymode &&
               string.IsNullOrEmpty(EditorSceneManager.GetActiveScene().path) && !EditorSceneManager.GetActiveScene().isDirty)
                EditorSceneManager.OpenScene(Scene);
        }
    }
    public sealed class PixelImportSettings : AssetPostprocessor
    {
        private void OnPreprocessTexture()
        {
            if(!assetPath.StartsWith("Assets/NeonQuarter/Resources/Art/",StringComparison.Ordinal))return;
            var importer=(TextureImporter)assetImporter;importer.textureType=TextureImporterType.Sprite;
            importer.isReadable=assetPath.EndsWith("coupe.png")||assetPath.EndsWith("muscle.png")||assetPath.EndsWith("hatch.png");
            importer.spriteImportMode=SpriteImportMode.Single;importer.spritePixelsPerUnit=16;
            importer.filterMode=FilterMode.Point;importer.mipmapEnabled=false;importer.alphaIsTransparency=true;
            importer.textureCompression=TextureImporterCompression.Uncompressed;
            importer.wrapMode=TextureWrapMode.Clamp;importer.npotScale=TextureImporterNPOTScale.None;
        }
    }
    public sealed class BuildGuard : IPreprocessBuildWithReport
    {
        public int callbackOrder=>0;
        public void OnPreprocessBuild(BuildReport report)
        {
            ProjectSetup.Configure();
            if(report.summary.platform==BuildTarget.Android && PlayerSettings.Android.targetArchitectures!=AndroidArchitecture.ARM64)
                throw new BuildFailedException("Android ARM64 required.");
            if(!File.Exists(ProjectSetup.Scene))throw new BuildFailedException("Startup scene missing.");
            if(AssetDatabase.LoadAssetAtPath<Material>("Assets/NeonQuarter/Resources/PixelSprite.mat")==null)
                throw new BuildFailedException("Sprite material missing.");
        }
    }
}
