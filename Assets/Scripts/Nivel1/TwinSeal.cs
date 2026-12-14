namespace MonteHua
{
    // Sello reforzado con más resistencia y ondas más rápidas.
    public sealed class TwinSeal : Seal
    {
        public override int Strength => 5;
        public override string Name => "Sello doble";
        public override double FirstPulse => 3.2;
        public override double Interval => 2.6;
        public override double WaveSpeed => 520;
    }
}
