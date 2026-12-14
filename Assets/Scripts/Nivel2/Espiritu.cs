using System.Collections;
using UnityEngine;

namespace MonteHua
{
    // Espíritu de la montaña que flota y persigue a Chung Myung.
    [RequireComponent(typeof(Rigidbody2D), typeof(Collider2D), typeof(SpriteRenderer))]
    public sealed class Espiritu : Enemigo
    {
        const int Flotar = 1, Aviso = 5, Embiste = 6, Herido = 7, Retroceso = 8, Disolver = 9;

        [SerializeField] Sprite[] cuadros = new Sprite[0];
        [SerializeField] FlorCiruelo prefabFlor = null;
        [SerializeField] int flores = 1;
        [SerializeField] Color colorBase = new Color(1f, 1f, 1f, 0.92f);
        [SerializeField] float escala = 0.42f;
        [SerializeField] float radioPatrulla = 1.5f;
        [SerializeField] float velocidadPatrulla = 1.8f;
        [SerializeField] float velocidadPerseguir = 2.4f;
        [SerializeField] float velocidadEmbiste = 7f;
        [SerializeField] float velocidadRetroceso = 2.5f;
        [SerializeField] float rangoPerseguir = 7f;
        [SerializeField] float rangoAtaque = 3f;
        [SerializeField] float tiempoTemblor = 0.5f;
        [SerializeField] float duracionEmbiste = 0.35f;
        [SerializeField] float duracionRetroceso = 0.6f;
        [SerializeField] float duracionAturdido = 0.25f;

        Rigidbody2D cuerpo;
        Collider2D colision;
        SpriteRenderer dibujo;
        Vector2 puntoInicial;
        EstadoEnemigo estado = EstadoEnemigo.Patrullar;
        int mirando = 1;
        int faseAtaque;
        float tiempoFlote;
        float tiempoAturdido;
        bool parpadeando;
        Coroutine rutinaAtaque;
        Coroutine rutinaParpadeo;

        public EstadoEnemigo Estado => estado;

        protected override void Awake()
        {
            base.Awake();
            cuerpo = GetComponent<Rigidbody2D>();
            colision = GetComponent<Collider2D>();
            dibujo = GetComponent<SpriteRenderer>();
            puntoInicial = transform.position;

            if (cuerpo) cuerpo.gravityScale = 0f;
            if (dibujo) dibujo.color = colorBase;
            if (transform.localScale == Vector3.one)
                transform.localScale = new Vector3(escala, escala, 1f);
        }

        protected override void Actuar()
        {
            tiempoFlote += Time.deltaTime;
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
                        estado = JugadorEnRango(rangoPerseguir) ? EstadoEnemigo.Perseguir : EstadoEnemigo.Patrullar;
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
            if (cuadros.Length > Disolver + 3)
                Efecto.Mostrar(new[] { cuadros[Disolver], cuadros[Disolver + 1], cuadros[Disolver + 2], cuadros[Disolver + 3] },
                    transform.position, transform.localScale.x, dibujo.sortingOrder, mirando < 0, 8f, true);
            Destroy(gameObject);
        }

        void Patrullar()
        {
            if (JugadorEnRango(rangoPerseguir))
            {
                estado = EstadoEnemigo.Perseguir;
                return;
            }

            // Recorrido suave alrededor del punto inicial con vaivén vertical.
            Vector2 destino = puntoInicial + new Vector2(
                Mathf.Cos(tiempoFlote * 1.1f) * radioPatrulla,
                Mathf.Sin(tiempoFlote * 2.2f) * (radioPatrulla * 0.45f));

            Vector2 hacia = destino - (Vector2)transform.position;
            Vector2 deseada = Vector2.ClampMagnitude(hacia * 2f, velocidadPatrulla);
            cuerpo.linearVelocity = Vector2.Lerp(cuerpo.linearVelocity, deseada, Time.deltaTime * 4f);
            if (Mathf.Abs(cuerpo.linearVelocity.x) > 0.05f)
                mirando = cuerpo.linearVelocity.x > 0f ? 1 : -1;
        }

