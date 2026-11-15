using System;
using Avalonia.Controls;

namespace MiniToolbar.Avalonia;

/// <summary>A toolbar button with a primary action and a separate flyout button.</summary>
/// <remarks>Set Command for the primary action and Flyout for the secondary button. Content remains visible in compact mode.</remarks>
public class ToolbarSplitButton : SplitButton, IToolbarItem
{
    /// <summary>Initializes a new instance with its toolbar styling class.</summary>
    public ToolbarSplitButton()
    {
        Classes.Add("ToolbarSplitButton");
    }

    /// <summary>Gets the control type used to resolve the control theme.</summary>
    protected override Type StyleKeyOverride => typeof(SplitButton);
}
