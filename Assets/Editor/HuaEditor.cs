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
        const string Scene = "Assets/Scenes/MonteHua.unity";

        [MenuItem("Monte Hua/Abrir patio")]
        public static void Open()
        {
            if(EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                EditorSceneManager.OpenScene(Scene);
        }

        [MenuItem("Monte Hua/Verificar proyecto")]
        public static void Verify()
        {
            var hero = UnityEngine.Object.FindFirstObjectByType<Patio>();
            if(!hero) throw new InvalidOperationException("Primero abre la escena MonteHua.");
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
        public static void BuildLinux()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            EditorSceneManager.OpenScene(Scene);
            Verify();
            System.IO.Directory.CreateDirectory("Builds/Linux");
            var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions{
                scenes=new[]{Scene},target=BuildTarget.StandaloneLinux64,
                locationPathName="Builds/Linux/MonteHua.x86_64",options=BuildOptions.None
            });
            if(report.summary.result!=BuildResult.Succeeded)throw new Exception("La compilación falló. Revisa la consola.");
            Debug.Log("Listo en Builds/Linux/MonteHua.x86_64");
        }
    }
}
