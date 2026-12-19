using System;
using Avalonia;
using Avalonia.Controls;

namespace Penelope6.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        Opened += OnWindowOpened;
    }

    private void OnWindowOpened(object? sender, EventArgs e)
    {
        var screen = Screens.ScreenFromWindow(this) ?? Screens.Primary;
        if (screen is null) return;

        var scaling = screen.Scaling;
        var workAreaWidth = screen.WorkingArea.Width / scaling;
        var workAreaHeight = screen.WorkingArea.Height / scaling;

        if (Width > workAreaWidth - 40)
            Width = Math.Max(MinWidth, workAreaWidth - 40);

        if (Height > workAreaHeight - 40)
            Height = Math.Max(MinHeight, workAreaHeight - 40);

        Position = new PixelPoint(
            screen.WorkingArea.X + (int)((screen.WorkingArea.Width - Width * scaling) / 2),
            screen.WorkingArea.Y + (int)((screen.WorkingArea.Height - Height * scaling) / 2));
    }
}
