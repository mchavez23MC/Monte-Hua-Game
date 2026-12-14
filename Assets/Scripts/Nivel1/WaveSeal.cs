namespace MonteHua
{
    // Sello estándar que lanza ondas de energía a ritmo constante.
    public sealed class WaveSeal : Seal
    {
        public override int Strength => 3;
        public override string Name => "Sello de onda";
    }
}
