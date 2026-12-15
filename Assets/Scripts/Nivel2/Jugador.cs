using System.Collections;
using UnityEngine;

namespace MonteHua
{
    // Chung Myung con física 2D: movimiento, Qi, daño y reaparición.
    [RequireComponent(typeof(Rigidbody2D), typeof(SpriteRenderer))]
    public sealed class Jugador : MonoBehaviour, IDaniable
    {
        public const int QiMaximo = 6;
        public const int CostoCurar = 3;

        static readonly int[] cuadrosCurar = { 1, 33, 34, 35 };

        [SerializeField] HojaSprites hoja = null;
        [SerializeField] LayerMask capaSuelo = 0;
        [SerializeField] float velocidad = 5.5f;
        [SerializeField] float aceleracion = 45f;
        [SerializeField] float velocidadSalto = 9.5f;
        [SerializeField] float tiempoCoyote = 0.1f;
        [SerializeField] float tiempoBufferSalto = 0.12f;
        [SerializeField] float velocidadDash = 14f;
        [SerializeField] float duracionDash = 0.22f;
        [SerializeField] float recargaDash = 0.6f;
        [SerializeField] float tiempoCurar = 0.9f;
        [SerializeField] float velocidadRebote = 10f;
        [SerializeField] float duracionHerido = 0.3f;
        [SerializeField] float duracionInmunidad = 1.05f;
        [SerializeField] Vector2 empujeGolpe = new Vector2(6f, 5f);
        [SerializeField] float duracionTajo = 0.25f;
        [SerializeField] float alturaCaida = -12f;
        [SerializeField] Vector2 cajaSuelo = new Vector2(0.7f, 0.12f);
        [SerializeField] float desplazamientoSuelo = -0.02f;

        Rigidbody2D cuerpo;
        SpriteRenderer dibujo;
        float gravedadBase;
        int eje;
        bool soltoSalto;
        bool quiereDash;
        bool dashAireUsado;
        bool curando;
        bool derrotado;
        int direccionTajo;
        float coyote;
        float bufferSalto;
        float tiempoDash;
        float tiempoRecargaDash;
        float tiempoCurando;
        float tiempoHerido;
        float tiempoTajo;
        float tiempoGuardia;
        float tiempoEstado;
        float distancia;
        float xAnterior;
        Coroutine corrutinaInmunidad;

        public static Jugador Actual { get; private set; }

        public EstadoJugador Estado { get; private set; }
        public int Mirando { get; private set; } = 1;
        public bool EnSuelo { get; private set; }
        public bool Inmune { get; private set; }
        public int Qi { get; private set; }
        public int Vida => GameManager.Instancia.Vidas;
        public HojaSprites Hoja => hoja;
        public Collider2D Colision { get; private set; }

        void Awake()
        {
            Actual = this;
            Colision = GetComponent<Collider2D>();
            cuerpo = GetComponent<Rigidbody2D>();
            dibujo = GetComponent<SpriteRenderer>();
            gravedadBase = cuerpo.gravityScale;
            xAnterior = transform.position.x;
        }

        void Start()
        {
            BordeSeguro.Marcar(transform.position);
            GameManager.Instancia.InformarQi(Qi, QiMaximo);
        }

        void OnDestroy()
        {
            if (Actual == this) Actual = null;
        }

        void Update()
        {
            if (derrotado)
            {
                Animar();
                return;
            }
            if (Time.timeScale <= 0f) return;

            float dt = Time.deltaTime;
            tiempoTajo = Mathf.Max(0f, tiempoTajo - dt);
            tiempoGuardia = Mathf.Max(0f, tiempoGuardia - dt);
            tiempoEstado += dt;

            LeerTeclas(dt);
            ActualizarEstado();
            Animar();
        }

