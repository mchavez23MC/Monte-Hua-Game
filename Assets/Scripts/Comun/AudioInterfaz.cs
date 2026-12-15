using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace MonteHua
{
    // Añade respuesta sonora al ratón y a la navegación por teclado en todas las escenas.
    [RequireComponent(typeof(Selectable))]
    public sealed class AudioInterfaz : MonoBehaviour, IPointerEnterHandler, ISelectHandler
    {
        Selectable control;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Iniciar()
        {
            SceneManager.sceneLoaded -= Conectar;
            SceneManager.sceneLoaded += Conectar;
        }

        static void Conectar(Scene escena, LoadSceneMode modo)
        {
            foreach (var raiz in escena.GetRootGameObjects())
                foreach (var boton in raiz.GetComponentsInChildren<Button>(true))
                    if (!boton.GetComponent<AudioInterfaz>()) boton.gameObject.AddComponent<AudioInterfaz>();
            if (escena.name.StartsWith("Nivel")) Sonido.Tocar("inicio", .45f);
        }

        void Responder()
        {
            if (!control) control = GetComponent<Selectable>();
            if (control.IsInteractable() && control.IsActive()) Sonido.Tocar("seleccion", .22f);
        }

        public void OnPointerEnter(PointerEventData evento) => Responder();
        public void OnSelect(BaseEventData evento) => Responder();
    }
}
