using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace MonteHua
{
    // Zona que se cierra y suelta oleadas hasta que no quede ningún enemigo.
    public sealed class Arena : MonoBehaviour
    {
        const float IntervaloAparicion = 0.4f;
        const float DuracionDestello = 0.16f;
        const float PausaEntreOleadas = 1.2f;

        static readonly Color ColorDestello = new Color(1f, 0.86f, 0.9f, 0.95f);
        static Sprite spriteDestello;

        [SerializeField] Enemigo[] prefabs = null;
        [SerializeField] Transform[] puntos = null;
        [SerializeField] int oleadas = 2;
        [SerializeField] int porOleada = 3;
        [SerializeField] GameObject[] puertas = null;
        [SerializeField] int bono = 300;

        readonly List<Enemigo> vivos = new List<Enemigo>();
        bool iniciada;

        public event Action OnTerminada;

        public bool Terminada { get; private set; }

        void Awake()
        {
            var colision = GetComponent<Collider2D>();
            if (!colision) colision = gameObject.AddComponent<BoxCollider2D>();
            colision.isTrigger = true;
            CambiarPuertas(false);
        }

        void OnDestroy()
        {
            LimpiarSuscripciones();
        }

        void OnTriggerEnter2D(Collider2D otro)
        {
            if (iniciada || Terminada) return;
            Jugador jugador = Jugador.Actual;
            if (!jugador) return;
            if (jugador.Colision ? otro != jugador.Colision : otro.gameObject != jugador.gameObject) return;

            iniciada = true;
            Enemigo[] prefabsValidos = prefabs != null ? prefabs.Where(p => p).ToArray() : Array.Empty<Enemigo>();
            Transform[] puntosValidos = puntos != null ? puntos.Where(p => p).ToArray() : Array.Empty<Transform>();

            if (prefabsValidos.Length == 0 || puntosValidos.Length == 0)
            {
                Terminada = true;
                return;
            }

            CambiarPuertas(true);
            StartCoroutine(EjecutarOleadas(prefabsValidos, puntosValidos));
        }

        IEnumerator EjecutarOleadas(Enemigo[] prefabsValidos, Transform[] puntosValidos)
        {
            for (int o = 0; o < oleadas; o++)
            {
                vivos.Clear();

                for (int i = 0; i < porOleada; i++)
                {
                    Enemigo molde = prefabsValidos[UnityEngine.Random.Range(0, prefabsValidos.Length)];
                    Transform punto = puntosValidos[UnityEngine.Random.Range(0, puntosValidos.Length)];
                    Vector3 posicion = punto.position;

                    yield return MostrarDestello(posicion);

                    Enemigo enemigo = Instantiate(molde, posicion, Quaternion.identity);
                    vivos.Add(enemigo);
                    enemigo.OnMorir += AlMorirEnemigo;

                    if (i + 1 < porOleada)
                        yield return new WaitForSeconds(IntervaloAparicion - DuracionDestello);
                }

                while (vivos.Count(e => e && e.Vivo) > 0)
                    yield return null;

                LimpiarSuscripciones();

                if (o + 1 < oleadas)
                    yield return new WaitForSeconds(PausaEntreOleadas);
            }

            CambiarPuertas(false);
            GameManager.Instancia.SumarPuntaje(bono);
            Terminada = true;
            OnTerminada?.Invoke();
        }

        void AlMorirEnemigo(Enemigo enemigo)
        {
            if (!enemigo) return;
            enemigo.OnMorir -= AlMorirEnemigo;
            vivos.Remove(enemigo);
        }

        void LimpiarSuscripciones()
        {
            for (int i = 0; i < vivos.Count; i++)
            {
                if (vivos[i]) vivos[i].OnMorir -= AlMorirEnemigo;
            }
            vivos.Clear();
        }

        void CambiarPuertas(bool activas)
        {
            if (puertas == null) return;
            for (int i = 0; i < puertas.Length; i++)
            {
                if (puertas[i]) puertas[i].SetActive(activas);
            }
        }

        IEnumerator MostrarDestello(Vector3 posicion)
        {
            if (!spriteDestello) spriteDestello = CrearSpriteDestello();

            var objeto = new GameObject("Destello");
            objeto.transform.SetParent(transform, true);
            objeto.transform.position = posicion;

            var dibujo = objeto.AddComponent<SpriteRenderer>();
            dibujo.sprite = spriteDestello;
            dibujo.sortingOrder = 15;

            float tiempo = 0f;
            while (tiempo < DuracionDestello)
            {
                tiempo += Time.deltaTime;
                float avance = Mathf.Clamp01(tiempo / DuracionDestello);
                float escala = Mathf.Lerp(0.35f, 1.35f, avance);
                objeto.transform.localScale = new Vector3(escala, escala, 1f);
                dibujo.color = new Color(ColorDestello.r, ColorDestello.g, ColorDestello.b, 1f - avance * 0.75f);
                yield return null;
            }

            Destroy(objeto);
        }

        static Sprite CrearSpriteDestello()
        {
            const int lado = 64;
            var pixeles = new Color32[lado * lado];

            for (int y = 0; y < lado; y++)
            {
                float ny = ((y + 0.5f) / lado) * 2f - 1f;
                for (int x = 0; x < lado; x++)
                {
                    float nx = ((x + 0.5f) / lado) * 2f - 1f;
                    float rombo = Mathf.Abs(nx) + Mathf.Abs(ny);
                    float radio = Mathf.Sqrt(nx * nx + ny * ny);
                    float forma = Mathf.Max(1f - rombo, (1f - radio) * 0.85f);
                    float alfa = Mathf.Pow(Mathf.Clamp01(forma), 1.6f);
                    pixeles[y * lado + x] = new Color(1f, 1f, 1f, alfa);
                }
            }

            var textura = new Texture2D(lado, lado, TextureFormat.RGBA32, false)
            {
                name = "DestelloArena",
                wrapMode = TextureWrapMode.Clamp
            };
            textura.SetPixels32(pixeles);
            textura.Apply(false, false);
            return Sprite.Create(textura, new Rect(0, 0, lado, lado), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);
        }
    }
}
