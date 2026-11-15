using System;
using Avalonia.Controls;

namespace MiniToolbar.Avalonia;

/// <summary>A toolbar button that opens a flyout.</summary>
/// <remarks>Set Content to text or an icon and Flyout to the menu or popup to open. Content remains visible in compact mode.</remarks>
public class ToolbarDropDownButton : DropDownButton, IToolbarItem
{
    /// <summary>Initializes a new instance with its toolbar styling class.</summary>
    public ToolbarDropDownButton()
    {
        Classes.Add("ToolbarDropDownButton");
    }

    /// <summary>Gets the control type used to resolve the control theme.</summary>
    protected override Type StyleKeyOverride => typeof(DropDownButton);
}
