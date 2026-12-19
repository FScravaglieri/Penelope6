using System;
using Avalonia;
using Avalonia.Controls;

namespace Penelope6.Views;

public partial class ProcedimentoWindow : Window
{
    public ProcedimentoWindow()
    {
        InitializeComponent();
        Opened += OnWindowOpened;
    }

    private void OnWindowOpened(object? sender, EventArgs e)
    {
        var screen = Screens.ScreenFromWindow(this) ?? Screens.Primary;
        if (screen is null) return;

        var scaling = screen.Scaling;
        var workW = screen.WorkingArea.Width / scaling;
        var workH = screen.WorkingArea.Height / scaling;

        if (Width > workW - 40) Width = Math.Max(MinWidth, workW - 40);
        if (Height > workH - 40) Height = Math.Max(MinHeight, workH - 40);

        Position = new PixelPoint(
            screen.WorkingArea.X + (int)((screen.WorkingArea.Width - Width * scaling) / 2),
            screen.WorkingArea.Y + (int)((screen.WorkingArea.Height - Height * scaling) / 2));
    }
}
