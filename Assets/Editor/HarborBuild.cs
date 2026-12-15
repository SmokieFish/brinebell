using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Brinebell
{
    public static class HarborBuild
    {
        const string level="Assets/Harbor.unity";
        [MenuItem("Brinebell/Run checks")]
        public static void Check()
        {
            Debug.Log(IslandChecks.Run());
            Debug.Log(PlayChecks.Run());
        }
        [MenuItem("Brinebell/Prepare harbor scene")]
        public static void Setup()
        {
            foreach(var file in Directory.GetFiles("Assets/Resources/Art","*.png"))
            {
                var asset=AssetImporter.GetAtPath(file.Replace('\\','/')) as TextureImporter;
                if(asset==null) continue;
                if(asset.mipmapEnabled || asset.filterMode!=FilterMode.Point || asset.textureCompression!=TextureImporterCompression.Uncompressed || asset.npotScale!=TextureImporterNPOTScale.None){
                    ArtImport.Fix(asset);asset.SaveAndReimport();
                }
            }
            PlayerSettings.companyName="Gullpost";
            PlayerSettings.productName="Brinebell";
            PlayerSettings.defaultScreenWidth=1280; PlayerSettings.defaultScreenHeight=720;
            PlayerSettings.fullScreenMode=FullScreenMode.Windowed;
            PlayerSettings.resizableWindow=true;
            PlayerSettings.insecureHttpOption=InsecureHttpOption.AlwaysAllowed;
            PlayerSettings.SplashScreen.show=false;
            var icon=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/BrinebellIcon.png");
            if(icon!=null){
                var target=UnityEditor.Build.NamedBuildTarget.Unknown;
                var required=PlayerSettings.GetIconSizes(target,IconKind.Any);
                if(required.Length>0)PlayerSettings.SetIcons(target,Array.ConvertAll(required,_=>icon),IconKind.Any);
            }
            if(!File.Exists(level)){
                bool batch=Application.isBatchMode;
                if(!batch && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) throw new OperationCanceledException();
                var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
                var go=new GameObject("潮铃农场",typeof(BrinebellGame));
                EditorSceneManager.SaveScene(scene,level);
            }
            EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(level,true)};
            AssetDatabase.SaveAssets();
        }
        [MenuItem("Brinebell/Build Windows")]
        public static void Build()
        {
            Check();Setup();
            var outdir=Environment.GetEnvironmentVariable("BRINEBELL_BUILD_DIR");
            if(string.IsNullOrEmpty(outdir))outdir="Build";
            Directory.CreateDirectory(outdir);
            var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions{
                scenes=new[]{level},target=BuildTarget.StandaloneWindows64,
                locationPathName=Path.Combine(outdir,"Brinebell.exe"),
                options=BuildOptions.None});
            if(report.summary.result!=BuildResult.Succeeded)throw new Exception("Windows 构建失败。"+report.summary.result);
            Debug.Log("潮铃农场 · Windows 构建完成。");
        }
    }
}
