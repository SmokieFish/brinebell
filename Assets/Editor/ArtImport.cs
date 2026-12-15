using UnityEditor;

namespace Brinebell
{
    class ArtImport : AssetPostprocessor
    {
        void OnPreprocessTexture()
        {
            if(!assetPath.StartsWith("Assets/Resources/Art/"))return;
            Fix((TextureImporter)assetImporter);
        }
        public static void Fix(TextureImporter o)
        {
            o.textureType=TextureImporterType.Default;
            o.alphaIsTransparency=true;
            o.npotScale=TextureImporterNPOTScale.None;
            o.filterMode=UnityEngine.FilterMode.Point;
            o.wrapMode=UnityEngine.TextureWrapMode.Clamp;
            o.mipmapEnabled=false;
            o.textureCompression=TextureImporterCompression.Uncompressed;
        }
    }
}
