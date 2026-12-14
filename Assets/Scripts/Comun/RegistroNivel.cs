using System;

namespace MonteHua
{
    // Puntaje y tiempo con que se terminó un nivel.
    [Serializable]
    public struct RegistroNivel
    {
        public int nivel;
        public int puntaje;
        public float tiempo;

        public RegistroNivel(int nivel, int puntaje, float tiempo)
        {
            this.nivel = nivel;
            this.puntaje = puntaje;
            this.tiempo = tiempo;
        }
    }
}