        void FixedUpdate()
        {
            if (derrotado)
            {
                Vector2 parada = cuerpo.linearVelocity;
                parada.x = 0f;
                cuerpo.linearVelocity = parada;
                return;
            }

            float dt = Time.fixedDeltaTime;
            RevisarSuelo();

            if (EnSuelo)
            {
                coyote = tiempoCoyote;
                if (tiempoDash <= 0f) dashAireUsado = false;
            }
            else
            {
                coyote = Mathf.Max(0f, coyote - dt);
            }

            tiempoRecargaDash = Mathf.Max(0f, tiempoRecargaDash - dt);

            if (tiempoHerido > 0f)
            {
                tiempoHerido = Mathf.Max(0f, tiempoHerido - dt);
                soltoSalto = false;
                quiereDash = false;
            }
            else if (tiempoDash > 0f)
            {
                tiempoDash -= dt;
                cuerpo.linearVelocity = new Vector2(Mirando * velocidadDash, 0f);
                if (tiempoDash <= 0f)
                {
                    TerminarDash();
                    cuerpo.linearVelocity = new Vector2(eje * velocidad, 0f);
                }
                soltoSalto = false;
                quiereDash = false;
            }
            else
            {
                if (quiereDash && tiempoRecargaDash <= 0f && (EnSuelo || !dashAireUsado))
                {
                    IniciarDash();
                }
                else
                {
                    Mover(dt);
                }
                quiereDash = false;
            }

            bufferSalto = Mathf.Max(0f, bufferSalto - dt);

            if (transform.position.y < alturaCaida)
                Reaparecer(BordeSeguro.Ultimo, 1);
        }

        void LeerTeclas(float dt)
        {
            int izquierda = Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow) ? 1 : 0;
            int derecha = Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow) ? 1 : 0;
            eje = derecha - izquierda;

            if (eje != 0 && tiempoTajo <= 0f && tiempoDash <= 0f && tiempoHerido <= 0f && !curando)
                Mirando = eje;

            if (Input.GetKeyDown(KeyCode.Space)) bufferSalto = tiempoBufferSalto;
            if (Input.GetKeyUp(KeyCode.Space)) soltoSalto = true;
            // Shift es el dash; L y X quedan como teclas alternas.
            if (Input.GetKeyDown(KeyCode.LeftShift) || Input.GetKeyDown(KeyCode.RightShift)
                || Input.GetKeyDown(KeyCode.L) || Input.GetKeyDown(KeyCode.X)) quiereDash = true;

