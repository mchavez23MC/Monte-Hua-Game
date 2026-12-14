namespace MonteHua
{
    // Textos que se repiten en el HUD y en la pantalla final.
    public static class Formato
    {
        public static string Tiempo(float segundos)
        {
            int minutos = (int)(segundos / 60f);
            return minutos + ":" + (segundos - minutos * 60).ToString("00.00");
        }
    }
}
