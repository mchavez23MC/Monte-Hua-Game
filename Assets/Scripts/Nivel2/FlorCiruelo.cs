using UnityEngine;

namespace MonteHua
{
    // Flor que sueltan los enemigos y se guarda en el inventario.
    [RequireComponent(typeof(Rigidbody2D), typeof(CircleCollider2D), typeof(SpriteRenderer))]
    public sealed class FlorCiruelo : MonoBehaviour, IRecolectable
    {
        static readonly Color ColorRosa = new Color(1f, 0.54f, 0.65f, 1f);
        static Sprite spritePorDefecto;

        [SerializeField] int puntos = 10;
        [SerializeField] float esperaRecoger = 0.3f;
        [SerializeField] float duracion = 12f;
        [SerializeField] float tiempoDesvanecer = 1.5f;
        [SerializeField] Sprite[] cuadros = new Sprite[0];

        SpriteRenderer dibujo;
        Collider2D colision;
        Color colorBase = Color.white;
        float edad;
        bool recogida;

        public string Nombre => "Flor de ciruelo";

        void Awake()
        {
            dibujo = GetComponent<SpriteRenderer>();
            colision = GetComponent<Collider2D>();
            if (dibujo)
            {
                if (!dibujo.sprite) dibujo.sprite = ObtenerSpritePorDefecto();
                colorBase = dibujo.color;
            }
        }

        void Update()
        {
            if (recogida) return;
            edad += Time.deltaTime;
            if (edad >= duracion)
            {
                Destroy(gameObject);
                return;
            }

            if (dibujo && cuadros.Length > 0) dibujo.sprite = cuadros[Mathf.FloorToInt(edad * 8f) % cuadros.Length];
            ActualizarDesvanecido();
            if (edad >= esperaRecoger) ComprobarRecoleccion();
        }

        public void Recolectar()
        {
            if (recogida) return;
            recogida = true;
            Sonido.Tocar("flor", .6f);
            GameManager.Instancia.Recoger(Nombre);
            GameManager.Instancia.SumarPuntaje(puntos);
            Destroy(gameObject);
        }

        void ComprobarRecoleccion()
        {
            Jugador jugador = Jugador.Actual;
            if (!jugador || !jugador.Colision || !colision) return;
            if (colision.bounds.Intersects(jugador.Colision.bounds)) Recolectar();
        }

        void ActualizarDesvanecido()
        {
            if (!dibujo || tiempoDesvanecer <= 0f) return;
            float restante = duracion - edad;
            if (restante >= tiempoDesvanecer) return;
            Color color = colorBase;
            color.a = colorBase.a * Mathf.Clamp01(restante / tiempoDesvanecer);
            dibujo.color = color;
        }

        // Genera un círculo rosa de 16x16 si el prefab no trae sprite asignado.
        static Sprite ObtenerSpritePorDefecto()
        {
            if (spritePorDefecto) return spritePorDefecto;
            const int lado = 16;
            Texture2D textura = new Texture2D(lado, lado, TextureFormat.RGBA32, false);
            textura.filterMode = FilterMode.Point;
            Color[] pixeles = new Color[lado * lado];
            float centro = (lado - 1) * 0.5f;
            float radioCuadrado = 6.8f * 6.8f;

            for (int y = 0; y < lado; y++)
            {
                for (int x = 0; x < lado; x++)
                {
                    float dx = x - centro;
                    float dy = y - centro;
                    pixeles[y * lado + x] = dx * dx + dy * dy <= radioCuadrado ? ColorRosa : Color.clear;
                }
            }

            textura.SetPixels(pixeles);
            textura.Apply();
            spritePorDefecto = Sprite.Create(textura, new Rect(0f, 0f, lado, lado), new Vector2(0.5f, 0.5f), 64f);
            return spritePorDefecto;
        }
    }
}
