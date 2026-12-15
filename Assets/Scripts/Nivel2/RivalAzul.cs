using System;
using System.Collections;
using UnityEngine;

namespace MonteHua
{
    // Jefe del acantilado: el rival azul, con dos fases.
    [RequireComponent(typeof(Rigidbody2D), typeof(SpriteRenderer))]
    public sealed class RivalAzul : Enemigo
    {
        const float Escala = 0.62f;
        const float VelocidadCorrer = 2.6f;
        const float VelocidadEstocada = 13f;
        const float VelocidadSaltoOndas = 9f;
        const float DistanciaTajo = 2f;
        const float PausaMinima = 1f;
        const float PausaMaxima = 1.5f;
        const float FactorFase2 = 1.3f;
        const float FactorEmpuje = 0.15f;
        const float DuracionDestello = 0.1f;
        const float DistanciaCicloCorrer = 3.6f;
        const int CuadrosCorrer = 6;
        const int Reposo = 0, Guardia = 1, Correr = 2, CargaEstocada = 8, Estocada = 9, CargaTajo = 10, Tajo = 11,
            Salto = 12, GolpeSuelo = 13, Furia = 15, Derrota = 16;
        const int CapaSueloPorDefecto = 1 << 6;

        static readonly Color ColorBase = Color.white;
        static readonly Color ColorAviso = new Color(1f, 0.65f, 0.65f);
        static readonly Vector2 TamanoTajo = new Vector2(1.8f, 1.4f);

        [SerializeField] Sprite[] cuadros = new Sprite[0];
        [SerializeField] OndaRival prefabOnda = null;
        [SerializeField] LayerMask capaSuelo = 0;

        public event Action<int, int> OnVidaCambiada;
        public event Action<FaseJefe> OnFaseCambiada;

        public FaseJefe Fase { get; private set; } = FaseJefe.Dormido;

        Rigidbody2D cuerpo;
        SpriteRenderer dibujo;
        Collider2D colision;
        Color colorActual = ColorBase;
        int mirando = -1;
        bool ocupado;
        float distanciaRecorrida;
        float tiempoSiguienteAtaque;
        float tiempoDestello;
        float tiempoRetroceso;

        float FactorVelocidad => Fase == FaseJefe.Fase2 ? FactorFase2 : 1f;

        protected override void Awake()
        {
            base.Awake();
            cuerpo = GetComponent<Rigidbody2D>();
            dibujo = GetComponent<SpriteRenderer>();
            colision = GetComponent<Collider2D>();
            if (capaSuelo == 0) capaSuelo = CapaSueloPorDefecto;

            transform.localScale = new Vector3(Escala, Escala, 1f);
            colorActual = ColorBase;
            if (dibujo) dibujo.color = colorActual;
            MostrarSprite(0);
        }

        protected override void Update()
        {
            base.Update();
            if (tiempoRetroceso > 0f) tiempoRetroceso -= Time.deltaTime;
            if (!dibujo) return;
            if (tiempoDestello > 0f)
            {
                tiempoDestello -= Time.deltaTime;
                dibujo.color = Color.white;
            }
            else
            {
                dibujo.color = colorActual;
            }
        }

        // La arena lo despierta cuando Chung Myung entra.
        public void Despertar()
        {
            if (Fase != FaseJefe.Dormido || !Vivo) return;
            CambiarFase(FaseJefe.Entrada);
            Sonido.Tocar("gong");
            OnVidaCambiada?.Invoke(Vida, VidaMaxima);
            StartCoroutine(SecuenciaEntrada());
        }

        protected override void Actuar()
        {
            switch (Fase)
            {
                case FaseJefe.Dormido:
                    DetenerHorizontal();
                    MostrarSprite(0);
                    break;
                case FaseJefe.Entrada:
                    DetenerHorizontal();
                    MirarAlJugador();
                    break;
                case FaseJefe.Fase1:
                    if (ocupado) RevisarContacto();
                    if (!ocupado && Vida <= VidaMaxima / 2)
                    {
                        IniciarFase2();
                        break;
                    }
                    if (!ocupado) Combatir(false);
                    break;
                case FaseJefe.Fase2:
                    if (ocupado) RevisarContacto();
                    if (!ocupado) Combatir(true);
                    break;
                case FaseJefe.Derrota:
                    DetenerHorizontal();
                    MostrarSprite(Derrota);
                    break;
            }
        }

        public override void RecibirDanio(int cantidad)
        {
            if (!Vivo || cantidad <= 0) return;
            if (Fase != FaseJefe.Fase1 && Fase != FaseJefe.Fase2) return;
            Vida -= cantidad;
            OnVidaCambiada?.Invoke(Vida, VidaMaxima);
            if (!Vivo)
            {
                Morir();
                return;
            }
            tiempoDestello = DuracionDestello;
        }

        public override void Empujar(Vector2 fuerza)
        {
            if (!Vivo || (Fase != FaseJefe.Fase1 && Fase != FaseJefe.Fase2)) return;
            if (!cuerpo) return;
            cuerpo.linearVelocity += fuerza * FactorEmpuje;
            tiempoRetroceso = 0.08f;
        }

