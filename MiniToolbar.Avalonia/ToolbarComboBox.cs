using System;
using Avalonia.Controls;

namespace MiniToolbar.Avalonia;

/// <summary>A toolbar selector that displays a drop-down list of choices.</summary>
/// <remarks>Uses the native ComboBox theme, item binding, and selection APIs.</remarks>
public class ToolbarComboBox : ComboBox, IToolbarItem
{
    /// <summary>Initializes a new instance with its toolbar styling class.</summary>
    public ToolbarComboBox()
    {
        Classes.Add("ToolbarComboBox");
    }

    #region Overrides of StyledElement

    /// <summary>Gets the control type used to resolve the control theme.</summary>
    protected override Type StyleKeyOverride => typeof(ComboBox);

    #endregion
}
