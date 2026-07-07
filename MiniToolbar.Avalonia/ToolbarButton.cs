using System;
using Avalonia;
using Avalonia.Controls;

namespace MiniToolbar.Avalonia;

public class ToolbarButton : Button, IToolbarItem
{
    public static readonly StyledProperty<object?> IconProperty = AvaloniaProperty.Register<ToolbarButton, object?>(nameof(Icon));

    public static readonly StyledProperty<string?> TextProperty = AvaloniaProperty.Register<ToolbarButton, string?>(nameof(Text));

    public ToolbarButton()
    {
        Classes.Add("ToolbarButton");
        UpdateStateClasses();
    }

    public object? Icon
    {
        get { return GetValue(IconProperty); }
        set { SetValue(IconProperty, value); }
    }

    public string? Text
    {
        get { return GetValue(TextProperty); }
        set { SetValue(TextProperty, value); }
    }

    #region Overrides of StyledElement

    protected override Type StyleKeyOverride => typeof(ToolbarButton);

    #endregion

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == IconProperty || change.Property == TextProperty)
            UpdateStateClasses();
    }

    private void UpdateStateClasses()
    {
        Classes.Set("NoIcon", Icon == null);
    }
}
