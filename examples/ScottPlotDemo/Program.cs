using ScottPlot;
using System;
using System.Linq;

namespace Plotting_GUI;

class Program
{
    static void Main()
    {
        Console.WriteLine("ScottPlot Examples\n");

        // === Example 1: Simple Line Plot ===
        {
            int n = 500;
            double[] xs = Enumerable.Range(0, n).Select(i => i * 0.1).ToArray();
            double[] ys = xs.Select(x => Math.Exp(-x * 0.1) * Math.Sin(x * 2)).ToArray();

            var plt = new Plot();
            plt.Add.Scatter(xs, ys);
            plt.Title("Damped Oscillation");
            plt.XLabel("Time (s)");
            plt.YLabel("Amplitude");

            plt.SavePng("damped_oscillation.png", 800, 600);
            Console.WriteLine("✓ Saved: damped_oscillation.png");
        }

        // === Example 2: Signal Plot (faster for large datasets) ===
        {
            int n = 100_000;
            double[] ys = new double[n];
            for (int i = 0; i < n; i++)
                ys[i] = Math.Sin(i * 0.01) + 0.5 * Math.Sin(i * 0.03);

            var plt = new Plot();
            var signal = plt.Add.Signal(ys);
            signal.LegendText = "Signal";
            plt.Title("Signal Plot (100k points, fast rendering)");
            plt.XLabel("Time (s)");
            plt.YLabel("Voltage (V)");

            plt.SavePng("signal_plot.png", 800, 600);
            Console.WriteLine("✓ Saved: signal_plot.png");
        }

        // === Example 3: Multiple Series + Legend ===
        {
            var plt = new Plot();
            double[] xs = Enumerable.Range(0, 100).Select(i => i * 0.1).ToArray();

            var sin = plt.Add.Scatter(xs, xs.Select(x => Math.Sin(x)).ToArray());
            sin.LegendText = "sin(x)";
            sin.Color = new Color(255, 0, 0);

            var cos = plt.Add.Scatter(xs, xs.Select(x => Math.Cos(x)).ToArray());
            cos.LegendText = "cos(x)";
            cos.Color = new Color(0, 0, 255);

            plt.Title("Trigonometric Functions");
            plt.ShowLegend();

            plt.SavePng("multi_series.png", 800, 600);
            Console.WriteLine("✓ Saved: multi_series.png");
        }

        // === Example 4: Heatmap (2D data visualization) ===
        {
            int rows = 100, cols = 100;
            double[,] data = new double[rows, cols];
            for (int y = 0; y < rows; y++)
                for (int x = 0; x < cols; x++)
                    data[y, x] = Math.Sin(x * 0.1) * Math.Cos(y * 0.1);

            var plt = new Plot();
            var hm = plt.Add.Heatmap(data);
            plt.Title("2D Sine-Cosine Pattern");

            plt.SavePng("heatmap.png", 600, 600);
            Console.WriteLine("✓ Saved: heatmap.png");
        }

        Console.WriteLine("\nAll plots saved. For interactive GUI, see Avalonia example.");
    }
}
