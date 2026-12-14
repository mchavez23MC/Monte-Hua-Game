using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace MonteHua
{
    // Menú principal: historia al empezar, mapa con el progreso de los niveles, créditos y salir.
    public sealed class MenuPrincipal : MonoBehaviour
    {
        static readonly string[] Prologo =
        {
            "Hace cien años, Chung Myung, el Santo de la Espada de la Flor de Ciruelo, " +
            "subió a la cima de la Montaña de los Cien Mil y venció al Demonio Celestial.\n\nEsa misma noche cayó junto a él.",
            "Despierta cien años después en el cuerpo de un muchacho cualquiera.\n\n" +
            "La secta del Monte Hua, que antes era orgullo de las grandes sectas, ahora está pobre, olvidada y casi vacía.",
            "Chung Myung se propone una sola cosa: devolverle su gloria al Monte Hua.\n\n" +
            "Primero debe recuperar su fuerza en el patio. Después, subir el acantilado hasta la cima, " +
            "donde lo espera el campeón de una secta rival.",
        };

        static readonly string[] AlCompletar =
        {
            "El cuerpo de Chung Myung vuelve a responder. El sendero del acantilado está abierto.",
            "La cima está a la vista. El campeón de la secta azul ya lo espera en el templo.",
        };

        [SerializeField] Button botonContinuar = null;
        [SerializeField] GameObject panelCreditos = null;
        [SerializeField] GameObject panelPrincipal = null;
        [SerializeField] GameObject panelHistoria = null;
        [SerializeField] Text textoHistoria = null;
        [SerializeField] Text textoPagina = null;
        [SerializeField] GameObject panelMapa = null;
        [SerializeField] Text textoMapa = null;
        [SerializeField] Text[] estadosNiveles = new Text[0];
        [SerializeField] Button[] botonesNiveles = new Button[0];

        int pagina;

        void Start()
        {
            if (botonContinuar) botonContinuar.interactable = SistemaGuardado.HayPartida();
            if (panelCreditos) panelCreditos.SetActive(false);
            if (panelHistoria) panelHistoria.SetActive(false);
            if (panelMapa) panelMapa.SetActive(false);

            var juego = GameManager.Instancia;
            if (juego.AbrirMapa)
            {
                juego.AbrirMapa = false;
                MostrarMapa();
            }
        }

        void Update()
        {
            if (panelCreditos && panelCreditos.activeSelf && Input.GetKeyDown(KeyCode.Escape)) MostrarCreditos(false);
            else if (panelHistoria && panelHistoria.activeSelf)
            {
                if (Input.GetKeyDown(KeyCode.Escape)) MostrarMapa();
                else if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return)) SiguientePagina();
            }
            else if (panelMapa && panelMapa.activeSelf && Input.GetKeyDown(KeyCode.Escape)) VolverAlMenu();
        }

        public void Jugar()
        {
            Sonido.Tocar("boton");
            GameManager.Instancia.NuevaPartida();
            pagina = 0;
            MostrarPagina();
        }

        public void Continuar()
        {
            Sonido.Tocar("boton");
            if (GameManager.Instancia.Continuar()) MostrarMapa();
            else if (botonContinuar) botonContinuar.interactable = false;
        }

        public void SiguientePagina()
        {
            Sonido.Tocar("boton");
            pagina++;
            if (pagina < Prologo.Length) MostrarPagina();
            else MostrarMapa();
        }

        void MostrarPagina()
        {
            Mostrar(panelHistoria);
            if (textoHistoria) textoHistoria.text = Prologo[pagina];
            if (textoPagina) textoPagina.text = (pagina + 1) + " / " + Prologo.Length + "     Clic, Espacio o Enter para seguir  ·  Esc para saltar";
        }

        void MostrarMapa()
        {
            Mostrar(panelMapa);
            var juego = GameManager.Instancia;
            for (int i = 0; i < botonesNiveles.Length; i++)
            {
                bool abierto = juego.NivelAbierto(i);
                var registro = juego.Inventario.Registros.Where(r => r.nivel == i + 1).ToList();
                if (botonesNiveles[i]) botonesNiveles[i].gameObject.SetActive(abierto);
                if (i < estadosNiveles.Length && estadosNiveles[i])
                    estadosNiveles[i].text = registro.Count > 0
                        ? "Completado\n" + Formato.Tiempo(registro[0].tiempo) + "  ·  " + registro[0].puntaje + " pts"
                        : abierto ? "Disponible" : "Bloqueado\nCompleta el nivel anterior";
            }

            if (!textoMapa) return;
            int ultimo = juego.UltimoCompletado;
            if (ultimo >= 0 && ultimo < AlCompletar.Length)
                textoMapa.text = "¡Nivel " + (ultimo + 1) + " completado!   " + AlCompletar[ultimo];
            else if (juego.Desbloqueado >= GameManager.TotalNiveles)
                textoMapa.text = "Completaste el camino del Monte Hua. Puedes repetir cualquier nivel para mejorar tu tiempo.";
            else
                textoMapa.text = "Elige el siguiente paso del camino.   Puntaje total: " + juego.Puntaje;
        }

        public void EntrarNivel(int indice)
        {
            Sonido.Tocar("boton");
            GameManager.Instancia.EntrarNivel(indice);
        }

        public void VolverAlMenu()
        {
            Sonido.Tocar("boton");
            Mostrar(panelPrincipal);
            if (botonContinuar) botonContinuar.interactable = SistemaGuardado.HayPartida();
        }

        public void MostrarCreditos(bool visible)
        {
            Sonido.Tocar("boton");
            if (panelCreditos) panelCreditos.SetActive(visible);
        }

        void Mostrar(GameObject panel)
        {
            if (panelPrincipal) panelPrincipal.SetActive(panel == panelPrincipal);
            if (panelHistoria) panelHistoria.SetActive(panel == panelHistoria);
            if (panelMapa) panelMapa.SetActive(panel == panelMapa);
        }

        public void Salir()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
