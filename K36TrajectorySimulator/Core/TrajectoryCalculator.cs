using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Numerics;
using K36TrajectorySimulator.Models;

namespace K36TrajectorySimulator.Core
{
    public class TrajectoryCalculator
    {
        private readonly AerodynamicsK36 _aero = new();
        private readonly AtmosphereModel _atm = new();

        public List<TrajectoryPoint> Simulate(EjectionInput input, double simTime = 10.0, double dt = 0.005)
        {
            var points = new List<TrajectoryPoint>();
            var state = InitializeState(input);

            double t = 0.0;

            while (t < simTime && state.Position.Y > -300 && points.Count < 2000)
            {
                // Runge-Kutta 4 порядка
                var k1 = ComputeDerivatives(state, input);
                var tempState2 = CloneState(state);
                tempState2.Velocity += k1.acc * (float)(dt * 0.5);
                tempState2.Position += tempState2.Velocity * (float)(dt * 0.5);
                var k2 = ComputeDerivatives(tempState2, input);

                var tempState3 = CloneState(state);
                tempState3.Velocity += k2.acc * (float)(dt * 0.5);
                tempState3.Position += tempState3.Velocity * (float)(dt * 0.5);
                var k3 = ComputeDerivatives(tempState3, input);

                var tempState4 = CloneState(state);
                tempState4.Velocity += k3.acc * (float)dt;
                tempState4.Position += tempState4.Velocity * (float)dt;
                var k4 = ComputeDerivatives(tempState4, input);

                // Обновление состояния
                Vector3 deltaVel = (k1.acc + 2 * k2.acc + 2 * k3.acc + k4.acc) * (float)(dt / 6.0);
                state.Velocity += deltaVel;
                state.Position += state.Velocity * (float)dt;

                state.Time = t;

                // Импульс от РУ К-36
                if (t < 0.45)
                {
                    double thrustAcc = (t < 0.15) ? 160.0 : 40.0;
                    state.Velocity += new Vector3(0, (float)(thrustAcc * dt), 0);
                }

                if (double.IsNaN(state.Position.Y) || double.IsInfinity(state.Position.Y) || state.Position.Y > 15000)
                    break;

                points.Add(new TrajectoryPoint(
                    t,
                    state.Position.X, state.Position.Y, state.Position.Z,
                    state.Velocity.X, state.Velocity.Y, state.Velocity.Z,
                    state.AlphaDeg,
                    1.0, 4.0, 1.0,
                    0, 0, 0
                ));

                t += dt;
            }

            return points;
        }

        private (Vector3 acc, double alphaDot) ComputeDerivatives(StateVector s, EjectionInput input)
        {
            var aero = _aero.CalculateAeroForce(s, input);
            var gravity = new Vector3(0, -9.81f * (float)s.Mass, 0);
            return ((aero + gravity) / (float)s.Mass, 0.0);
        }

        private StateVector CloneState(StateVector s)
        {
            return new StateVector
            {
                Position = s.Position,
                Velocity = s.Velocity,
                AlphaDeg = s.AlphaDeg,
                Mass = s.Mass,
                Time = s.Time
            };
        }

        private StateVector InitializeState(EjectionInput input)
        {
            double Vc = input.VcKmh / 3.6;
            double gammaRad = input.GammaXDeg * Math.PI / 180.0;

            return new StateVector
            {
                Position = new Vector3(0, (float)input.HeightM, 0),
                Velocity = new Vector3((float)(Vc * Math.Cos(gammaRad)),
                                     (float)(Vc * Math.Sin(gammaRad) + 25.0), 0),
                Mass = input.MassKg,
                AlphaDeg = 14.0
            };
        }
    }
}