using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace K36TrajectorySimulator.Models
{
    public class EjectionInput : INotifyPropertyChanged
    {
        // Самолёт
        public double VcKmh { get; set; } = 700;      // индикаторная скорость, км/ч
        public double HeightM { get; set; } = 5000;   // высота, м
        public double PitchDeg { get; set; } = 0;     // тангаж βx
        public double RollDeg { get; set; } = 0;      // крен βy
        public double YawDeg { get; set; } = 0;       // курс

        // Катапультирование
        public double VsmMs { get; set; } = 15;       // скорость выброса стреляющим механизмом, м/с
        public double GammaXDeg { get; set; } = 15;   // угол установки направляющих
        public double MassKg { get; set; } = 110;     // масса кресло + лётчик

        // Дополнительно (можно расширять)
        public double OmegaX { get; set; } = 0;       // угловые скорости
        public double OmegaY { get; set; } = 0;
        public double OmegaZ { get; set; } = 0;

        public event PropertyChangedEventHandler? PropertyChanged;
    }
}
