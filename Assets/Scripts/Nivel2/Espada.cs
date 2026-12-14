using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MonteHua
{
    // Tajo de espada en tres direcciones, con rebote hacia abajo.
    [RequireComponent(typeof(Jugador))]
    public sealed class Espada : MonoBehaviour
    {
        static readonly Color ColorRastro = new Color(0.93f, 0.25f, 0.45f, 0.95f);

        [SerializeField] LayerMask capaGolpeable = ~0;
        [SerializeField] float recarga = 0.33f;
        [SerializeField] int danio = 1;
        [SerializeField] float fuerzaEmpuje = 5f;
        [SerializeField] float pausaImpacto = 0.05f;
        [SerializeField] float duracionRastro = 0.12f;
        [SerializeField] Vector2 centroLado = new Vector2(1.3f, 1.2f);
        [SerializeField] Vector2 tamanoLado = new Vector2(2.2f, 1.5f);
        [SerializeField] Vector2 centroArriba = new Vector2(0f, 2.9f);
        [SerializeField] Vector2 tamanoArriba = new Vector2(1.3f, 1.7f);
        [SerializeField] Vector2 centroAbajo = new Vector2(0f, -0.4f);
        [SerializeField] Vector2 tamanoAbajo = new Vector2(1.3f, 1.5f);
        [SerializeField] Sprite[] cuadrosTajo = new Sprite[0];
        [SerializeField] Sprite[] cuadrosImpacto = new Sprite[0];

        readonly HashSet<IDaniable> golpeados = new HashSet<IDaniable>();

        Jugador jugador;
        SpriteRenderer rastro;
        Texture2D texturaRastro;
        Sprite spriteRastro;
        float tiempoRecarga;
        float tiempoRastro;
        Coroutine corrutinaPausa;

        void Awake()
        {
            jugador = GetComponent<Jugador>();
            CrearRastro();
        }

        void OnDisable()
        {
            if (corrutinaPausa != null)
            {
                if (Time.timeScale == 0f) Time.timeScale = 1f;
                corrutinaPausa = null;
            }
        }

        void OnDestroy()
        {
            if (spriteRastro) Destroy(spriteRastro);
            if (texturaRastro) Destroy(texturaRastro);
        }

        void Update()
        {
            if (Time.timeScale <= 0f) return;

            float dt = Time.deltaTime;
            tiempoRecarga = Mathf.Max(0f, tiempoRecarga - dt);

            if (tiempoRastro > 0f)
            {
                tiempoRastro -= dt;
                if (rastro)
                {
                    var color = ColorDelRastro;
                    color.a *= Mathf.Clamp01(tiempoRastro / duracionRastro);
                    rastro.color = color;
                    if (cuadrosTajo.Length > 0)
                    {
                        float avance = 1f - tiempoRastro / duracionRastro;
                        rastro.sprite = cuadrosTajo[Mathf.Min(cuadrosTajo.Length - 1, Mathf.FloorToInt(avance * cuadrosTajo.Length))];
                    }
                    if (tiempoRastro <= 0f) rastro.enabled = false;
                }
            }

            if (jugador.Vida <= 0 || jugador.Estado == EstadoJugador.Herido || jugador.Estado == EstadoJugador.Dash)
                return;

            // Clic izquierdo ataca; J queda como tecla alterna.
            if (tiempoRecarga <= 0f && (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.J)))
                Atacar();
        }

        // Con dibujos propios el tajo va en sus colores; si no, se tiñe de rosa.
        Color ColorDelRastro => cuadrosTajo.Length > 0 ? Color.white : ColorRastro;

        void CrearRastro()
        {
            // Media luna que se abre hacia la derecha; se gira según el tajo.
            const int lado = 64;
            texturaRastro = new Texture2D(lado, lado);
            var pixeles = new Color[lado * lado];
            for (int y = 0; y < lado; y++)
                for (int x = 0; x < lado; x++)
                {
                    float u = (x + .5f) / lado * 2f - 1f, v = (y + .5f) / lado * 2f - 1f;
                    float fuera = 1f - new Vector2(u + .2f, v).magnitude;
                    float dentro = new Vector2(u + .65f, v * 1.15f).magnitude - 1f;
                    float alfa = Mathf.Clamp01(Mathf.Min(fuera, dentro) * 12f) * Mathf.Clamp01(u + .9f);
                    pixeles[y * lado + x] = new Color(1f, 1f, 1f, alfa);
                }
            texturaRastro.SetPixels(pixeles);
            texturaRastro.Apply();

            spriteRastro = Sprite.Create(texturaRastro, new Rect(0f, 0f, lado, lado), new Vector2(0.5f, 0.5f), lado);

            GameObject hijo = new GameObject("RastroTajo");
            hijo.transform.SetParent(transform, false);
            rastro = hijo.AddComponent<SpriteRenderer>();
            rastro.sprite = cuadrosTajo.Length > 0 ? cuadrosTajo[0] : spriteRastro;
            rastro.color = ColorDelRastro;
            SpriteRenderer dibujoJugador = GetComponent<SpriteRenderer>();
            rastro.sortingOrder = dibujoJugador ? dibujoJugador.sortingOrder + 1 : 11;
            rastro.enabled = false;
        }

        void Atacar()
        {
            bool arriba = Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow);
            bool abajo = Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow);
            int direccion = arriba ? 1 : (abajo && !jugador.EnSuelo ? -1 : 0);

            tiempoRecarga = recarga;
            jugador.IniciarTajo(direccion);

            Vector2 centroRelativo;
            Vector2 tamano;
            Vector2 vectorDireccion;
            if (direccion > 0)
            {
                centroRelativo = centroArriba;
                tamano = tamanoArriba;
                vectorDireccion = Vector2.up;
            }
            else if (direccion < 0)
            {
                centroRelativo = centroAbajo;
                tamano = tamanoAbajo;
                vectorDireccion = Vector2.down;
            }
            else
            {
                centroRelativo = new Vector2(jugador.Mirando * centroLado.x, centroLado.y);
                tamano = tamanoLado;
                vectorDireccion = new Vector2(jugador.Mirando, 0f);
            }

            MostrarRastro(centroRelativo, tamano, vectorDireccion);
            Sonido.Tocar("tajo", .7f);

            golpeados.Clear();
            bool acertoDaniable = false;
            bool tocoPuas = false;

            Vector2 centroMundo = (Vector2)transform.position + centroRelativo;
            Collider2D[] tocados = Physics2D.OverlapBoxAll(centroMundo, tamano, 0f, capaGolpeable);
            for (int i = 0; i < tocados.Length; i++)
            {
                Collider2D col = tocados[i];
                if (!col || col.transform.IsChildOf(transform)) continue;

                if (col.GetComponentInParent<Puas>() != null)
                    tocoPuas = true;

                IDaniable objetivo = col.GetComponentInParent<IDaniable>();
                if (objetivo == null || ReferenceEquals(objetivo, jugador)) continue;
                if (!golpeados.Add(objetivo)) continue;

                objetivo.RecibirDanio(danio);
                Efecto.MostrarConAlto(cuadrosImpacto, col.bounds.center, 1.5f, 20);
                if (objetivo is Enemigo enemigo)
                    enemigo.Empujar(vectorDireccion * fuerzaEmpuje);
                acertoDaniable = true;
            }

            if (acertoDaniable)
            {
                jugador.SumarQi(1);
                Sonido.Tocar("golpe");
            }

            bool rebotar = direccion < 0 && (acertoDaniable || tocoPuas);
            if (rebotar) jugador.Rebotar();

            if (acertoDaniable || rebotar) IniciarPausaImpacto();
        }

        // Compensa la escala del jugador para que el rastro coincida con el área en unidades de mundo.
        void MostrarRastro(Vector2 centroRelativo, Vector2 tamano, Vector2 hacia)
        {
            if (!rastro) return;
            Vector3 escalaPadre = transform.lossyScale;
            float ex = Mathf.Abs(escalaPadre.x) > 0.0001f ? escalaPadre.x : 1f;
            float ey = Mathf.Abs(escalaPadre.y) > 0.0001f ? escalaPadre.y : 1f;
            bool vertical = Mathf.Abs(hacia.y) > 0.5f;
            if (cuadrosTajo.Length > 0) rastro.sprite = cuadrosTajo[0];
            Vector2 medida = rastro.sprite ? (Vector2)rastro.sprite.bounds.size : Vector2.one;
            rastro.transform.localPosition = new Vector3(centroRelativo.x / ex, centroRelativo.y / ey, 0f);
            rastro.transform.rotation = Quaternion.Euler(0f, 0f, vertical ? 90f * Mathf.Sign(hacia.y) : 0f);
            rastro.flipX = !vertical && hacia.x < 0f;
            rastro.transform.localScale = vertical
                ? new Vector3(tamano.y / Mathf.Abs(ey) / medida.x, tamano.x / Mathf.Abs(ex) / medida.y, 1f)
                : new Vector3(tamano.x / Mathf.Abs(ex) / medida.x, tamano.y / Mathf.Abs(ey) / medida.y, 1f);
            rastro.color = ColorDelRastro;
            rastro.enabled = true;
            tiempoRastro = duracionRastro;
        }

        void IniciarPausaImpacto()
        {
            if (pausaImpacto <= 0f || Time.timeScale <= 0f || corrutinaPausa != null) return;
            corrutinaPausa = StartCoroutine(PausaImpacto());
        }

        IEnumerator PausaImpacto()
        {
            Time.timeScale = 0f;
            yield return new WaitForSecondsRealtime(pausaImpacto);
            if (Time.timeScale == 0f) Time.timeScale = 1f;
            corrutinaPausa = null;
        }

        void OnDrawGizmosSelected()
        {
            Gizmos.color = ColorRastro;
            Vector2 pies = transform.position;
            int lado = jugador ? jugador.Mirando : 1;
            Gizmos.DrawWireCube(pies + new Vector2(lado * centroLado.x, centroLado.y), tamanoLado);
            Gizmos.DrawWireCube(pies + centroArriba, tamanoArriba);
            Gizmos.DrawWireCube(pies + centroAbajo, tamanoAbajo);
        }
    }
}
