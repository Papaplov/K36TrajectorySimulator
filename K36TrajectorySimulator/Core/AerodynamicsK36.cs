using K36TrajectorySimulator.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using System.Numerics;
using K36TrajectorySimulator.Models;

namespace K36TrajectorySimulator.Core
{
    public class AerodynamicsK36
    {
        private readonly AtmosphereModel _atm = new();

        public Vector3 CalculateAeroForce(StateVector state, EjectionInput input)
        {
            double rho = _atm.GetDensity(state.Position.Y);
            double V = state.Speed;
            if (V < 1) return Vector3.Zero;

            double q = 0.5 * rho * V * V;
            double S = 0.85;

            var (Cx, Cy) = GetCoefficients(state.AlphaDeg, V / _atm.GetSpeedOfSound(state.Position.Y));

            double Fx = -Cx * q * S;
            double Fy = Cy * q * S;

            double cosA = Math.Cos(state.AlphaRad);
            double sinA = Math.Sin(state.AlphaRad);

            // Явно приводим к float, так как Vector3 использует float
            return new Vector3(
                (float)(Fx * cosA + Fy * sinA),
                (float)(-Fx * sinA + Fy * cosA),
                0f
            );
        }

        private (double Cx, double Cy) GetCoefficients(double alphaDeg, double mach)
        {
            double alpha = alphaDeg * Math.PI / 180.0;
            double Cx0 = 1.1;                                 // увеличили базовое сопротивление кресла
            double Cx = Cx0 + 1.2 * Math.Abs(Math.Sin(alpha)); // сильнее растёт при больших углах атаки

            if (mach > 0.7) Cx *= 1.4;                        // влияние сжимаемости

            double Cy = 0.9 * Math.Sin(2 * alpha);

            return (Cx, Cy);
        }
    }
}
