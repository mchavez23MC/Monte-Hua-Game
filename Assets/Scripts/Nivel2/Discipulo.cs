using System.Collections;
using UnityEngine;

namespace MonteHua
{
    // Discípulo rival que patrulla su plataforma y embiste al ver a Chung Myung.
    [RequireComponent(typeof(Rigidbody2D), typeof(Collider2D), typeof(SpriteRenderer))]
    public sealed class Discipulo : Enemigo
    {
        static readonly Color ColorAviso = new Color(1f, 0.6f, 0.6f, 1f);
        const int Reposo = 0, Caminar = 1, Aviso = 5, Embiste = 6, Herido = 8, Rodillas = 9, Caido = 10;

        [SerializeField] Sprite[] cuadros = new Sprite[0];
        [SerializeField] FlorCiruelo prefabFlor = null;
        [SerializeField] int flores = 1;
        [SerializeField] LayerMask capaSuelo = 1 << 6;
        [SerializeField] Color colorBase = Color.white;
        [SerializeField] float escala = 0.5f;
        [SerializeField] float velocidadPatrulla = 1.6f;
        [SerializeField] float velocidadPerseguir = 3.2f;
        [SerializeField] float velocidadEmbiste = 6f;
        [SerializeField] float rangoPerseguirX = 6f;
        [SerializeField] float rangoPerseguirY = 1.5f;
        [SerializeField] float rangoAtaque = 1.6f;
        [SerializeField] float tiempoAviso = 0.5f;
        [SerializeField] float duracionEmbiste = 0.3f;
        [SerializeField] float duracionAturdido = 0.25f;

        Rigidbody2D cuerpo;
        Collider2D colision;
        SpriteRenderer dibujo;
        EstadoEnemigo estado = EstadoEnemigo.Patrullar;
        int mirando = 1;
        float distanciaRecorrida;
        float tiempoAturdido;
        int faseAtaque;
        bool parpadeando;
        bool enAviso;
        Coroutine rutinaAtaque;
        Coroutine rutinaParpadeo;

        public EstadoEnemigo Estado => estado;

        protected override void Awake()
        {
            base.Awake();
            cuerpo = GetComponent<Rigidbody2D>();
            colision = GetComponent<Collider2D>();
            dibujo = GetComponent<SpriteRenderer>();

            if (dibujo) dibujo.color = colorBase;
            if (transform.localScale == Vector3.one)
                transform.localScale = new Vector3(escala, escala, 1f);
        }

        protected override void Actuar()
        {
            ComprobarContacto();

            switch (estado)
            {
                case EstadoEnemigo.Patrullar:
                    Patrullar();
                    break;
                case EstadoEnemigo.Perseguir:
                    Perseguir();
                    break;
                case EstadoEnemigo.Atacar:
                    break;
                case EstadoEnemigo.Aturdido:
                    tiempoAturdido -= Time.deltaTime;
                    if (tiempoAturdido <= 0f)
                        estado = JugadorEnRangoPersecucion() ? EstadoEnemigo.Perseguir : EstadoEnemigo.Patrullar;
                    break;
            }

            ActualizarAnimacion();
        }

        public override void RecibirDanio(int cantidad)
        {
            if (!Vivo || cantidad <= 0) return;
            base.RecibirDanio(cantidad);
            if (!Vivo) return;

            if (rutinaAtaque != null)
            {
                StopCoroutine(rutinaAtaque);
                rutinaAtaque = null;
            }
            enAviso = false;
            faseAtaque = 0;
            estado = EstadoEnemigo.Aturdido;
            tiempoAturdido = duracionAturdido;

            if (rutinaParpadeo != null) StopCoroutine(rutinaParpadeo);
            rutinaParpadeo = StartCoroutine(Parpadear());
        }

        public override void Empujar(Vector2 fuerza)
        {
            if (!Vivo || !cuerpo) return;
            cuerpo.linearVelocity = fuerza;
        }

        protected override void Morir()
        {
            StopAllCoroutines();
            Sonido.Tocar("muerte");
            AvisarMuerte();
            SoltarFlores();
            if (cuadros.Length > Caido)
                Efecto.Mostrar(new[] { cuadros[Herido], cuadros[Rodillas], cuadros[Caido] }, transform.position,
                    transform.localScale.x, dibujo.sortingOrder, mirando < 0, 5f, true);
            Destroy(gameObject);
        }

        void Patrullar()
        {
            if (JugadorEnRangoPersecucion())
            {
                estado = EstadoEnemigo.Perseguir;
                return;
            }

            if (HayParedAdelante(mirando) || (EnSuelo() && !HaySueloAdelante(mirando)))
                mirando = -mirando;

            MoverHorizontal(mirando * velocidadPatrulla);
        }

        void Perseguir()
        {
            Jugador jugador = Jugador.Actual;
            if (!jugador || !JugadorEnRangoPersecucion())
            {
                estado = EstadoEnemigo.Patrullar;
                return;
            }

            float dx = jugador.transform.position.x - transform.position.x;
            if (Mathf.Abs(dx) > 0.05f) mirando = dx > 0f ? 1 : -1;

            if (Mathf.Abs(dx) < rangoAtaque)
            {
                estado = EstadoEnemigo.Atacar;
                rutinaAtaque = StartCoroutine(SecuenciaAtaque());
                return;
            }

            bool puedeAvanzar = !HayParedAdelante(mirando) && (!EnSuelo() || HaySueloAdelante(mirando));
            MoverHorizontal(puedeAvanzar ? mirando * velocidadPerseguir : 0f);
        }

