using UnityEngine;

namespace MonteHua
{
    // Marca el lugar al que se vuelve después de caer en púas.
    public sealed class BordeSeguro : MonoBehaviour
    {
        public static Vector2 Ultimo { get; private set; }

        public static void Marcar(Vector2 punto) => Ultimo = punto;

        void Awake()
        {
            var colision = GetComponent<Collider2D>();
            if (!colision) colision = gameObject.AddComponent<BoxCollider2D>();
            colision.isTrigger = true;
        }

        void OnTriggerEnter2D(Collider2D otro) => IntentarMarcar(otro);

        void OnTriggerStay2D(Collider2D otro) => IntentarMarcar(otro);

        void IntentarMarcar(Collider2D otro)
        {
            Jugador jugador = Jugador.Actual;
            if (!jugador || !jugador.EnSuelo) return;
            if (jugador.Colision ? otro != jugador.Colision : otro.gameObject != jugador.gameObject) return;
            Marcar(transform.position);
        }
    }
}