            ActualizarCuracion(dt);
        }

        void ActualizarCuracion(float dt)
        {
            bool quieto = eje == 0 && Mathf.Abs(cuerpo.linearVelocity.x) < 0.25f;
            bool puedeCurar = EnSuelo && quieto && tiempoDash <= 0f && tiempoHerido <= 0f && tiempoTajo <= 0f
                && Qi >= CostoCurar && Vida < GameManager.VidasMaximas;

            // Como en Hollow Knight: mantener clic derecho concentra el Qi y cura.
            if (puedeCurar && (Input.GetMouseButton(1) || Input.GetKey(KeyCode.K)))
            {
                curando = true;
                tiempoCurando += dt;
                if (tiempoCurando >= tiempoCurar)
                {
                    tiempoCurando = 0f;
                    Qi = Mathf.Max(0, Qi - CostoCurar);
                    GameManager.Instancia.InformarQi(Qi, QiMaximo);
                    GameManager.Instancia.SumarVida(1);
                    Sonido.Tocar("curar");
                    if (Qi < CostoCurar || Vida >= GameManager.VidasMaximas) curando = false;
                }
            }
            else
            {
                CancelarCura();
            }
        }

        float relojPasos;

        void RevisarSuelo()
        {
            Vector2 centro = (Vector2)transform.position + new Vector2(0f, desplazamientoSuelo);
            bool antesEnSuelo = EnSuelo;
            EnSuelo = Physics2D.OverlapBox(centro, cajaSuelo, 0f, capaSuelo) != null;
            if (EnSuelo && !antesEnSuelo && cuerpo.linearVelocity.y < -1.5f)
                Sonido.Tocar("aterrizar", .4f);
            if (EnSuelo && tiempoDash <= 0f && tiempoHerido <= 0f && Mathf.Abs(cuerpo.linearVelocity.x) > .5f)
            {
                relojPasos += Time.fixedDeltaTime;
                if (relojPasos >= .3f) { Sonido.Paso(); relojPasos %= .3f; }
            }
            else relojPasos = 0f;
        }

        void Mover(float dt)
        {
            Vector2 vel = cuerpo.linearVelocity;
            float objetivoX = curando ? 0f : eje * velocidad;
            vel.x = Mathf.MoveTowards(vel.x, objetivoX, aceleracion * dt);

            if (bufferSalto > 0f && coyote > 0f)
            {
                CancelarCura();
                vel.y = velocidadSalto;
                bufferSalto = 0f;
                coyote = 0f;
                Sonido.Tocar("salto", .5f);
            }

            if (soltoSalto)
            {
                soltoSalto = false;
                if (vel.y > 0f) vel.y *= 0.5f;
            }

            cuerpo.linearVelocity = vel;
        }

        void IniciarDash()
        {
            if (eje != 0 && tiempoTajo <= 0f) Mirando = eje;
            CancelarCura();
            tiempoTajo = 0f;
            tiempoDash = duracionDash;
            tiempoRecargaDash = recargaDash;
            if (!EnSuelo) dashAireUsado = true;
            Sonido.Tocar("dash", .6f);
            cuerpo.gravityScale = 0f;
            cuerpo.linearVelocity = new Vector2(Mirando * velocidadDash, 0f);
        }

        void TerminarDash()
        {
            tiempoDash = 0f;
            if (cuerpo) cuerpo.gravityScale = gravedadBase;
        }

        void CancelarCura()
        {
            curando = false;
            tiempoCurando = 0f;
        }

        void ActualizarEstado()
        {
            EstadoJugador siguiente;
            if (tiempoHerido > 0f) siguiente = EstadoJugador.Herido;
            else if (tiempoDash > 0f) siguiente = EstadoJugador.Dash;
            else if (curando) siguiente = EstadoJugador.Curarse;
            else if (tiempoTajo > 0f) siguiente = EstadoJugador.Atacar;
            else if (!EnSuelo) siguiente = cuerpo.linearVelocity.y > 0.1f ? EstadoJugador.Saltar : EstadoJugador.Caer;
            else if (Mathf.Abs(cuerpo.linearVelocity.x) > 0.15f) siguiente = EstadoJugador.Correr;
            else siguiente = EstadoJugador.Quieto;

            if (siguiente != Estado)
            {
                Estado = siguiente;
                tiempoEstado = 0f;
                if (Estado != EstadoJugador.Correr) distancia = 0f;
            }

            if (Estado == EstadoJugador.Correr)
                distancia += Mathf.Abs(transform.position.x - xAnterior);
            xAnterior = transform.position.x;
        }

        void Animar()
        {
            dibujo.flipX = Mirando < 0;
            if (!hoja || hoja.Cantidad == 0) return;
            dibujo.sprite = hoja[IndiceSprite()];
        }

        int IndiceSprite()
        {
            if (derrotado) return 17;

            float t = tiempoEstado;
            switch (Estado)
            {
                case EstadoJugador.Correr:
                    return HojaSprites.InicioCorrer + Mathf.FloorToInt(distancia / 2.1f * 30f) % 30;

                case EstadoJugador.Saltar:
                    return cuerpo.linearVelocity.y > 1.5f ? 3 : 15;

                case EstadoJugador.Caer:
                    return cuerpo.linearVelocity.y > -1.5f ? 15 : 4;

                case EstadoJugador.Dash:
                {
                    float u = duracionDash > 0f ? t / duracionDash : 1f;
                    return u < 0.14f ? 30 : u < 0.28f ? 5 : u < 0.70f ? 31 : u < 0.84f ? 5 : 32;
                }

                case EstadoJugador.Atacar:
                    if (direccionTajo > 0) return t < 0.06f ? 13 : 34;
                    if (direccionTajo < 0) return t < 0.09f ? 14 : 15;
                    return t < 0.08f ? 33 : t < 0.21f ? 13 : 24;

                case EstadoJugador.Curarse:
                    return cuadrosCurar[Mathf.FloorToInt(t / 0.12f) % cuadrosCurar.Length];

                case EstadoJugador.Herido:
                    return t < 0.14f ? 16 : 17;

                default:
                    return tiempoGuardia > 0f ? 24 : 0;
            }
        }

        void IniciarInmunidad(float espera, float duracion)
        {
            DetenerInmunidad();
            corrutinaInmunidad = StartCoroutine(RutinaInmunidad(espera, duracion));
        }

        void DetenerInmunidad()
        {
            if (corrutinaInmunidad != null)
            {
                StopCoroutine(corrutinaInmunidad);
                corrutinaInmunidad = null;
            }
            if (dibujo) dibujo.enabled = true;
            Inmune = false;
        }

        IEnumerator RutinaInmunidad(float espera, float duracion)
        {
            Inmune = true;
            if (espera > 0f) yield return new WaitForSeconds(espera);

            const float intervalo = 0.08f;
            float restante = duracion;
            while (restante > 0f)
            {
                dibujo.enabled = !dibujo.enabled;
                float paso = Mathf.Min(intervalo, restante);
                yield return new WaitForSeconds(paso);
                restante -= paso;
            }

            dibujo.enabled = true;
            Inmune = false;
            corrutinaInmunidad = null;
        }

        void EntrarDerrota()
        {
            derrotado = true;
            TerminarDash();
            CancelarCura();
            DetenerInmunidad();
            tiempoHerido = 0f;
            tiempoTajo = 0f;
            eje = 0;
            Estado = EstadoJugador.Herido;
            cuerpo.linearVelocity = Vector2.zero;
            Animar();
        }

        public void SumarQi(int cantidad)
        {
            if (cantidad <= 0) return;
            Qi = Mathf.Clamp(Qi + cantidad, 0, QiMaximo);
            GameManager.Instancia.InformarQi(Qi, QiMaximo);
        }

        // Impulso hacia arriba al acertar el tajo hacia abajo.
        public void Rebotar()
        {
            if (derrotado) return;
            TerminarDash();
            Vector2 vel = cuerpo.linearVelocity;
            vel.y = velocidadRebote;
            cuerpo.linearVelocity = vel;
            dashAireUsado = false;
        }

        // Empieza la animación del tajo; la llama la espada.
        public void IniciarTajo(int direccion)
        {
            if (derrotado || tiempoHerido > 0f || tiempoDash > 0f) return;
            CancelarCura();
            direccionTajo = direccion;
            tiempoTajo = duracionTajo;
            tiempoGuardia = 0.5f;
            Estado = EstadoJugador.Atacar;
            tiempoEstado = 0f;
        }

        public void RecibirDanio(int cantidad)
        {
            RecibirGolpe(cantidad, (Vector2)transform.position + Vector2.right * Mirando);
        }

        // Daño con empuje, alejándolo del punto de golpe.
        public void RecibirGolpe(int danio, Vector2 desde)
        {
            if (Inmune || derrotado || Vida <= 0 || danio <= 0) return;

            TerminarDash();
            CancelarCura();
            tiempoTajo = 0f;
            GameManager.Instancia.PerderVida(danio);
            Sonido.Tocar("danio");

            if (Vida <= 0)
            {
                EntrarDerrota();
                return;
            }

            tiempoHerido = duracionHerido;
            Estado = EstadoJugador.Herido;
            tiempoEstado = 0f;
            float direccion = Mathf.Approximately(transform.position.x, desde.x)
                ? -Mirando
                : (transform.position.x > desde.x ? 1f : -1f);
            cuerpo.linearVelocity = new Vector2(direccion * empujeGolpe.x, empujeGolpe.y);
            IniciarInmunidad(duracionHerido, duracionInmunidad);
        }

        // Púas: quita vida y lo deja en el último borde seguro.
        public void Reaparecer(Vector2 punto, int danio)
        {
            if (derrotado || Vida <= 0) return;

            TerminarDash();
            CancelarCura();
            tiempoHerido = 0f;
            tiempoTajo = 0f;
            if (danio > 0)
            {
                GameManager.Instancia.PerderVida(danio);
                Sonido.Tocar("danio");
            }

            transform.position = new Vector3(punto.x, punto.y, transform.position.z);
            cuerpo.position = punto;
            cuerpo.linearVelocity = Vector2.zero;
            xAnterior = punto.x;

            if (Vida <= 0)
            {
                EntrarDerrota();
                return;
            }

            IniciarInmunidad(0f, duracionInmunidad);
        }
    }
}
