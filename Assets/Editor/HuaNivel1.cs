using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace MonteHua
{
    // Agrega el HUD común y la tarjeta de inicio a la escena del patio sin tocar lo demás.
    public static class HuaNivel1
    {
        public static void ConectarHud()
        {
            var escena = EditorSceneManager.OpenScene(HuaBase.Escenas + "Nivel1.unity");
            if (!Object.FindAnyObjectByType<Hud>())
                PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(HuaBase.RutaHud));
            if (!Object.FindAnyObjectByType<UnityEngine.EventSystems.EventSystem>()) HuaBase.Eventos();
            if (!Object.FindAnyObjectByType<Musica>()) HuaBase.Musica("Patio");
            var anterior = Object.FindAnyObjectByType<IntroNivel>();
            if (anterior) Object.DestroyImmediate(anterior.gameObject);
            HuaBase.Intro("NIVEL 1  ·  EL PATIO DEL CIRUELO",
                "Su nuevo cuerpo es débil. En el viejo patio del Monte Hua quedan nueve sellos de práctica: " +
                "romperlos es la forma más rápida de volver a sentir la espada.",
                "Rompe los 9 sellos. Desde el segundo, los sellos lanzan ondas: sáltalas o crúzalas con el dash.",
                "Rompe los 9 sellos del patio",
                "A / D  moverse      Espacio  saltar      Shift  dash\n"
                + "Clic izquierdo  tajo de espada      R  reiniciar      Esc  pausa");
            EditorSceneManager.SaveScene(escena);
        }
    }
}
