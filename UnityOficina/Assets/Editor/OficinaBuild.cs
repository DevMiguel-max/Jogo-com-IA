using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using Oficina;

public static class OficinaBuild
{
    const string Scene = "Assets/Scenes/Oficina.unity";

    [MenuItem("Oficina/Verificar projeto")]
    public static void Validate()
    {
        var root = Path.Combine(Application.dataPath,"Resources");
        var files = Directory.GetFiles(root, "*.bytes", SearchOption.AllDirectories);
        if(files.Length!=68) throw new BuildFailedException("Verifique os 68 modelos");
        if(!Resources.Load<Shader>("Workshop") || !Shader.Find("Standard"))
            throw new BuildFailedException("Shaders ausentes");
        var state=new State();
        Catalog.Fill(state);
        var copy=JsonUtility.FromJson<State>(JsonUtility.ToJson(state));
        if(!Validation.Valid(copy)) throw new BuildFailedException("Falha na persistência");
        var scene = UnityEngine.SceneManagement.SceneManager.GetSceneByPath(Scene);
        bool opened = !scene.isLoaded;
        if(opened) scene=EditorSceneManager.OpenScene(Scene,OpenSceneMode.Additive);
        var stage = new GameObject("Verificação");
        try
        {
            var roots=scene.GetRootGameObjects();
            if(roots.Length!=1||!roots[0].GetComponent<Game>())
                throw new BuildFailedException("Confira a cena e o vínculo de Game.cs");
            foreach(var path in files)
                Art.Model(stage.transform,Path.ChangeExtension(path.Substring(root.Length+1),null).Replace('\\','/'),Vector3.zero);
        }
        finally
        {
            UnityEngine.Object.DestroyImmediate(stage);
            if(opened) EditorSceneManager.CloseScene(scene,true);
        }
        Debug.Log("Oficina 07 • cena, modelos e save verificados");
    }

    [MenuItem("Oficina/Gerar APK")]
    public static void Android()
    {
        if(EditorUserBuildSettings.activeBuildTarget!=BuildTarget.Android ||
            !BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Android,BuildTarget.Android))
            throw new BuildFailedException("Ative Android Build Support e selecione o perfil Android.");
        Validate();
        EditorUserBuildSettings.buildAppBundle=false;
        EditorUserBuildSettings.exportAsGoogleAndroidProject=false;
        PlayerSettings.Android.targetArchitectures=AndroidArchitecture.ARMv7|AndroidArchitecture.ARM64;
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android,ScriptingImplementation.IL2CPP);
        PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android,false);
        PlayerSettings.SetGraphicsAPIs(BuildTarget.Android,new[]{GraphicsDeviceType.OpenGLES3});
        PlayerSettings.defaultInterfaceOrientation=UIOrientation.LandscapeLeft;
        var folder=Path.GetFullPath(Path.Combine(Application.dataPath,"../../BuildsUnity"));
        Directory.CreateDirectory(folder);
        var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions {
            scenes=new[]{Scene}, locationPathName=Path.Combine(folder,"Oficina-Unity.apk"),
            target=BuildTarget.Android, options=BuildOptions.StrictMode
        });
        if(report.summary.result!=BuildResult.Succeeded)
            throw new BuildFailedException("Exportação falhou, veja o log da Unity.");
        Debug.Log(report.summary.outputPath);
    }
}
