using Avalonia.Markup.Xaml;
using Avalonia.Styling;

namespace MiniToolbar.Avalonia.Themes;

public class MiniToolbarStyles : Styles
{
    public MiniToolbarStyles()
    {
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
    }
}