        void Perseguir()
        {
            if (!Jugador.Actual)
            {
                estado = EstadoEnemigo.Patrullar;
                return;
            }

            Vector2 delta = ObjetivoJugador() - (Vector2)transform.position;
            float distancia = delta.magnitude;
            if (distancia > rangoPerseguir)
            {
                estado = EstadoEnemigo.Patrullar;
                return;
            }

            if (distancia < rangoAtaque)
            {
                estado = EstadoEnemigo.Atacar;
                rutinaAtaque = StartCoroutine(SecuenciaAtaque());
                return;
            }

            Vector2 deseada = delta.normalized * velocidadPerseguir;
            deseada.y += Mathf.Sin(tiempoFlote * 4f) * 0.45f;
            cuerpo.linearVelocity = Vector2.Lerp(cuerpo.linearVelocity, deseada, Time.deltaTime * 5f);
            if (Mathf.Abs(delta.x) > 0.05f) mirando = delta.x > 0f ? 1 : -1;
        }

        IEnumerator SecuenciaAtaque()
        {
            cuerpo.linearVelocity = Vector2.zero;
            faseAtaque = 1;
            Vector3 centroTemblor = transform.position;

            float tiempo = 0f;
            while (tiempo < tiempoTemblor)
            {
                cuerpo.linearVelocity = Vector2.zero;
                Vector2 temblor = new Vector2(Mathf.Sin(tiempo * 60f), Mathf.Cos(tiempo * 75f)) * 0.06f;
                transform.position = centroTemblor + (Vector3)temblor;
                tiempo += Time.deltaTime;
                yield return null;
            }
            transform.position = centroTemblor;

            Vector2 destino = Jugador.Actual ? ObjetivoJugador() : (Vector2)transform.position + Vector2.right * mirando;
            Vector2 direccion = (destino - (Vector2)transform.position).normalized;
            if (direccion.sqrMagnitude < 0.001f) direccion = Vector2.right * mirando;
            if (Mathf.Abs(direccion.x) > 0.05f) mirando = direccion.x > 0f ? 1 : -1;

            faseAtaque = 2;
            float tiempoEmbiste = 0f;
            while (tiempoEmbiste < duracionEmbiste)
            {
                cuerpo.linearVelocity = direccion * velocidadEmbiste;
                tiempoEmbiste += Time.deltaTime;
                yield return null;
            }

            faseAtaque = 3;
            float tiempoRetroceso = 0f;
            while (tiempoRetroceso < duracionRetroceso)
            {
                cuerpo.linearVelocity = -direccion * velocidadRetroceso;
                tiempoRetroceso += Time.deltaTime;
                yield return null;
            }

            cuerpo.linearVelocity = Vector2.zero;
            faseAtaque = 0;
            yield return new WaitForSeconds(0.9f);
            rutinaAtaque = null;
            estado = JugadorEnRango(rangoPerseguir) ? EstadoEnemigo.Perseguir : EstadoEnemigo.Patrullar;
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

        void ComprobarContacto()
        {
            Jugador jugador = Jugador.Actual;
            if (!jugador || !jugador.Colision || !colision) return;
            if (colision.bounds.Intersects(jugador.Colision.bounds))
                jugador.RecibirGolpe(1, transform.position);
        }

        bool JugadorEnRango(float rango)
        {
            if (!Jugador.Actual) return false;
            return Vector2.Distance(transform.position, ObjetivoJugador()) < rango;
        }

        Vector2 ObjetivoJugador()
        {
            Jugador jugador = Jugador.Actual;
            return jugador.Colision ? (Vector2)jugador.Colision.bounds.center : (Vector2)jugador.transform.position;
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
            dibujo.color = parpadeando ? Color.white : colorBase;
        }

        void ActualizarAnimacion()
        {
            if (!dibujo) return;
            dibujo.flipX = mirando < 0;

            if (cuadros.Length <= Retroceso) return;

            int indice = Flotar + Mathf.FloorToInt(tiempoFlote * 6f) % 4;
            if (estado == EstadoEnemigo.Aturdido) indice = Herido;
            else if (faseAtaque == 1) indice = Aviso;
            else if (faseAtaque == 2) indice = Embiste;
            else if (faseAtaque == 3) indice = Retroceso;
            dibujo.sprite = cuadros[indice];
        }
    }
}
