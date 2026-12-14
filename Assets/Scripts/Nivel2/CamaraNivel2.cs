using UnityEngine;

namespace MonteHua
{
    // Cámara que sigue al jugador o se queda fija en la arena del jefe.
    public sealed class CamaraNivel2 : MonoBehaviour
    {
        [SerializeField] Transform objetivo = null;
        [SerializeField] float suavizado = 6f;
        [SerializeField] float alturaExtra = 1f;
        [SerializeField] float adelanto = 2.5f;
        [SerializeField] float limiteIzquierdo = -6f;
        [SerializeField] float limiteDerecho = 200f;
        [SerializeField] float limiteInferior = 2f;

        Vector3? fija;
        float mira;

        public static CamaraNivel2 Actual { get; private set; }

        void Awake() { Actual = this; }

        public void Fijar(Vector2 centro) => fija = new Vector3(centro.x, centro.y, transform.position.z);

        public void Soltar() => fija = null;

        void LateUpdate()
        {
            if (!objetivo) return;
            // Mira un poco hacia donde camina el jugador.
            var jugador = Jugador.Actual;
            if (jugador) mira = Mathf.MoveTowards(mira, jugador.Mirando * adelanto, 4f * Time.deltaTime);
            Vector3 destino = fija ?? new Vector3(
                Mathf.Clamp(objetivo.position.x + mira, limiteIzquierdo, limiteDerecho),
                Mathf.Max(limiteInferior, objetivo.position.y + alturaExtra),
                transform.position.z);
            transform.position = Vector3.Lerp(transform.position, destino, 1 - Mathf.Exp(-suavizado * Time.deltaTime));
        }
    }
}
