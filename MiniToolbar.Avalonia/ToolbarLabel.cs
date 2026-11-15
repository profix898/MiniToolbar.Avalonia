using System;
using Avalonia.Controls;

namespace MiniToolbar.Avalonia;

/// <summary>A text or content label aligned with toolbar actions.</summary>
/// <remarks>Uses the native Label theme and shares toolbar button heights for normal and compact layouts.</remarks>
public class ToolbarLabel : Label, IToolbarItem
{
    /// <summary>Initializes a new instance with its toolbar styling class.</summary>
    public ToolbarLabel()
    {
        Classes.Add("ToolbarLabel");
    }

    #region Overrides of StyledElement

    /// <summary>Gets the control type used to resolve the control theme.</summary>
    protected override Type StyleKeyOverride => typeof(Label);

    #endregion
}
