using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace K36TrajectorySimulator.Core
{
    public class AtmosphereModel
    {
        public double GetDensity(double h) // h в метрах
        {
            if (h < 11000) return 1.225 * Math.Pow(1 - 0.000022558 * h, 4.25588); // тропосфера
            if (h < 20000) return 0.3639 * Math.Exp(-0.0001577 * (h - 11000));
            return 0.088; // грубо выше
        }

        public double GetSpeedOfSound(double h) => 340.3 * Math.Sqrt(GetTemperature(h) / 288.15);

        private double GetTemperature(double h)
        {
            if (h < 11000) return 288.15 - 0.0065 * h;
            return 216.65;
        }
    }
}
