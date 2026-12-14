using UnityEngine;
using UnityEngine.UI;

namespace MonteHua
{
    // Barra de vida del rival azul en pantalla.
    public sealed class BarraJefe : MonoBehaviour
    {
        const string NombreFase1 = "Rival de la secta azul";
        const string NombreFase2 = "Rival de la secta azul · sin contenerse";

        [SerializeField] RivalAzul rival = null;
        [SerializeField] Image relleno = null;
        [SerializeField] Text nombre = null;
        [SerializeField] GameObject marco = null;

        void OnEnable()
        {
            if (rival)
            {
                rival.OnVidaCambiada += ActualizarVida;
                rival.OnFaseCambiada += ActualizarFase;
                ActualizarFase(rival.Fase);
            }
            else
            {
                if (nombre) nombre.text = NombreFase1;
                if (marco) marco.SetActive(false);
            }
        }

        void OnDisable()
        {
            if (!rival) return;
            rival.OnVidaCambiada -= ActualizarVida;
            rival.OnFaseCambiada -= ActualizarFase;
        }

        void ActualizarVida(int vida, int maxima)
        {
            if (relleno) relleno.fillAmount = maxima > 0 ? Mathf.Clamp01((float)vida / maxima) : 0f;
        }

        void ActualizarFase(FaseJefe fase)
        {
            switch (fase)
            {
                case FaseJefe.Dormido:
                case FaseJefe.Derrota:
                    if (marco) marco.SetActive(false);
                    break;
                case FaseJefe.Entrada:
                case FaseJefe.Fase1:
                    if (nombre) nombre.text = NombreFase1;
                    if (marco) marco.SetActive(true);
                    break;
                case FaseJefe.Fase2:
                    if (nombre) nombre.text = NombreFase2;
                    if (marco) marco.SetActive(true);
                    break;
            }
        }
    }
}
