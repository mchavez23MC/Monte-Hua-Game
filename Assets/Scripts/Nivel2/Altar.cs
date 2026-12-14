using System.Collections;
using UnityEngine;

namespace MonteHua
{
    // Altar de incienso: cura y guarda la partida.
    public sealed class Altar : MonoBehaviour
    {
        const float Enfriamiento = 2f;
        const float DuracionBrillo = 0.6f;
        const float DuracionTexto = 1.5f;

        static readonly Color ColorPilar = new Color(0.55f, 0.4f, 0.32f);
        static readonly Color ColorLlama = new Color(1f, 0.54f, 0.65f);
        static readonly Color ColorCrema = new Color(1f, 0.94f, 0.87f);

        static Sprite spritePilar;
        static Sprite spriteLlama;

        [SerializeField] int punto = 0;
        [SerializeField] SpriteRenderer llama = null;
        [SerializeField] Sprite apagado = null;
        [SerializeField] Sprite[] cuadrosHumo = new Sprite[0];
        [SerializeField] Sprite[] cuadrosCuracion = new Sprite[0];

        TextMesh textoGuardado;
        Vector3 escalaBaseLlama = Vector3.one;
        Color colorBaseLlama = ColorLlama;
        Coroutine rutinaBrillo;
        Coroutine rutinaTexto;
        float ultimoUso = -10f;
        SpriteRenderer dibujo;
        bool encendido;

        public int Punto => punto;

        void Awake()
        {
            var colision = GetComponent<Collider2D>();
            if (!colision)
            {
                var caja = gameObject.AddComponent<BoxCollider2D>();
                caja.size = new Vector2(0.8f, 1.4f);
                caja.offset = new Vector2(0f, 0.7f);
                colision = caja;
            }
            colision.isTrigger = true;

            dibujo = GetComponent<SpriteRenderer>();
            if (!dibujo) dibujo = gameObject.AddComponent<SpriteRenderer>();
            if (apagado) dibujo.sprite = apagado;

            if (!dibujo.sprite)
            {
                if (!spritePilar) spritePilar = CrearSpritePilar();
                dibujo.sprite = spritePilar;
                dibujo.color = ColorPilar;

                if (!llama)
                {
                    var objetoLlama = new GameObject("Llama");
                    objetoLlama.transform.SetParent(transform, false);
                    objetoLlama.transform.localPosition = new Vector3(0f, 1.24f, 0f);
                    llama = objetoLlama.AddComponent<SpriteRenderer>();
                    llama.sortingOrder = dibujo.sortingOrder + 1;
                }
            }

            if (llama && !llama.sprite)
            {
                if (!spriteLlama) spriteLlama = CrearSpriteLlama();
                llama.sprite = spriteLlama;
                llama.color = ColorLlama;
            }

            if (llama)
            {
                escalaBaseLlama = llama.transform.localScale;
                colorBaseLlama = llama.color;
            }

            textoGuardado = CrearTextoGuardado(dibujo.sortingOrder + 2);
        }

        void Start()
        {
            encendido = GameManager.Instancia.PuntoGuardado >= punto;
            if (GameManager.Instancia.PuntoGuardado != punto) return;
            Jugador jugador = Jugador.Actual;
            if (jugador)
            {
                Vector3 destino = jugador.transform.position;
                destino.x = transform.position.x;
                destino.y = transform.position.y;
                jugador.transform.position = destino;
                var cuerpo = jugador.GetComponent<Rigidbody2D>();
                if (cuerpo) cuerpo.position = transform.position;
            }
            BordeSeguro.Marcar(transform.position);
        }

        void OnTriggerEnter2D(Collider2D otro)
        {
            Jugador jugador = Jugador.Actual;
            if (!jugador) return;
            if (jugador.Colision ? otro != jugador.Colision : otro.gameObject != jugador.gameObject) return;
            if (Time.time - ultimoUso < Enfriamiento) return;

            ultimoUso = Time.time;
            encendido = true;
            Efecto.MostrarConAlto(cuadrosCuracion, jugador.transform.position, 2.6f, 12, false, 10f)?.Durante(1.2f)
                .transform.SetParent(jugador.transform, true);
            GameManager.Instancia.CurarTodo();
            GameManager.Instancia.GuardarEnAltar(punto);
            Sonido.Tocar("altar");
            BordeSeguro.Marcar(transform.position);

            if (llama)
            {
                if (rutinaBrillo != null) StopCoroutine(rutinaBrillo);
                rutinaBrillo = StartCoroutine(BrillarLlama());
            }

            if (textoGuardado)
            {
                if (rutinaTexto != null) StopCoroutine(rutinaTexto);
                rutinaTexto = StartCoroutine(MostrarTexto());
            }
        }

