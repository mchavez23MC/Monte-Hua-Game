namespace MonteHua
{
    // Objetos que el jugador puede recoger y que pasan al inventario.
    public interface IRecolectable
    {
        string Nombre { get; }
        void Recolectar();
    }
}
