using System;
using System.IO;
using UnityEngine;

namespace MonteHua
{
    // Guarda y lee la partida en JSON dentro de la carpeta de datos del juego.
    public static class SistemaGuardado
    {
        static string Ruta => Path.Combine(Application.persistentDataPath, "partida.json");

        public static bool HayPartida() => File.Exists(Ruta);

        public static bool Guardar(DatosPartida datos)
        {
            try
            {
                File.WriteAllText(Ruta, JsonUtility.ToJson(datos, true));
                return true;
            }
            catch (UnauthorizedAccessException e)
            {
                Debug.LogWarning("Sin permiso para guardar: " + e.Message);
            }
            catch (IOException e)
            {
                Debug.LogWarning("No se pudo guardar: " + e.Message);
            }
            return false;
        }

        public static DatosPartida Cargar()
        {
            try
            {
                var datos = JsonUtility.FromJson<DatosPartida>(File.ReadAllText(Ruta));
                if (datos == null || !datos.EsValida()) throw new InvalidDataException("datos fuera de rango");
                return datos;
            }
            catch (FileNotFoundException)
            {
                Debug.Log("No hay partida guardada.");
            }
            catch (Exception e) when (e is ArgumentException || e is InvalidDataException)
            {
                Debug.LogWarning("La partida guardada está dañada y se borró: " + e.Message);
                Borrar();
            }
            catch (IOException e)
            {
                Debug.LogWarning("No se pudo leer la partida: " + e.Message);
            }
            return null;
        }

        public static void Borrar()
        {
            try
            {
                if (File.Exists(Ruta)) File.Delete(Ruta);
            }
            catch (IOException e)
            {
                Debug.LogWarning("No se pudo borrar la partida: " + e.Message);
            }
        }
    }
}
