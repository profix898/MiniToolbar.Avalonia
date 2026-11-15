using System;
using Avalonia.Controls.Primitives;

namespace MiniToolbar.Avalonia;

/// <summary>A toolbar button that toggles its checked state.</summary>
/// <remarks>Uses the native ToggleButton theme and command behavior. Set Content to text or an icon; it remains visible in compact mode.</remarks>
public class ToolbarToggleButton : ToggleButton, IToolbarItem
{
    /// <summary>Initializes a new instance with its toolbar styling class.</summary>
    public ToolbarToggleButton()
    {
        Classes.Add("ToolbarToggleButton");
    }

    /// <summary>Gets the control type used to resolve the control theme.</summary>
    protected override Type StyleKeyOverride => typeof(ToggleButton);
}
