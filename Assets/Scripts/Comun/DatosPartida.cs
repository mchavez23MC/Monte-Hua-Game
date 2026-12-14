using System;
using System.Collections.Generic;

namespace MonteHua
{
    // Lo que se escribe en el archivo de guardado.
    [Serializable]
    public sealed class DatosPartida
    {
        public int nivel;
        public int vidas;
        public int puntaje;
        public int punto = -1;
        public int nivelPunto = -1;
        public string fecha;
        public List<ObjetoGuardado> objetos = new List<ObjetoGuardado>();
        public List<RegistroNivel> registros = new List<RegistroNivel>();

        public DatosPartida() { }

        public DatosPartida(int nivel, int vidas, int puntaje, Inventario inventario)
        {
            this.nivel = nivel;
            this.vidas = vidas;
            this.puntaje = puntaje;
            fecha = DateTime.Now.ToString("yyyy-MM-dd HH:mm");
            objetos = inventario.ObjetosParaGuardar();
            registros = new List<RegistroNivel>(inventario.Registros);
        }

        public bool EsValida() => nivel >= 0 && nivel <= GameManager.TotalNiveles && vidas > 0 && vidas <= GameManager.VidasMaximas && puntaje >= 0;
    }
}
