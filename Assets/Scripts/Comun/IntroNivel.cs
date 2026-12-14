using UnityEngine;
using UnityEngine.UI;

namespace MonteHua
{
    // Tarjeta al entrar a un nivel: historia, objetivo y controles. El juego espera hasta cerrarla.
    public sealed class IntroNivel : MonoBehaviour
    {
        [SerializeField] GameObject panel = null;
        [SerializeField] GameObject marcoObjetivo = null;
        [SerializeField] Text textoObjetivo = null;
        [SerializeField] GameObject marcoAviso = null;
        [SerializeField] Text textoAviso = null;

        static IntroNivel actual;
        float abierta;

        public static bool Abierta => actual && actual.panel && actual.panel.activeSelf;

        void Awake() => actual = this;

        void OnDestroy()
        {
            if (actual == this) actual = null;
        }

        void Start()
        {
            if (marcoObjetivo) marcoObjetivo.SetActive(false);
            if (marcoAviso) marcoAviso.SetActive(false);
            if (!panel) return;
            panel.SetActive(true);
            Time.timeScale = 0f;
        }

        // Se cierra al final del cuadro para que el clic o la tecla no ataquen ni salten.
        void LateUpdate()
        {
            if (!Abierta) return;
            abierta += Time.unscaledDeltaTime;
            if (abierta < .4f) return;
            if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0)) Cerrar();
        }

        void Cerrar()
        {
            panel.SetActive(false);
            if (marcoObjetivo) marcoObjetivo.SetActive(true);
            Time.timeScale = 1f;
            Sonido.Tocar("boton");
        }

        // Los niveles cambian el objetivo cuando avanza la partida.
        public static void CambiarObjetivo(string texto)
        {
            if (actual && actual.textoObjetivo) actual.textoObjetivo.text = texto;
        }

        // Ayuda de controles que se ve mientras el jugador está junto a un cartel.
        public static void MostrarAviso(string texto)
        {
            if (!actual || !actual.marcoAviso) return;
            actual.textoAviso.text = texto;
            actual.marcoAviso.SetActive(true);
        }

        public static void OcultarAviso(string texto)
        {
            if (actual && actual.marcoAviso && actual.textoAviso.text == texto) actual.marcoAviso.SetActive(false);
        }
    }
}
