using Avalonia.Markup.Xaml;
using Avalonia.Styling;

namespace MiniToolbar.Avalonia.Themes;

/// <summary>Provides MiniToolbar control styles, sizing resources, and light/dark color resources.</summary>
/// <remarks>Register after the application theme. Native toolbar controls use that theme's control templates. Override MiniToolbar resources on a toolbar or enclosing container to customize sizing and appearance.</remarks>
public class MiniToolbarStyles : Styles
{
    /// <summary>Loads the default toolbar styles and merged resource dictionaries.</summary>
    public MiniToolbarStyles()
    {
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
    }
}
