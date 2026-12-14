using UnityEngine;

namespace MonteHua
{
    // Cierra la salida y despierta al rival azul cuando Chung Myung entra.
    public sealed class ArenaJefe : MonoBehaviour
    {
        [SerializeField] RivalAzul rival = null;
        [SerializeField] GameObject[] puertas = null;
        [SerializeField] Transform centroCamara = null;

        bool activada;

        void Awake()
        {
            CambiarPuertas(false);
        }

        void OnEnable()
        {
            if (rival) rival.OnFaseCambiada += AlCambiarFase;
        }

        void OnDisable()
        {
            if (rival) rival.OnFaseCambiada -= AlCambiarFase;
        }

        void OnTriggerEnter2D(Collider2D otro)
        {
            if (activada || !otro || !otro.GetComponent<Jugador>()) return;
            activada = true;
            CambiarPuertas(true);
            if (CamaraNivel2.Actual)
            {
                Vector2 centro = centroCamara ? (Vector2)centroCamara.position : (Vector2)transform.position;
                CamaraNivel2.Actual.Fijar(centro);
            }
            if (rival) rival.Despertar();
            if (Musica.Actual) Musica.Actual.Cambiar("Duelo");
        }

        void AlCambiarFase(FaseJefe fase)
        {
            if (fase != FaseJefe.Derrota) return;
            CambiarPuertas(false);
            if (CamaraNivel2.Actual) CamaraNivel2.Actual.Soltar();
            if (Musica.Actual) Musica.Actual.Cambiar("Acantilado");
        }

        void CambiarPuertas(bool activas)
        {
            if (puertas == null) return;
            for (int i = 0; i < puertas.Length; i++)
            {
                if (puertas[i]) puertas[i].SetActive(activas);
            }
        }
    }
}
