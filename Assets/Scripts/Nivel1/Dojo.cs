using System;
using System.Collections.Generic;

namespace MonteHua
{
    public enum Move { Arrive, Idle, Walk, Run, Jump, Land, Dash, Fist, Hurt, Win, Lost }

    public struct Controls
    {
        public int Axis;
        public bool Jump, Dash, Punch;
    }

    // Simulation coordinates use the source artwork's pixels, with the floor at Y = 0.
    public sealed class Dojo
    {
        public const int TotalSeals = 9;
        public Move State { get; private set; }
        public double X { get; internal set; }
        public double Y { get; private set; }
        public double Age { get; private set; }
        public double Clock { get; private set; }
        public double Distance { get; private set; }
        public double CameraLeft { get; private set; }
        public double DashCooldown { get; private set; }
        public double Target { get; private set; }
        public double HitFlash { get; private set; }
        public double WaveX { get; private set; }
        public double NextPulse { get; internal set; }
        public double Immunity { get; private set; }
        public double DashStart { get; private set; }
        public double BurstX { get; private set; }
        public double BurstAge { get; private set; }
        public int Face { get; private set; }
        public int Health { get; private set; }
        public int Seals { get; private set; }
        public int Strength => Current != null ? Current.Vida : 0;
        public int WaveDir { get; private set; }
        public bool Practice { get; private set; }
        public bool Started { get; private set; }
        public bool Wave { get; private set; }
        public Seal Current { get; private set; }
        List<Seal> seals;
        double vy, speed, bufferedJump, bufferedPunch, combo, stun, wait;
        bool didHit, airDash;

        public Dojo() { Reset(false); }

        public void Reset(bool practice, int health = 5)
        {
            X = 426;
            Y = 310;
            CameraLeft = Clock = vy = speed = Immunity = combo = stun = wait = 0;
            HitFlash = bufferedJump = bufferedPunch = DashCooldown = 0;
            BurstAge = 10;
            Face = 1;
            Health = Math.Max(1, Math.Min(5, health));
            Seals = 0;
            Target = 950;
            Practice = practice;
            if (practice)
            {
                seals = null;
                Current = new TrainingSeal();
            }
            else
            {
                seals = new List<Seal>
                {
                    new TrainingSeal(),
                    new WaveSeal(),
                    new WaveSeal(),
                    new WaveSeal(),
                    new TwinSeal(),
                    new WaveSeal(),
                    new TwinSeal(),
                    new TwinSeal(),
                    new TwinSeal()
                };
                Current = seals[0];
            }
            NextPulse = Current.FirstPulse;
            Started = Wave = airDash = false;
            Enter(Move.Arrive);
        }

        void Enter(Move next)
        {
            State = next;
            Age = Distance = 0;
            didHit = false;
        }

        public bool Finished() => State == Move.Win || State == Move.Lost;
        public bool Attacking() => State == Move.Fist;

        // Input edges are recorded once, even when a frame needs multiple physics substeps.
        public void Tick(double seconds, Controls input)
        {
            if (Finished()) return;
            if (input.Jump) bufferedJump = .14;
            if (input.Punch) bufferedPunch = .16;
            if (input.Axis != 0 || input.Punch || input.Dash || input.Jump) Started = true;
            double remaining = Math.Min(.1, seconds);
            while (remaining > .0000001 && !Finished())
            {
                double dt = Math.Min(1.0 / 120, remaining);
                Step(dt, input);
                remaining -= dt;
                input.Dash = false;
            }
        }