        protected override void Morir()
        {
            StopAllCoroutines();
            ocupado = false;
            tiempoDestello = 0f;
            colorActual = ColorBase;
            if (dibujo) dibujo.color = ColorBase;
            if (cuerpo) cuerpo.linearVelocity = Vector2.zero;
            MostrarSprite(Derrota);
            Sonido.Tocar("muerte", .8f);
            AvisarMuerte();
            CambiarFase(FaseJefe.Derrota);
            StartCoroutine(SecuenciaDerrota());
        }

        void CambiarFase(FaseJefe nueva)
        {
            if (Fase == nueva) return;
            Fase = nueva;
            OnFaseCambiada?.Invoke(Fase);
        }

        void Combatir(bool fase2)
        {
            Jugador jugador = Jugador.Actual;
            if (!jugador)
            {
                DetenerHorizontal();
                MostrarSprite(0);
                return;
            }

            float dx = jugador.transform.position.x - transform.position.x;
            MirarHacia(dx >= 0f ? 1 : -1);

            if (tiempoRetroceso <= 0f)
            {
                if (Mathf.Abs(dx) > 0.2f)
                {
                    float velocidad = VelocidadCorrer * FactorVelocidad;
                    cuerpo.linearVelocity = new Vector2(mirando * velocidad, cuerpo.linearVelocity.y);
                    distanciaRecorrida += Mathf.Abs(cuerpo.linearVelocity.x) * Time.deltaTime;
                    int cuadro = Correr
                        + Mathf.FloorToInt(distanciaRecorrida / DistanciaCicloCorrer * CuadrosCorrer) % CuadrosCorrer;
                    MostrarSprite(cuadro);
                }
                else
                {
                    DetenerHorizontal();
                    MostrarSprite(Guardia);
                }
            }

            tiempoSiguienteAtaque -= Time.deltaTime;
            if (tiempoSiguienteAtaque > 0f) return;

            float distancia = Vector2.Distance(transform.position, jugador.transform.position);
            ElegirAtaque(fase2, distancia);
        }

        void ElegirAtaque(bool fase2, float distancia)
        {
            bool puedeTajo = distancia < DistanciaTajo;
            if (!fase2)
            {
                if (puedeTajo && UnityEngine.Random.Range(0, 2) == 1)
                    StartCoroutine(AtaqueTajo());
                else
                    StartCoroutine(AtaqueEstocada());
                return;
            }

            int opciones = puedeTajo ? 3 : 2;
            int eleccion = UnityEngine.Random.Range(0, opciones);
            if (eleccion == 0) StartCoroutine(AtaqueEstocada());
            else if (puedeTajo && eleccion == 1) StartCoroutine(AtaqueTajo());
            else StartCoroutine(AtaqueOndas());
        }

        void IniciarFase2()
        {
            CambiarFase(FaseJefe.Fase2);
            StartCoroutine(TransicionFase2());
        }

        IEnumerator SecuenciaEntrada()
        {
            ocupado = true;
            DetenerHorizontal();
            MirarAlJugador();
            MostrarSprite(Reposo);
            yield return new WaitForSeconds(0.6f);
            MostrarSprite(Guardia);
            yield return new WaitForSeconds(0.6f);
            if (Vivo && Fase == FaseJefe.Entrada)
            {
                CambiarFase(FaseJefe.Fase1);
                ReiniciarEsperaAtaque();
            }
            ocupado = false;
        }

        IEnumerator TransicionFase2()
        {
            ocupado = true;
            DetenerHorizontal();
            MostrarSprite(Furia);
            float transcurrido = 0f;
            bool claro = true;
            while (transcurrido < 1f && Vivo)
            {
                colorActual = claro ? Color.white : ColorBase;
                claro = !claro;
                yield return new WaitForSeconds(0.1f);
                transcurrido += 0.1f;
            }
            colorActual = ColorBase;
            ReiniciarEsperaAtaque();
            ocupado = false;
        }

        IEnumerator AtaqueEstocada()
        {
            ocupado = true;
            MirarAlJugador();
            DetenerHorizontal();
            MostrarSprite(CargaEstocada);
            colorActual = ColorAviso;

            float aviso = 0.45f / FactorVelocidad;
            float tiempo = 0f;
            while (tiempo < aviso && Vivo)
            {
                if (tiempoRetroceso <= 0f) DetenerHorizontal();
                tiempo += Time.deltaTime;
                yield return null;
            }

            colorActual = ColorBase;
            float duracion = 0.3f / FactorVelocidad;
            float velocidad = VelocidadEstocada * FactorVelocidad * mirando;
            Sonido.Tocar("dash", .7f);
            tiempo = 0f;
            while (tiempo < duracion && Vivo)
            {
                cuerpo.linearVelocity = new Vector2(velocidad, cuerpo.linearVelocity.y);
                float progreso = tiempo / duracion;
                MostrarSprite(progreso < 0.8f ? Estocada : Guardia);
                tiempo += Time.deltaTime;
                yield return null;
            }

            DetenerHorizontal();
            MostrarSprite(Guardia);
            ReiniciarEsperaAtaque();
            ocupado = false;
        }

