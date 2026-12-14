using System.Collections.Generic;
using System.Linq;

namespace MonteHua
{
    // Objetos recogidos y resultado de cada nivel, consultados con LINQ.
    public sealed class Inventario
    {
        readonly Dictionary<string, int> objetos = new Dictionary<string, int>();
        readonly List<RegistroNivel> registros = new List<RegistroNivel>();

        public IReadOnlyList<RegistroNivel> Registros => registros;
        public int TotalObjetos => objetos.Values.Sum();
        public int PuntajeTotal => registros.Sum(r => r.puntaje);
        public float TiempoTotal => registros.Sum(r => r.tiempo);

        public void Agregar(string nombre, int cantidad = 1)
        {
            if (string.IsNullOrWhiteSpace(nombre) || cantidad <= 0) return;
            objetos.TryGetValue(nombre, out int actual);
            objetos[nombre] = actual + cantidad;
        }

        public int Cantidad(string nombre) => objetos.TryGetValue(nombre, out int cantidad) ? cantidad : 0;

        public void Registrar(RegistroNivel registro)
        {
            registros.RemoveAll(r => r.nivel == registro.nivel);
            registros.Add(registro);
        }

        public IEnumerable<RegistroNivel> NivelesPorTiempo() => registros.OrderBy(r => r.tiempo);

        public IEnumerable<string> ListaObjetos() =>
            objetos.Where(o => o.Value > 0).OrderByDescending(o => o.Value).Select(o => o.Key + " x" + o.Value);

        public void Limpiar()
        {
            objetos.Clear();
            registros.Clear();
        }

        public List<ObjetoGuardado> ObjetosParaGuardar() =>
            objetos.Select(o => new ObjetoGuardado(o.Key, o.Value)).ToList();

        public void Cargar(DatosPartida datos)
        {
            Limpiar();
            if (datos.objetos != null)
                foreach (var objeto in datos.objetos) Agregar(objeto.nombre, objeto.cantidad);
            if (datos.registros != null) registros.AddRange(datos.registros);
        }
    }
}
