using UnityEngine;

namespace MonteHua
{
    // Final del recorrido: al tocarlo, el nivel queda completado.
    [RequireComponent(typeof(Collider2D))]
    public sealed class MetaNivel : MonoBehaviour
    {
        bool usada;

        void OnTriggerEnter2D(Collider2D otro)
        {
            if (usada || !otro || !otro.GetComponent<Jugador>()) return;
            usada = true;
            Sonido.Tocar("gong");
            IntroNivel.CambiarObjetivo("¡Sendero superado!");
            Invoke(nameof(Terminar), 1.2f);
        }

        void Terminar() => GameManager.Instancia.CompletarNivel();
    }
}