        void Step(double dt, Controls input)
        {
            if (stun > 0) { stun -= dt; return; }
            Age += dt;
            Clock += dt;
            BurstAge += dt;
            bufferedJump -= dt;
            bufferedPunch -= dt;
            combo -= dt;
            DashCooldown = Math.Max(0, DashCooldown - dt);
            Immunity = Math.Max(0, Immunity - dt);
            HitFlash = Math.Max(0, HitFlash - dt);

            if (State == Move.Arrive && Age >= .57) Enter(Move.Land);
            if (State == Move.Land && Age >= .105) Enter(Move.Idle);
            if (State == Move.Hurt && Age >= .46) Enter(Move.Idle);
            if (State == Move.Dash && Age >= .315) Enter(Y > 0 ? Move.Jump : Move.Idle);
            if (Attacking() && Age >= .3) Enter(Move.Idle);

            bool free = State == Move.Idle || State == Move.Walk || State == Move.Run || State == Move.Jump;
            if (free)
            {
                if (input.Axis != 0) Face = input.Axis;
                if (input.Dash && DashCooldown <= 0 && !airDash)
                {
                    DashStart = X;
                    DashCooldown = .85;
                    airDash = Y > 0;
                    speed = 0;
                    Enter(Move.Dash);
                }
                else if (bufferedJump > 0 && Y <= 0)
                {
                    bufferedJump = 0;
                    vy = 874;
                    Enter(Move.Jump);
                }
                else if (bufferedPunch > 0 && Y <= 0)
                {
                    bufferedPunch = speed = 0;
                    combo = .79;
                    Enter(Move.Fist);
                }
            }

            double oldX = X;
            if (State == Move.Arrive)
                Y = 310 * Math.Max(0, 1 - Age * Age / (.57 * .57));
            else if (State == Move.Dash)
            {
                double u = Math.Max(0, Math.Min(1, (Age - .042) / .20));
                X = DashStart + Face * 373 * (1 - (1-u) * (1-u));
            }
            else if (State == Move.Hurt)
                X += speed * dt * Math.Max(0, 1 - Age / .25);
            else if (Attacking())
            {
                // Un solo tajo de espada: golpea una vez, a la altura del sello.
                if (!didHit && Age >= .08)
                {
                    didHit = true;
                    if (wait <= 0 && Math.Abs(Target - X) <= 190 && (Target - X) * Face > -57)
                        Contact();
                }
            }
            else if (State != Move.Arrive && State != Move.Land)
            {
                double goal = input.Axis * 560;
                double change = dt * (Y > 0 ? 3250 : 4400);
                speed += Math.Max(-change, Math.Min(change, goal - speed));
                X += speed * dt;
            }
            X = Math.Max(157, Math.Min(1826, X));
            if (State != Move.Arrive && State != Move.Dash && (Y > 0 || vy > 0))
            {
                vy -= 1590 * dt;
                Y += vy * dt;
                if (Y <= 0)
                {
                    Y = vy = 0;
                    airDash = false;
                    if (State == Move.Jump) Enter(Move.Land);
                }
            }
            if (State == Move.Idle || State == Move.Run || State == Move.Walk)
            {
                double advance = Math.Abs(X - oldX);
                Move motion = advance < .0001 ? Move.Idle : Math.Abs(speed) > 335 ? Move.Run : Move.Walk;
                if (motion != State) Enter(motion);
                Distance += advance;
            }
            CameraLeft += (Math.Max(0, Math.Min(575, X - 704)) - CameraLeft) * (1 - Math.Exp(-8 * dt));
            if (!Finished()) Trial(dt);
        }

        void Contact()
        {
            Current.RecibirDanio(1);
            stun = .04;
            HitFlash = .17;
            BurstX = Target;
            BurstAge = 0;
            if (!Current.Broken) return;
            Seals++;
            Wave = false;
            wait = .68;
            if (Seals == TotalSeals && !Practice) Enter(Move.Win);
        }

        void Trial(double dt)
        {
            if (wait > 0)
            {
                wait -= dt;
                if (wait <= 0)
                {
                    Target = Seals % 3 == 1 ? 1590 : Seals % 3 == 2 ? 362 : 950;
                    if (Practice) Current = new TrainingSeal();
                    else if (Seals < seals.Count) Current = seals[Seals];
                    NextPulse = Current.FirstPulse;
                }
                return;
            }
            if (Practice || !Started || !Current.Pulses) return;
            NextPulse -= dt;
            if (NextPulse <= 0)
            {
                WaveX = Target;
                WaveDir = X < Target ? -1 : 1;
                Wave = true;
                NextPulse = Current.Interval;
            }
            if (!Wave) return;
            WaveX += WaveDir * Current.WaveSpeed * dt;
            if (WaveX < -45 || WaveX > 2030) Wave = false;
            if (Math.Abs(WaveX - X) > 48 || Y > 65 || State == Move.Dash || Immunity > 0) return;
            Wave = false;
            Health--;
            Immunity = 1.05;
            speed = WaveDir * 535;
            vy = Y = 0;
            airDash = false;
            Enter(Health <= 0 ? Move.Lost : Move.Hurt);
        }

        // The approved cycles are addressed by distance so cadence survives acceleration.
        public int SpriteIndex()
        {
            double t = Age;
            switch (State)
            {
                case Move.Arrive: return 4;
                case Move.Land: return 2;
                case Move.Walk: return 36 + (int)Math.Floor(Distance / 240 * 60) % 60;
                case Move.Run: return 96 + (int)Math.Floor(Distance / 360 * 30) % 30;
                case Move.Jump: return vy > 144 ? 3 : vy > -144 ? 15 : 4;
                case Move.Dash: return t < .042 ? 30 : t < .085 ? 5 : t < .217 ? 31 : t < .245 ? 5 : 32;
                case Move.Fist: return t < .08 ? 33 : t < .21 ? 13 : 24;
                case Move.Hurt: return t < .14 ? 16 : t < .30 ? 17 : 2;
                case Move.Lost: return 17;
                case Move.Win: return 0;
                default: return combo > 0 ? 24 : 0;
            }
        }

        public double DisplayHeight()
        {
            if (State == Move.Dash && Age >= .042 && Age < .245)
                return Y + 18 + 30 * Math.Sin(Math.PI * (Age - .042) / .203);
            return Y;
        }
    }
}
