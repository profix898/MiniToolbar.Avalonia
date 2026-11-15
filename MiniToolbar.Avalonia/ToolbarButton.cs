using System;
using Avalonia;
using Avalonia.Controls;

namespace MiniToolbar.Avalonia;

/// <summary>A command button with an optional icon and label that adapts to toolbar display mode.</summary>
/// <remarks>Uses the standard Button command and click APIs. Text takes precedence over Content; compact mode hides text or content when an icon is present.</remarks>
public class ToolbarButton : Button, IToolbarItem
{
    /// <summary>Identifies the <see cref="Icon"/> styled property.</summary>
    public static readonly StyledProperty<object?> IconProperty = AvaloniaProperty.Register<ToolbarButton, object?>(nameof(Icon));

    /// <summary>Identifies the <see cref="Text"/> styled property.</summary>
    public static readonly StyledProperty<string?> TextProperty = AvaloniaProperty.Register<ToolbarButton, string?>(nameof(Text));

    /// <summary>Initializes a toolbar button with no icon or text.</summary>
    public ToolbarButton()
    {
        Classes.Add("ToolbarButton");
        UpdateStateClasses();
    }

    /// <summary>Gets or sets the icon content.</summary>
    /// <remarks>Accepts controls, Avalonia images, or image path strings, including absolute avares:// resource URIs. Null or blank strings indicate no icon. Image dimensions use ToolbarButtonImageSize; custom controls retain their own sizing.</remarks>
    public object? Icon
    {
        get { return GetValue(IconProperty); }
        set { SetValue(IconProperty, value); }
    }

    /// <summary>Gets or sets the optional button label.</summary>
    /// <remarks>The default template uses this text as the automation name. The label is hidden in compact mode when an icon is present; supply a tooltip for compact actions.</remarks>
    public string? Text
    {
        get { return GetValue(TextProperty); }
        set { SetValue(TextProperty, value); }
    }

    #region Overrides of StyledElement

    /// <summary>Gets the ToolbarButton type used to resolve its control theme.</summary>
    protected override Type StyleKeyOverride => typeof(ToolbarButton);

    #endregion

    /// <summary>Updates presentation classes when icon, text, or content changes.</summary>
    /// <param name="change">The property change to process.</param>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == IconProperty || change.Property == TextProperty || change.Property == ContentProperty || change.Property == ContentTemplateProperty)
            UpdateStateClasses();
    }

    private void UpdateStateClasses()
    {
        Classes.Set("NoIcon", Icon == null || Icon is string path && string.IsNullOrWhiteSpace(path));
        Classes.Set("HasText", !string.IsNullOrEmpty(Text));
        Classes.Set("HasContent", Content != null || ContentTemplate != null);
    }
}
