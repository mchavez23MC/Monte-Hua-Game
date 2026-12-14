using UnityEngine;

namespace MonteHua
{
    // Onda de energía que lanza el rival azul en su segunda fase.
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class OndaRival : MonoBehaviour
    {
        const float Duracion = 3f;
        const float AnchoPorDefecto = 0.5f;
        const float AltoPorDefecto = 0.9f;
        const int PixelesPorUnidad = 100;
        static readonly Color ColorPorDefecto = new Color(0.5f, 0.7f, 1f, 0.85f);

        static Sprite spritePorDefecto;

        [SerializeField] float velocidad = 6f;
        [SerializeField] Sprite[] cuadros = new Sprite[0];

        SpriteRenderer dibujo;
        Collider2D colision;
        int direccion = 1;
        float tiempoRestante;

        void Awake()
        {
            dibujo = GetComponent<SpriteRenderer>();
            colision = GetComponent<Collider2D>();
            tiempoRestante = Duracion;
            if (dibujo && !dibujo.sprite)
            {
                dibujo.sprite = ObtenerSpritePorDefecto();
                dibujo.color = ColorPorDefecto;
            }
        }

        public void Lanzar(int direccion)
        {
            this.direccion = direccion < 0 ? -1 : 1;
            Sonido.Tocar("onda", .5f);
            tiempoRestante = Duracion;
            if (dibujo) dibujo.flipX = this.direccion < 0;
        }

        void Update()
        {
            transform.position += Vector3.right * (direccion * velocidad * Time.deltaTime);

            Jugador jugador = Jugador.Actual;
            if (jugador && jugador.Colision && ObtenerLimites().Intersects(jugador.Colision.bounds))
            {
                jugador.RecibirGolpe(1, transform.position);
                Destroy(gameObject);
                return;
            }

            tiempoRestante -= Time.deltaTime;
            if (tiempoRestante <= 0f) Destroy(gameObject);
            else if (dibujo && cuadros.Length >= 3)
                dibujo.sprite = cuadros[Duracion - tiempoRestante < 0.12f ? 0 : tiempoRestante < 0.35f ? 2 : 1];
        }

        Bounds ObtenerLimites()
        {
            if (colision) return colision.bounds;
            if (dibujo)
            {
                // El dibujo tiene márgenes y chispas; el golpe solo cuenta en la ola.
                Bounds limites = dibujo.bounds;
                limites.size = new Vector3(limites.size.x * 0.55f, limites.size.y * 0.7f, 1f);
                limites.center -= new Vector3(0f, limites.extents.y * 0.3f, 0f);
                return limites;
            }
            Vector3 centro = transform.position + Vector3.up * (AltoPorDefecto * 0.5f);
            return new Bounds(centro, new Vector3(AnchoPorDefecto, AltoPorDefecto, 1f));
        }

        // Rectángulo 0.5 x 0.9 con pivote abajo para avanzar apoyado en el suelo.
        static Sprite ObtenerSpritePorDefecto()
        {
            if (spritePorDefecto) return spritePorDefecto;
            int ancho = Mathf.RoundToInt(AnchoPorDefecto * PixelesPorUnidad);
            int alto = Mathf.RoundToInt(AltoPorDefecto * PixelesPorUnidad);
            Texture2D textura = new Texture2D(ancho, alto, TextureFormat.RGBA32, false);
            textura.wrapMode = TextureWrapMode.Clamp;
            Color32[] pixeles = new Color32[ancho * alto];
            Color32 blanco = new Color32(255, 255, 255, 255);
            for (int i = 0; i < pixeles.Length; i++) pixeles[i] = blanco;
            textura.SetPixels32(pixeles);
            textura.Apply(false, false);
            spritePorDefecto = Sprite.Create(
                textura,
                new Rect(0f, 0f, ancho, alto),
                new Vector2(0.5f, 0f),
                PixelesPorUnidad,
                0,
                SpriteMeshType.FullRect);
            return spritePorDefecto;
        }
    }
}
