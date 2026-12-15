using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace MonteHua
{
    // Estado global de la partida: vidas, puntaje, inventario y paso entre escenas.
    public sealed class GameManager : MonoBehaviour
    {
        public const int VidasMaximas = 5;
        public const string EscenaMenu = "Menu";
        public const string EscenaFinal = "Final";
        static readonly string[] niveles = { "Nivel1", "Nivel2", "Nivel3" };
        public static int TotalNiveles => niveles.Length;

        static GameManager instancia;

        // Si se abre un nivel directo desde el editor, el gestor se crea solo.
        public static GameManager Instancia
        {
            get
            {
                if (!instancia) new GameObject("GameManager").AddComponent<GameManager>();
                return instancia;
            }
        }

        public static bool Existe => instancia;

        public event Action<int> OnVidasCambiadas;
        public event Action<int> OnPuntajeCambiado;
        public event Action OnGameOver;
        public event Action<int, int> OnQiCambiado;

        int vidas = VidasMaximas;
        int puntaje;
        int puntajeAlEntrar;
        int vidasAlEntrar = VidasMaximas;

        public Inventario Inventario { get; } = new Inventario();
        public int NivelActual { get; private set; } = -1;

        // Hasta qué nivel llegó la partida: 0 es el primero; TotalNiveles si ya terminó todo.
        public int Desbloqueado { get; private set; }

        // Para que el menú abra el mapa al volver de un nivel terminado.
        public int UltimoCompletado { get; private set; } = -1;
        public bool AbrirMapa { get; set; }
        public float TiempoNivel { get; private set; }
        public bool EnJuego { get; private set; }

        // Altar donde se guardó por última vez en el nivel actual; -1 si ninguno.
        public int PuntoGuardado { get; private set; } = -1;

        public int Vidas
        {
            get => vidas;
            private set
            {
                int nuevas = Mathf.Clamp(value, 0, VidasMaximas);
                if (nuevas == vidas) return;
                vidas = nuevas;
                OnVidasCambiadas?.Invoke(vidas);
            }
        }

        public int Puntaje
        {
            get => puntaje;
            private set
            {
                int nuevo = Mathf.Max(0, value);
                if (nuevo == puntaje) return;
                puntaje = nuevo;
                OnPuntajeCambiado?.Invoke(puntaje);
            }
        }

        void Awake()
        {
            if (instancia && instancia != this)
            {
                Destroy(gameObject);
                return;
            }
            instancia = this;
            DontDestroyOnLoad(gameObject);
            SceneManager.sceneLoaded += AlCargarEscena;
            AlCargarEscena(SceneManager.GetActiveScene(), LoadSceneMode.Single);
        }

        void OnDestroy()
        {
            if (instancia != this) return;
            SceneManager.sceneLoaded -= AlCargarEscena;
            instancia = null;
        }

        void Update()
        {
            if (EnJuego) TiempoNivel += Time.deltaTime;
        }

        void AlCargarEscena(Scene escena, LoadSceneMode modo)
        {
            Time.timeScale = 1f;
            NivelActual = Array.IndexOf(niveles, escena.name);
            EnJuego = NivelActual >= 0;
            TiempoNivel = 0f;
            puntajeAlEntrar = puntaje;
            vidasAlEntrar = vidas;
        }

        public void SumarPuntaje(int cantidad)
        {
            if (cantidad > 0) Puntaje += cantidad;
        }

        public void SumarVida(int cantidad)
        {
            if (cantidad > 0) Vidas += cantidad;
        }

        public void PerderVida(int cantidad)
        {
            if (!EnJuego || cantidad <= 0) return;
            Vidas -= cantidad;
            if (Vidas == 0) GameOver();
        }

        public void CurarTodo()
        {
            Vidas = VidasMaximas;
        }

        // El nivel avisa del Qi del jugador y el HUD lo muestra.
        public void InformarQi(int qi, int maximo)
        {
            OnQiCambiado?.Invoke(qi, maximo);
        }

        public void GuardarEnAltar(int punto)
        {
            if (!EnJuego) return;
            PuntoGuardado = punto;
            puntajeAlEntrar = Puntaje;
            vidasAlEntrar = Vidas;
            Guardar(punto);
        }

        public void Recoger(string objeto, int cantidad = 1)
        {
            Inventario.Agregar(objeto, cantidad);
        }

        public void GameOver()
        {
            if (!EnJuego) return;
            EnJuego = false;
            Sonido.Tocar("derrota", .8f);
            OnGameOver?.Invoke();
        }

        void Guardar(int punto = -1)
        {
            SistemaGuardado.Guardar(new DatosPartida(Desbloqueado, Mathf.Max(1, Vidas), Puntaje, Inventario)
                { punto = punto, nivelPunto = NivelActual });
        }

        // Empieza desde cero: borra el progreso y deja solo el primer nivel abierto.
        public void NuevaPartida()
        {
            Inventario.Limpiar();
            Vidas = VidasMaximas;
            Puntaje = 0;
            PuntoGuardado = -1;
            Desbloqueado = 0;
            UltimoCompletado = -1;
            NivelActual = -1;
            Guardar();
        }

        // Lee la partida guardada para mostrar el mapa con el progreso.
        public bool Continuar()
        {
            DatosPartida datos = SistemaGuardado.Cargar();
            if (datos == null) return false;
            Inventario.Cargar(datos);
            Vidas = datos.vidas;
            Puntaje = datos.puntaje;
            Desbloqueado = Mathf.Clamp(datos.nivel, 0, niveles.Length);
            UltimoCompletado = -1;
            return true;
        }

        public bool NivelAbierto(int indice) => indice >= 0 && indice < niveles.Length && indice <= Desbloqueado;

        // Entra a un nivel desde el mapa con la vida llena; si hay un altar guardado en ese nivel, sale de ahí.
        public void EntrarNivel(int indice)
        {
            if (!NivelAbierto(indice)) return;
            DatosPartida datos = SistemaGuardado.Cargar();
            PuntoGuardado = datos != null && datos.nivelPunto == indice ? datos.punto : -1;
            Vidas = VidasMaximas;
            SceneManager.LoadScene(niveles[indice]);
        }

        // Vuelve a empezar el nivel, o desde el último altar con la vida llena.
        public void ReintentarNivel()
        {
            Vidas = PuntoGuardado >= 0 ? VidasMaximas : Mathf.Max(1, vidasAlEntrar);
            Puntaje = puntajeAlEntrar;
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

        public void CompletarNivel()
        {
            if (NivelActual < 0) return;
            EnJuego = false;
            Sonido.Tocar("victoria", .8f);
            Inventario.Registrar(new RegistroNivel(NivelActual + 1, Puntaje - puntajeAlEntrar, TiempoNivel));
            int siguiente = NivelActual + 1;
            UltimoCompletado = NivelActual;
            Desbloqueado = Mathf.Max(Desbloqueado, siguiente);
            PuntoGuardado = -1;
            NivelActual = -1;
            Guardar();
            if (siguiente < niveles.Length)
            {
                AbrirMapa = true;
                SceneManager.LoadScene(EscenaMenu);
            }
            else SceneManager.LoadScene(EscenaFinal);
        }

        // Desde un nivel se vuelve al mapa; desde el final, al menú principal.
        public void IrAlMenu()
        {
            AbrirMapa = NivelActual >= 0;
            UltimoCompletado = -1;
            SceneManager.LoadScene(EscenaMenu);
        }
    }
}
