using UnityEngine;

namespace MonteHua
{
    // Los 126 dibujos de Chung Myung para usarlos en cualquier nivel.
    [CreateAssetMenu(menuName = "Monte Hua/Hoja de sprites")]
    public sealed class HojaSprites : ScriptableObject
    {
        public const int Total = 126;
        public const int InicioCaminar = 36;
        public const int InicioCorrer = 96;

        [SerializeField] Sprite[] cuadros = new Sprite[0];

        public int Cantidad => cuadros.Length;
        public bool Completa => cuadros.Length == Total && System.Array.TrueForAll(cuadros, s => s);

        public Sprite this[int indice] => cuadros[Mathf.Clamp(indice, 0, cuadros.Length - 1)];

        public void Asignar(Sprite[] nuevos)
        {
            cuadros = nuevos ?? new Sprite[0];
        }
    }
}
