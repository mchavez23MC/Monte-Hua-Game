using System;

namespace MonteHua
{
    // Par nombre y cantidad, porque JsonUtility no guarda diccionarios.
    [Serializable]
    public struct ObjetoGuardado
    {
        public string nombre;
        public int cantidad;

        public ObjetoGuardado(string nombre, int cantidad)
        {
            this.nombre = nombre;
            this.cantidad = cantidad;
        }
    }
}
