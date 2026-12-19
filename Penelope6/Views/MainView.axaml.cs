using System;
using Avalonia;
using Avalonia.Controls;
using Penelope6.ViewModels;

namespace Penelope6.Views;

public partial class MainView : UserControl
{
    private const double WideScreenThreshold = 900;

    public MainView()
    {
        InitializeComponent();
        SizeChanged += (_, e) => UpdateWideScreenMode(e.NewSize.Width);
    }

    protected override void OnDataContextChanged(EventArgs e)
    {
        base.OnDataContextChanged(e);
        var width = Bounds.Width > 0 ? Bounds.Width : TopLevel.GetTopLevel(this)?.ClientSize.Width ?? 1200;
        UpdateWideScreenMode(width);
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        var width = Bounds.Width > 0 ? Bounds.Width : TopLevel.GetTopLevel(this)?.ClientSize.Width ?? 1200;
        UpdateWideScreenMode(width);
    }

    private void UpdateWideScreenMode(double width)
    {
        if (DataContext is MainViewModel vm && width > 0)
        {
            vm.IsWideScreen = width >= WideScreenThreshold;
        }
    }
    private void OnUfficiDataGridDoubleTapped(object? sender, Avalonia.Input.TappedEventArgs e)
    {
        if (DataContext is MainViewModel vm && sender is DataGrid grid && grid.SelectedItem is not null)
        {
            vm.ApriTribunaleSelezionatoCommand.Execute(null);
        }
    }
}