        IEnumerator AtaqueTajo()
        {
            ocupado = true;
            MirarAlJugador();
            DetenerHorizontal();
            MostrarSprite(CargaTajo);
            yield return new WaitForSeconds(0.3f / FactorVelocidad);

            bool golpeo = false;
            Sonido.Tocar("tajo", .8f);
            MostrarSprite(Tajo);
            golpeo |= RevisarAreaTajo();
            yield return new WaitForSeconds(0.08f / FactorVelocidad);

            MostrarSprite(Tajo);
            if (!golpeo) RevisarAreaTajo();
            yield return new WaitForSeconds(0.14f / FactorVelocidad);

            MostrarSprite(Guardia);
            yield return new WaitForSeconds(0.08f / FactorVelocidad);

            ReiniciarEsperaAtaque();
            ocupado = false;
        }

        IEnumerator AtaqueOndas()
        {
            ocupado = true;
            MirarAlJugador();
            cuerpo.linearVelocity = new Vector2(0f, VelocidadSaltoOndas);

            float tiempoAire = 0f;
            while (Vivo && tiempoAire < 2.5f)
            {
                MostrarSprite(Salto);
                yield return null;
                tiempoAire += Time.deltaTime;
                if (tiempoAire > 0.1f && cuerpo.linearVelocity.y <= 0.05f && EstaEnSuelo()) break;
            }

            if (Vivo)
            {
                cuerpo.linearVelocity = Vector2.zero;
                Vector2 pies = ObtenerPosicionPies();
                MostrarSprite(GolpeSuelo);
                Sonido.Tocar("golpe", .9f);
                LanzarOnda(-1, pies);
                LanzarOnda(1, pies);
                yield return new WaitForSeconds(0.2f);
                MostrarSprite(Guardia);
                yield return new WaitForSeconds(0.15f);
            }

            ReiniciarEsperaAtaque();
            ocupado = false;
        }

        IEnumerator SecuenciaDerrota()
        {
            yield return new WaitForSeconds(2.5f);
            GameManager.Instancia.CompletarNivel();
        }

        bool RevisarAreaTajo()
        {
            Jugador jugador = Jugador.Actual;
            if (!jugador || !jugador.Colision) return false;
            Vector2 centro = new Vector2(transform.position.x + mirando * 1f, transform.position.y + 1.1f);
            Bounds area = new Bounds(centro, new Vector3(TamanoTajo.x, TamanoTajo.y, 1f));
            if (!area.Intersects(jugador.Colision.bounds)) return false;
            jugador.RecibirGolpe(1, transform.position);
            return true;
        }

        void RevisarContacto()
        {
            Jugador jugador = Jugador.Actual;
            if (!jugador || !jugador.Colision) return;
            Bounds propios = colision
                ? colision.bounds
                : (dibujo ? dibujo.bounds : new Bounds(transform.position, Vector3.one));
            if (propios.Intersects(jugador.Colision.bounds))
                jugador.RecibirGolpe(1, transform.position);
        }

        void LanzarOnda(int direccion, Vector2 origen)
        {
            OndaRival onda;
            if (prefabOnda)
            {
                onda = Instantiate(prefabOnda, origen, Quaternion.identity);
            }
            else
            {
                GameObject objeto = new GameObject("OndaRival");
                objeto.transform.position = origen;
                onda = objeto.AddComponent<OndaRival>();
            }
            onda.Lanzar(direccion);
        }

        bool EstaEnSuelo()
        {
            Vector2 pies = ObtenerPosicionPies();
            float ancho = colision ? Mathf.Max(0.4f, colision.bounds.size.x * 0.8f) : 0.7f;
            return Physics2D.OverlapBox(pies, new Vector2(ancho, 0.16f), 0f, capaSuelo) != null;
        }

        Vector2 ObtenerPosicionPies()
        {
            if (colision) return new Vector2(colision.bounds.center.x, colision.bounds.min.y);
            return transform.position;
        }

        void ReiniciarEsperaAtaque()
        {
            tiempoSiguienteAtaque = UnityEngine.Random.Range(PausaMinima, PausaMaxima) / FactorVelocidad;
        }

        void MirarAlJugador()
        {
            Jugador jugador = Jugador.Actual;
            if (!jugador) return;
            MirarHacia(jugador.transform.position.x >= transform.position.x ? 1 : -1);
        }

        void MirarHacia(int direccion)
        {
            mirando = direccion < 0 ? -1 : 1;
            if (dibujo) dibujo.flipX = mirando < 0;
        }

        void DetenerHorizontal()
        {
            if (cuerpo) cuerpo.linearVelocity = new Vector2(0f, cuerpo.linearVelocity.y);
        }

        void MostrarSprite(int indice)
        {
            if (dibujo && indice < cuadros.Length && cuadros[indice]) dibujo.sprite = cuadros[indice];
        }
    }
}
