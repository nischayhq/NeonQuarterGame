using System;
using UnityEditor;
using UnityEngine;
namespace NeonQuarter.Editor
{
    /// <summary>Repairs textures imported before the project's postprocessor compiled.</summary>
    [InitializeOnLoad]
    public static class PhaseOneArtRepair
    {
        static PhaseOneArtRepair(){EditorApplication.delayCall+=Repair;}
        [MenuItem("Neon Quarter/Repair Pixel Artwork")]
        public static void Repair()
        {
            if(EditorApplication.isCompiling||EditorApplication.isUpdating)
            {EditorApplication.delayCall+=Repair;return;}
            if(EditorApplication.isPlayingOrWillChangePlaymode)return;
            int repaired=0;
            foreach(string guid in AssetDatabase.FindAssets("t:Texture2D",new[]{"Assets/NeonQuarter/Resources/Art"}))
            {
                string path=AssetDatabase.GUIDToAssetPath(guid);
                var importer=AssetImporter.GetAtPath(path) as TextureImporter;
                if(importer==null)continue;
                bool needsRead=path.EndsWith("coupe.png")||path.EndsWith("muscle.png")||path.EndsWith("hatch.png");
                if(importer.isReadable==needsRead && importer.textureType==TextureImporterType.Sprite && importer.spriteImportMode==SpriteImportMode.Single &&
                   importer.filterMode==FilterMode.Point && !importer.mipmapEnabled &&
                   importer.textureCompression==TextureImporterCompression.Uncompressed && Mathf.Approximately(importer.spritePixelsPerUnit,16))continue;
                importer.isReadable=needsRead;importer.textureType=TextureImporterType.Sprite;importer.spriteImportMode=SpriteImportMode.Single;
                importer.spritePixelsPerUnit=16;importer.filterMode=FilterMode.Point;importer.mipmapEnabled=false;
                importer.alphaIsTransparency=true;importer.textureCompression=TextureImporterCompression.Uncompressed;
                importer.npotScale=TextureImporterNPOTScale.None;importer.wrapMode=TextureWrapMode.Clamp;
                importer.SaveAndReimport();repaired++;
            }
            if(repaired>0)Debug.Log("Neon Quarter Phase 1: repaired "+repaired+" pixel sprites. Ready to Play.");
        }
    }
}
