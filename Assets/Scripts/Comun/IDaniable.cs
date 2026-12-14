namespace MonteHua
{
    // Todo lo que puede recibir golpes en cualquier nivel.
    public interface IDaniable
    {
        int Vida { get; }
        void RecibirDanio(int cantidad);
    }
}
