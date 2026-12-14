using UnityEngine;

namespace MonteHua
{
    // Fondo del valle que se mueve más lento que la cámara.
    public sealed class Fondo : MonoBehaviour
    {
        [SerializeField] Transform camara = null;
        [SerializeField] float factor = 0.92f;
        [SerializeField] float aparecerDesde = 0f;
        [SerializeField] float aparecerHasta = 0f;

        SpriteRenderer dibujo;

        Vector3 inicio;
        Vector3 camaraInicio;

        void Start()
        {
            if (!camara && Camera.main) camara = Camera.main.transform;
            inicio = transform.position;
            dibujo = GetComponent<SpriteRenderer>();
            if (camara) camaraInicio = camara.position;
        }

        void LateUpdate()
        {
            if (!camara) return;
            Vector3 avance = camara.position - camaraInicio;
            transform.position = new Vector3(inicio.x + avance.x * factor, inicio.y + avance.y, inicio.z);

            // Una capa puede aparecer poco a poco al acercarse a una zona.
            if (dibujo && aparecerHasta > aparecerDesde)
            {
                var color = dibujo.color;
                color.a = Mathf.InverseLerp(aparecerDesde, aparecerHasta, camara.position.x);
                dibujo.color = color;
            }
        }
    }
}
