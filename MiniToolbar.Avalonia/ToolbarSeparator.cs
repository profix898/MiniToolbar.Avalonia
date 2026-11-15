using System;
using Avalonia.Controls;

namespace MiniToolbar.Avalonia;

/// <summary>A visual divider between groups of toolbar items.</summary>
/// <remarks>The default styles draw a vertical divider in horizontal toolbars and a horizontal divider in vertical toolbars.</remarks>
public class ToolbarSeparator : Panel, IToolbarItem
{
    /// <summary>Initializes a new instance with its toolbar styling class.</summary>
    public ToolbarSeparator()
    {
        Classes.Add("ToolbarSeparator");
    }

    #region Overrides of StyledElement

    /// <summary>Gets the control type used to resolve the control theme.</summary>
    protected override Type StyleKeyOverride => typeof(Panel);

    #endregion
}
