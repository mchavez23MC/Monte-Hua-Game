using UnityEngine;

namespace MonteHua
{
    // Animación corta que se borra sola: tajos, impactos, auras y derrotas.
    public sealed class Efecto : MonoBehaviour
    {
        Sprite[] cuadros;
        SpriteRenderer dibujo;
        float porCuadro;
        float tiempo;
        bool desvanecer;
        bool repetir;
        float duracion;

        public static Efecto Mostrar(Sprite[] cuadros, Vector3 posicion, float escala, int orden,
            bool voltear = false, float cuadrosPorSegundo = 14f, bool desvanecer = false)
        {
            if (cuadros == null || cuadros.Length == 0) return null;
            var objeto = new GameObject("Efecto");
            objeto.transform.position = posicion;
            objeto.transform.localScale = new Vector3(escala, escala, 1f);
            var efecto = objeto.AddComponent<Efecto>();
            efecto.cuadros = cuadros;
            efecto.porCuadro = 1f / Mathf.Max(1f, cuadrosPorSegundo);
            efecto.duracion = cuadros.Length * efecto.porCuadro;
            efecto.desvanecer = desvanecer;
            efecto.dibujo = objeto.AddComponent<SpriteRenderer>();
            efecto.dibujo.sprite = cuadros[0];
            efecto.dibujo.sortingOrder = orden;
            efecto.dibujo.flipX = voltear;
            return efecto;
        }

        // Igual que Mostrar, pero el alto se da en unidades de mundo.
        public static Efecto MostrarConAlto(Sprite[] cuadros, Vector3 posicion, float alto, int orden,
            bool voltear = false, float cuadrosPorSegundo = 14f)
        {
            if (cuadros == null || cuadros.Length == 0 || !cuadros[0]) return null;
            return Mostrar(cuadros, posicion, alto / cuadros[0].bounds.size.y, orden, voltear, cuadrosPorSegundo);
        }

        // Repite la animación durante un tiempo y luego se apaga.
        public Efecto Durante(float segundos)
        {
            repetir = true;
            duracion = segundos;
            return this;
        }

        void Update()
        {
            tiempo += Time.deltaTime;
            if (tiempo >= duracion)
            {
                Destroy(gameObject);
                return;
            }
            int indice = Mathf.FloorToInt(tiempo / porCuadro);
            dibujo.sprite = cuadros[repetir ? indice % cuadros.Length : Mathf.Min(indice, cuadros.Length - 1)];

            float restante = duracion - tiempo;
            if (desvanecer || repetir)
            {
                var color = dibujo.color;
                color.a = Mathf.Clamp01(restante / Mathf.Min(0.4f, duracion));
                dibujo.color = color;
            }
        }
    }
}
