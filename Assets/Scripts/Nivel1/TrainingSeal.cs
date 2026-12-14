namespace MonteHua
{
    // Sello de práctica sin ondas para calentar al inicio o entrenar.
    public sealed class TrainingSeal : Seal
    {
        public override int Strength => 3;
        public override string Name => "Sello de práctica";
        public override bool Pulses => false;
    }
}