        // Encendido, el incienso echa humo en bucle.
        void Update()
        {
            if (!encendido || cuadrosHumo.Length == 0 || !dibujo) return;
            dibujo.sprite = cuadrosHumo[Mathf.FloorToInt(Time.time * 6f) % cuadrosHumo.Length];
        }

        IEnumerator BrillarLlama()
        {
            float tiempo = 0f;
            while (tiempo < DuracionBrillo)
            {
                tiempo += Time.deltaTime;
                float pulso = Mathf.Sin(Mathf.Clamp01(tiempo / DuracionBrillo) * Mathf.PI);
                llama.transform.localScale = escalaBaseLlama * (1f + 0.45f * pulso);
                llama.color = Color.Lerp(colorBaseLlama, Color.white, 0.7f * pulso);
                yield return null;
            }
            llama.transform.localScale = escalaBaseLlama;
            llama.color = colorBaseLlama;
            rutinaBrillo = null;
        }

        IEnumerator MostrarTexto()
        {
            Vector3 inicio = new Vector3(0f, 1.8f, 0f);
            textoGuardado.transform.localPosition = inicio;
            textoGuardado.gameObject.SetActive(true);

            float tiempo = 0f;
            while (tiempo < DuracionTexto)
            {
                tiempo += Time.deltaTime;
                float avance = Mathf.Clamp01(tiempo / DuracionTexto);
                textoGuardado.transform.localPosition = inicio + Vector3.up * (0.2f * avance);
                yield return null;
            }

            textoGuardado.gameObject.SetActive(false);
            rutinaTexto = null;
        }

        TextMesh CrearTextoGuardado(int orden)
        {
            var objeto = new GameObject("TextoGuardado");
            objeto.transform.SetParent(transform, false);
            objeto.transform.localPosition = new Vector3(0f, 1.8f, 0f);

            var texto = objeto.AddComponent<TextMesh>();
            texto.text = "Partida guardada";
            texto.fontSize = 32;
            texto.characterSize = 0.08f;
            texto.anchor = TextAnchor.LowerCenter;
            texto.alignment = TextAlignment.Center;
            texto.color = ColorCrema;

            var malla = objeto.GetComponent<MeshRenderer>();
            if (malla) malla.sortingOrder = orden;

            objeto.SetActive(false);
            return texto;
        }

        // Pilar de 0.6 x 1.2 u con pivote en la base para apoyarse en el suelo.
        static Sprite CrearSpritePilar()
        {
            const int ancho = 60;
            const int alto = 120;
            var pixeles = new Color32[ancho * alto];
            var blanco = new Color32(255, 255, 255, 255);
            for (int i = 0; i < pixeles.Length; i++) pixeles[i] = blanco;

            var textura = new Texture2D(ancho, alto, TextureFormat.RGBA32, false)
            {
                name = "PilarAltar",
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Point
            };
            textura.SetPixels32(pixeles);
            textura.Apply(false, false);
            return Sprite.Create(textura, new Rect(0, 0, ancho, alto), new Vector2(0.5f, 0f), 100f, 0, SpriteMeshType.FullRect);
        }

        static Sprite CrearSpriteLlama()
        {
            const int ancho = 28;
            const int alto = 44;
            var pixeles = new Color32[ancho * alto];

            for (int y = 0; y < alto; y++)
            {
                float v = (y + 0.5f) / alto;
                float mitad = Mathf.Sin(Mathf.Pow(v, 0.65f) * Mathf.PI) * 0.85f;
                for (int x = 0; x < ancho; x++)
                {
                    float u = ((x + 0.5f) / ancho) * 2f - 1f;
                    float alfa = Mathf.Clamp01((mitad - Mathf.Abs(u)) * 10f);
                    pixeles[y * ancho + x] = new Color(1f, 1f, 1f, alfa);
                }
            }

            var textura = new Texture2D(ancho, alto, TextureFormat.RGBA32, false)
            {
                name = "LlamaAltar",
                wrapMode = TextureWrapMode.Clamp
            };
            textura.SetPixels32(pixeles);
            textura.Apply(false, false);
            return Sprite.Create(textura, new Rect(0, 0, ancho, alto), new Vector2(0.5f, 0.15f), 100f, 0, SpriteMeshType.FullRect);
        }
    }
}
