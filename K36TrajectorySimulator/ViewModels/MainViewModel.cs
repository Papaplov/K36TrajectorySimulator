using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HelixToolkit.Wpf;
using K36TrajectorySimulator.Core;
using K36TrajectorySimulator.Models;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Media3D;

namespace K36TrajectorySimulator.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        private LinesVisual3D? _trajectoryLine;
        private readonly TrajectoryCalculator _calculator = new();

        [ObservableProperty]
        private EjectionInput input = new();

        [ObservableProperty]
        private ObservableCollection<TrajectoryPoint> trajectoryPoints = new();

        [ObservableProperty]
        private string status = "Готов к расчёту";

        [RelayCommand]
        private void Calculate()
        {
            try
            {
                Status = "Расчёт траектории...";

                var points = _calculator.Simulate(Input);

                TrajectoryPoints.Clear();
                foreach (var p in points)
                    TrajectoryPoints.Add(p);

                Status = $"Расчёт завершён. Точек: {points.Count}";

                if (points.Count == 0)
                {
                    MessageBox.Show("Ошибка: расчёт вернул 0 точек траектории!", "Проблема", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                double maxHeight = points.Max(p => p.Y);
                double flightTime = points.Last().TimeS;
                double initialHeight = points.First().Y;

                MessageBox.Show($"Точек рассчитано: {points.Count}\n" +
                                $"Начальная высота: {initialHeight:F1} м\n" +
                                $"Максимальная высота: {maxHeight:F1} м\n" +
                                $"Время полёта: {flightTime:F1} с\n\n" +
                                $"Delta Y = {maxHeight - initialHeight:F1} м",
                                "Результат расчёта", MessageBoxButton.OK, MessageBoxImage.Information);

                DrawTrajectoryIn3D();
            }
            catch (Exception ex)
            {
                Status = $"Ошибка: {ex.Message}";
                MessageBox.Show(ex.ToString(), "Исключение", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DrawTrajectoryIn3D()
        {
            if (Application.Current?.MainWindow is not MainWindow mainWindow) return;
            var viewport = mainWindow.viewport;

            // Удаляем старую линию
            if (_trajectoryLine != null && viewport.Children.Contains(_trajectoryLine))
                viewport.Children.Remove(_trajectoryLine);

            var validPoints = TrajectoryPoints
                .Where(p => !double.IsNaN(p.Y) && !double.IsInfinity(p.Y))
                .ToList();

            if (validPoints.Count < 3) return;

            var points3D = new Point3DCollection();
            foreach (var p in validPoints)
            {
                points3D.Add(new Point3D(p.X * 0.05, p.Y, p.Z * 0.05));
            }

            _trajectoryLine = new LinesVisual3D
            {
                Points = points3D,
                Color = Colors.Lime,
                Thickness = 6
            };

            viewport.Children.Add(_trajectoryLine);

            // Добавляем красную точку старта
            var startPoint = new PointsVisual3D
            {
                Points = new Point3DCollection { new Point3D(0, validPoints[0].Y, 0) },
                Color = Colors.Red,
                Size = 12
            };
            viewport.Children.Add(startPoint);

            viewport.ZoomExtents();
        }
    }
}