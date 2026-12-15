using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Build.Reporting;
using System;
using System.Linq;

namespace MonteHua
{
    public static class HuaEditor
    {
        const string Scene = "Assets/Scenes/Nivel1.unity";

        [MenuItem("Monte Hua/Abrir patio")]
        public static void Open()
        {
            if(EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                EditorSceneManager.OpenScene(Scene);
        }

        [MenuItem("Monte Hua/Verificar proyecto")]
        public static void Verify()
        {
            var hero = UnityEngine.Object.FindAnyObjectByType<Patio>();
            if(!hero) throw new InvalidOperationException("Primero abre la escena Nivel1.");
            var data = new SerializedObject(hero);
            if(!data.FindProperty("stageCamera").objectReferenceValue)
                throw new InvalidOperationException("Falta la cámara del patio.");
            var sprites=data.FindProperty("frames");
            if(sprites.arraySize!=126)throw new InvalidOperationException("Se esperaban 126 dibujos.");
            for(int i=0;i<sprites.arraySize;i++){
                var s=sprites.GetArrayElementAtIndex(i).objectReferenceValue as Sprite;
                if(!s || s.rect.width!=704 || s.rect.height!=560 || Vector2.Distance(s.pivot,new Vector2(352,20))>.1f)
                    throw new InvalidOperationException("Revisar dibujo o pivote en el índice "+i);
            }
            Debug.Log("Monte Hua · 126 sprites y cámara verificados.");
        }

        [MenuItem("Monte Hua/Compilar para Linux")]
        public static void BuildLinux() => Build(BuildTarget.StandaloneLinux64, "Builds/Linux/MonteHua.x86_64");

        // Genera el .exe y un .zip listo para entregar.
        [MenuItem("Monte Hua/Compilar para Windows")]
        public static void BuildWindows()
        {
            if (!Build(BuildTarget.StandaloneWindows64, "Builds/Windows/MonteHua.exe")) return;
            const string zip = "Builds/MonteHua-Windows.zip";
            if (System.IO.File.Exists(zip)) System.IO.File.Delete(zip);
            System.IO.Compression.ZipFile.CreateFromDirectory("Builds/Windows", zip);
            Debug.Log("Listo en " + zip);
        }

        static bool Build(BuildTarget target, string path)
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return false;
            EditorSceneManager.OpenScene(Scene);
            Verify();
            var scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
            var audio = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/AudioManager.asset")[0]);
            if (audio.FindProperty("m_DisableAudio").boolValue)
                throw new InvalidOperationException("El audio del proyecto está desactivado.");
            foreach (var escena in scenes)
            {
                EditorSceneManager.OpenScene(escena);
                if (UnityEngine.Object.FindObjectsByType<AudioListener>(FindObjectsSortMode.None).Count(l => l.isActiveAndEnabled) != 1)
                    throw new InvalidOperationException("Se requiere un AudioListener activo en " + escena);
            }
            EditorSceneManager.OpenScene(Scene);
            System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(path));
            var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions{
                scenes=scenes,target=target,locationPathName=path,options=BuildOptions.None
            });
            if(report.summary.result!=BuildResult.Succeeded)throw new Exception("La compilación falló. Revisa la consola.");
            Debug.Log("Listo en "+path);
            return true;
        }
    }
}
