using Avalonia.Controls;
using Avalonia.Interactivity;
using ScottPlot;
using System;
using System.Linq;

namespace PlottingGUI;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        // Wire up slider events
        FreqSlider.ValueChanged += (s, e) => {
            FreqLabel.Text = $"{FreqSlider.Value:F2}";
        };
        AmpSlider.ValueChanged += (s, e) => {
            AmpLabel.Text = $"{AmpSlider.Value:F2}";
        };

        // Wire up buttons
        UpdateBtn.Click += OnUpdateClick;
        NBodyBtn.Click += OnNBodyClick;
        HeatmapBtn.Click += OnHeatmapClick;

        // Initial plot
        UpdateSinePlot();
    }

    // === Sine wave plot with interactive controls ===
    void OnUpdateClick(object? sender, RoutedEventArgs e) => UpdateSinePlot();

    void UpdateSinePlot()
    {
        double freq = FreqSlider.Value;
        double amp = AmpSlider.Value;
        int n = 1000;
        double[] xs = Enumerable.Range(0, n).Select(i => i * 0.01).ToArray();
        double[] ys = xs.Select(x => amp * Math.Sin(x * freq * 2 * Math.PI)).ToArray();

        AvaPlot1.Plot.Clear();
        var scatter = AvaPlot1.Plot.Add.Scatter(xs, ys);
        scatter.LineWidth = 2;
        scatter.MarkerSize = 0;

        AvaPlot1.Plot.Title($"Sine Wave (f={freq:F2} Hz, A={amp:F2})");
        AvaPlot1.Plot.XLabel("Time (s)");
        AvaPlot1.Plot.YLabel("Amplitude");
        AvaPlot1.Plot.Axes.SetLimitsX(0, 10);
        AvaPlot1.Plot.Axes.SetLimitsY(-2.5, 2.5);

        AvaPlot1.Refresh();
        StatusLabel.Text = $"Updated: {n} points, freq={freq:F2}, amp={amp:F2}";
    }

    // === N-Body particle distribution ===
    void OnNBodyClick(object? sender, RoutedEventArgs e)
    {
        int N = 500;
        Random rng = new Random(42);
        double[] x = new double[N];
        double[] y = new double[N];

        // Generate random particles in a disk
        for (int i = 0; i < N; i++)
        {
            double r = rng.NextDouble() * 2;
            double theta = rng.NextDouble() * 2 * Math.PI;
            x[i] = r * Math.Cos(theta);
            y[i] = r * Math.Sin(theta);
        }

        AvaPlot1.Plot.Clear();
        var scatter = AvaPlot1.Plot.Add.Scatter(x, y);
        scatter.MarkerSize = 5;
        scatter.Color = new Color(0, 150, 255);

        AvaPlot1.Plot.Title($"N-Body Initial Conditions ({N} particles)");
        AvaPlot1.Plot.XLabel("X");
        AvaPlot1.Plot.YLabel("Y");
        AvaPlot1.Plot.Axes.SetLimitsX(-3, 3);
        AvaPlot1.Plot.Axes.SetLimitsY(-3, 3);

        AvaPlot1.Refresh();
        StatusLabel.Text = $"N-Body: {N} particles in disk distribution";
    }

    // === 2D Heatmap ===
    void OnHeatmapClick(object? sender, RoutedEventArgs e)
    {
        int rows = 100, cols = 100;
        double[,] data = new double[rows, cols];

        double freq = FreqSlider.Value;
        for (int y = 0; y < rows; y++)
            for (int x = 0; x < cols; x++)
                data[y, x] = Math.Sin(x * 0.1 * freq) * Math.Cos(y * 0.1 * freq);

        AvaPlot1.Plot.Clear();
        var hm = AvaPlot1.Plot.Add.Heatmap(data);
        AvaPlot1.Plot.Title($"2D Pattern (freq={freq:F2})");

        AvaPlot1.Refresh();
        StatusLabel.Text = $"Heatmap: {rows}x{cols} grid, freq={freq:F2}";
    }
}
