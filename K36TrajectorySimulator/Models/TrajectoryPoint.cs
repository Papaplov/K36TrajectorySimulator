using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace K36TrajectorySimulator.Models
{
    public record TrajectoryPoint(
        double TimeS,
        double X,
        double Y,
        double Z,
        double Vx,
        double Vy,
        double Vz,
        double AlphaDeg,
        double Nx,
        double Ny,
        double Nz,
        double ThetaX,
        double ThetaY,
        double ThetaZ
    );
}