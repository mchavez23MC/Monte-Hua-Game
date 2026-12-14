using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace MonteHua
{
    // Resumen de la partida al terminar el último nivel.
    public sealed class PantallaFinal : MonoBehaviour
    {
        [SerializeField] Text textoResumen = null;

        void Start()
        {
            var juego = GameManager.Instancia;
            var inventario = juego.Inventario;
            string niveles = string.Join("\n", inventario.NivelesPorTiempo()
                .Select(r => "Nivel " + r.nivel + "   " + Formato.Tiempo(r.tiempo) + "   " + r.puntaje + " pts"));
            string objetos = inventario.TotalObjetos > 0 ? string.Join(", ", inventario.ListaObjetos()) : "ninguno";

            if (textoResumen)
                textoResumen.text = "Puntaje  " + juego.Puntaje
                    + "\nTiempo total  " + Formato.Tiempo(inventario.TiempoTotal)
                    + "\nVidas  " + juego.Vidas
                    + "\nObjetos  " + objetos
                    + "\n\n" + niveles;
        }

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Escape)) VolverAlMenu();
        }

        public void VolverAlMenu() => GameManager.Instancia.IrAlMenu();
    }
}
