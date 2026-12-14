using UnityEngine;

namespace MonteHua
{
    // Púas del acantilado: quitan una vida y regresan al último borde seguro.
    public sealed class Puas : MonoBehaviour
    {
        static readonly Color ColorPuas = new Color(0.8f, 0.8f, 0.85f, 1f);

        [SerializeField] Vector2 tamano = new Vector2(2f, 0.5f);

        Sprite spritePropio;

        public Vector2 Tamano => tamano;

        void Awake()
        {
            var caja = GetComponent<BoxCollider2D>();
            if (!caja) caja = gameObject.AddComponent<BoxCollider2D>();
            caja.isTrigger = true;

            var dibujo = GetComponent<SpriteRenderer>();
            if (!dibujo) dibujo = gameObject.AddComponent<SpriteRenderer>();

            Vector3 escala = transform.localScale;
            bool escalaUno = Mathf.Approximately(escala.x, 1f) && Mathf.Approximately(escala.y, 1f);
            Vector2 medidas = new Vector2(Mathf.Max(0.1f, tamano.x), Mathf.Max(0.1f, tamano.y));

            if (!dibujo.sprite)
            {
                if (escalaUno)
                {
                    float anchoDiente = Mathf.Clamp(medidas.y, 0.25f, 1f);
                    spritePropio = CrearSpriteDientes(anchoDiente, medidas.y, 1);
                    dibujo.sprite = spritePropio;
                    dibujo.drawMode = SpriteDrawMode.Tiled;
                    dibujo.size = medidas;
                }
                else
                {
                    int dientes = Mathf.Max(1, Mathf.RoundToInt(Mathf.Abs(escala.x) / Mathf.Max(0.1f, Mathf.Abs(escala.y))));
                    spritePropio = CrearSpriteDientes(1f, 1f, dientes);
                    dibujo.sprite = spritePropio;
                    dibujo.drawMode = SpriteDrawMode.Simple;
                    caja.size = Vector2.one;
                    caja.offset = Vector2.zero;
                }
            }

            if (escalaUno)
            {
                caja.size = medidas;
                caja.offset = Vector2.zero;
            }
        }

        void OnDestroy()
        {
            if (!spritePropio) return;
            if (spritePropio.texture) Destroy(spritePropio.texture);
            Destroy(spritePropio);
        }

        void OnTriggerEnter2D(Collider2D otro)
        {
            Jugador jugador = Jugador.Actual;
            if (!jugador) return;
            if (jugador.Colision ? otro != jugador.Colision : otro.gameObject != jugador.gameObject) return;
            jugador.Reaparecer(BordeSeguro.Ultimo, 1);
        }

        static Sprite CrearSpriteDientes(float anchoUnidades, float altoUnidades, int dientes)
        {
            float ppu = Mathf.Max(100f, dientes * 24f);
            int ancho = Mathf.Max(8, Mathf.RoundToInt(anchoUnidades * ppu));
            int alto = Mathf.Max(8, Mathf.RoundToInt(altoUnidades * ppu));
            var pixeles = new Color32[ancho * alto];

            for (int y = 0; y < alto; y++)
            {
                float v = (y + 0.5f) / alto;
                float mitad = 0.5f * (1f - v);
                for (int x = 0; x < ancho; x++)
                {
                    float celda = ((x + 0.5f) / ancho) * dientes;
                    float u = celda - Mathf.Floor(celda);
                    float distancia = mitad - Mathf.Abs(u - 0.5f);
                    float alfa = Mathf.Clamp01(distancia * (ancho / (float)dientes));
                    pixeles[y * ancho + x] = new Color(ColorPuas.r, ColorPuas.g, ColorPuas.b, alfa);
                }
            }

            var textura = new Texture2D(ancho, alto, TextureFormat.RGBA32, false)
            {
                name = "DientesPuas",
                wrapMode = TextureWrapMode.Repeat
            };
            textura.SetPixels32(pixeles);
            textura.Apply(false, false);
            return Sprite.Create(textura, new Rect(0, 0, ancho, alto), new Vector2(0.5f, 0.5f), ppu, 0, SpriteMeshType.FullRect);
        }
    }
}
