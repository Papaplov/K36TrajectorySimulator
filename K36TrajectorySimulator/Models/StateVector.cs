using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using System.Numerics;

namespace K36TrajectorySimulator.Models
{
    public class StateVector
    {
        public Vector3 Position { get; set; } = Vector3.Zero;
        public Vector3 Velocity { get; set; } = Vector3.Zero;

        public double AlphaDeg { get; set; } = 0;
        public double Mass { get; set; } = 110.0;
        public double Time { get; set; } = 0.0;

        public double AlphaRad => AlphaDeg * Math.PI / 180.0;
        public double Speed => Velocity.Length();

        // Перегрузки (заглушка)
        public double Nx { get; set; } = 1.0;
        public double Ny { get; set; } = 5.0;
        public double Nz { get; set; } = 1.0;

        public double ThetaX { get; set; } = 0;
        public double ThetaY { get; set; } = 0;
        public double ThetaZ { get; set; } = 0;
    }
}