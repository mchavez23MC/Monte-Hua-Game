using UnityEngine;
using UnityEngine.UI;

namespace MonteHua
{
    // Marcador común de los niveles; se actualiza con los eventos del GameManager.
    public sealed class Hud : MonoBehaviour
    {
        [SerializeField] Text textoVidas = null;
        [SerializeField] Text textoPuntaje = null;
        [SerializeField] Text textoTiempo = null;
        [SerializeField] GameObject panelDerrota = null;
        [SerializeField] GameObject panelPausa = null;
        [SerializeField] GameObject marcoQi = null;
        [SerializeField] Image barraQi = null;
        [SerializeField] Image[] iconosVidas = new Image[0];
        [SerializeField] Sprite vidaLlena = null;
        [SerializeField] Sprite vidaVacia = null;

        GameManager juego;

        void OnEnable()
        {
            juego = GameManager.Instancia;
            juego.OnVidasCambiadas += MostrarVidas;
            juego.OnPuntajeCambiado += MostrarPuntaje;
            juego.OnGameOver += MostrarDerrota;
            juego.OnQiCambiado += MostrarQi;
            if (marcoQi) marcoQi.SetActive(false);
            MostrarVidas(juego.Vidas);
            MostrarPuntaje(juego.Puntaje);
            if (panelDerrota) panelDerrota.SetActive(false);
            if (panelPausa) panelPausa.SetActive(false);
            // El patio tiene su propia pausa.
            pausaPropia = FindAnyObjectByType<Patio>();
        }

        bool pausaPropia;

        void OnDisable()
        {
            if (!GameManager.Existe) return;
            juego.OnVidasCambiadas -= MostrarVidas;
            juego.OnPuntajeCambiado -= MostrarPuntaje;
            juego.OnGameOver -= MostrarDerrota;
            juego.OnQiCambiado -= MostrarQi;
        }

        void Update()
        {
            if (textoTiempo) textoTiempo.text = Formato.Tiempo(juego.TiempoNivel);
            if (panelDerrota && panelDerrota.activeSelf)
            {
                if (Input.GetKeyDown(KeyCode.Return)) Reintentar();
                else if (Input.GetKeyDown(KeyCode.Escape)) IrAlMenu();
            }
            else if (!pausaPropia && panelPausa && !IntroNivel.Abierta && Input.GetKeyDown(KeyCode.Escape))
                Pausar(!panelPausa.activeSelf);
        }

        void MostrarVidas(int vidas)
        {
            // Con íconos cada vida es una flor; si no, se escribe con corazones.
            if (iconosVidas.Length > 0)
            {
                for (int i = 0; i < iconosVidas.Length; i++)
                    if (iconosVidas[i]) iconosVidas[i].sprite = i < vidas ? vidaLlena : vidaVacia;
                if (textoVidas) textoVidas.text = "Vidas";
                return;
            }
            if (textoVidas) textoVidas.text = "Vidas  " + new string('♥', vidas) + new string('·', GameManager.VidasMaximas - vidas);
        }

        void MostrarPuntaje(int puntaje)
        {
            if (textoPuntaje) textoPuntaje.text = "Puntaje  " + puntaje;
        }

        // Solo aparece en los niveles que usan Qi.
        void MostrarQi(int qi, int maximo)
        {
            if (marcoQi) marcoQi.SetActive(true);
            if (barraQi) barraQi.fillAmount = maximo > 0 ? (float)qi / maximo : 0f;
        }

        void MostrarDerrota()
        {
            if (panelDerrota) panelDerrota.SetActive(true);
        }

        public void Pausar(bool pausar)
        {
            if (!panelPausa) return;
            Sonido.Tocar(pausar ? "pausa" : "continuar", .6f);
            panelPausa.SetActive(pausar);
            Time.timeScale = pausar ? 0f : 1f;
        }

        public void Continuar() => Pausar(false);

        public void Reintentar() { Sonido.Tocar("boton", .6f); juego.ReintentarNivel(); }
        public void IrAlMenu() { Sonido.Tocar("boton", .6f); juego.IrAlMenu(); }
    }
}
