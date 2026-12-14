using System;

namespace MonteHua
{
    // Base abstracta de los sellos que aparecen en el patio.
    public abstract class Seal : IDaniable
    {
        public int Vida { get; private set; }
        public bool Broken => Vida <= 0;
        public abstract int Strength { get; }
        public abstract string Name { get; }
        public virtual bool Pulses => true;
        public virtual double FirstPulse => 3.9;
        public virtual double Interval => 3.65;
        public virtual double WaveSpeed => 423;

        protected Seal()
        {
            Vida = Strength;
        }

        public virtual void RecibirDanio(int cantidad)
        {
            if (cantidad <= 0) return;
            Vida = Math.Max(0, Vida - cantidad);
        }
    }
}
