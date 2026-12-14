using UnityEngine;

namespace MonteHua
{
    // Zona del nivel que enseña un control o avisa lo que viene.
    [RequireComponent(typeof(Collider2D))]
    public sealed class Cartel : MonoBehaviour
    {
        [SerializeField, TextArea] string texto = "";

        void OnTriggerEnter2D(Collider2D otro)
        {
            if (otro && otro.GetComponent<Jugador>()) IntroNivel.MostrarAviso(texto);
        }

        void OnTriggerExit2D(Collider2D otro)
        {
            if (otro && otro.GetComponent<Jugador>()) IntroNivel.OcultarAviso(texto);
        }
    }
}