        IEnumerator SecuenciaAtaque()
        {
            MoverHorizontal(0f);
            enAviso = true;
            faseAtaque = 1;
            ActualizarColor();

            yield return new WaitForSeconds(tiempoAviso);

            enAviso = false;
            faseAtaque = 2;
            ActualizarColor();

            float tiempo = 0f;
            while (tiempo < duracionEmbiste)
            {
                if (HayParedAdelante(mirando) || (EnSuelo() && !HaySueloAdelante(mirando)))
                {
                    MoverHorizontal(0f);
                    break;
                }
                MoverHorizontal(mirando * velocidadEmbiste);
                tiempo += Time.deltaTime;
                yield return null;
            }

            MoverHorizontal(0f);
            faseAtaque = 0;
            yield return new WaitForSeconds(0.6f);
            rutinaAtaque = null;
            estado = JugadorEnRangoPersecucion() ? EstadoEnemigo.Perseguir : EstadoEnemigo.Patrullar;
        }

        IEnumerator Parpadear()
        {
            parpadeando = true;
            ActualizarColor();
            yield return new WaitForSeconds(0.1f);
            parpadeando = false;
            rutinaParpadeo = null;
            ActualizarColor();
        }

        void MoverHorizontal(float velocidadX)
        {
            if (!cuerpo) return;
            cuerpo.linearVelocity = new Vector2(velocidadX, cuerpo.linearVelocity.y);
            distanciaRecorrida += Mathf.Abs(velocidadX) * Time.deltaTime;
        }

        void ComprobarContacto()
        {
            Jugador jugador = Jugador.Actual;
            // Solo daña al embestir.
            if (faseAtaque != 2 || !jugador || !jugador.Colision || !colision) return;
            if (colision.bounds.Intersects(jugador.Colision.bounds))
                jugador.RecibirGolpe(1, transform.position);
        }

        bool JugadorEnRangoPersecucion()
        {
            Jugador jugador = Jugador.Actual;
            if (!jugador) return false;
            float dx = Mathf.Abs(jugador.transform.position.x - transform.position.x);
            float dy = Mathf.Abs(jugador.transform.position.y - transform.position.y);
            return dx < rangoPerseguirX && dy < rangoPerseguirY;
        }

        bool EnSuelo()
        {
            if (!colision) return false;
            Bounds b = colision.bounds;
            Vector2 origen = new Vector2(b.center.x, b.min.y + 0.05f);
            return Physics2D.Raycast(origen, Vector2.down, 0.2f, capaSuelo);
        }

        bool HaySueloAdelante(int direccion)
        {
            if (!colision) return true;
            Bounds b = colision.bounds;
            Vector2 origen = new Vector2(b.center.x + direccion * (b.extents.x + 0.15f), b.min.y + 0.1f);
            return Physics2D.Raycast(origen, Vector2.down, 0.45f, capaSuelo);
        }

        bool HayParedAdelante(int direccion)
        {
            if (!colision) return false;
            Bounds b = colision.bounds;
            Vector2 origen = new Vector2(b.center.x, b.center.y);
            return Physics2D.Raycast(origen, Vector2.right * direccion, b.extents.x + 0.12f, capaSuelo);
        }

        void SoltarFlores()
        {
            if (!prefabFlor || flores <= 0) return;
            Vector3 origen = colision ? colision.bounds.center : transform.position;
            for (int i = 0; i < flores; i++)
            {
                FlorCiruelo flor = Instantiate(prefabFlor, origen, Quaternion.identity);
                if (flor.TryGetComponent(out Rigidbody2D cuerpoFlor))
                {
                    float lado = Random.Range(-1.8f, 1.8f);
                    if (Mathf.Abs(lado) < 0.4f) lado = lado < 0f ? -0.8f : 0.8f;
                    cuerpoFlor.linearVelocity = new Vector2(lado, Random.Range(3.5f, 5f));
                }
            }
        }

        void ActualizarColor()
        {
            if (!dibujo) return;
            if (parpadeando) dibujo.color = Color.white;
            else if (enAviso) dibujo.color = ColorAviso;
            else dibujo.color = colorBase;
        }

        void ActualizarAnimacion()
        {
            if (!dibujo) return;
            dibujo.flipX = mirando < 0;

            if (cuadros.Length <= Herido) return;

            int indice;
            bool moviendo = Mathf.Abs(cuerpo.linearVelocity.x) > 0.1f;
            switch (estado)
            {
                case EstadoEnemigo.Aturdido:
                    indice = Herido;
                    break;
                case EstadoEnemigo.Atacar:
                    indice = faseAtaque == 1 ? Aviso : faseAtaque == 2 ? Embiste + Mathf.FloorToInt(Time.time * 12f) % 2 : Reposo;
                    break;
                case EstadoEnemigo.Perseguir:
                    indice = moviendo ? Caminar + Mathf.FloorToInt(distanciaRecorrida / 0.55f) % 4 : Reposo;
                    break;
                default:
                    indice = moviendo ? Caminar + Mathf.FloorToInt(distanciaRecorrida / 0.45f) % 4 : Reposo;
                    break;
            }

            dibujo.sprite = cuadros[indice];
        }
    }
}
