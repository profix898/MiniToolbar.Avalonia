using System;
using Avalonia.Controls;

namespace MiniToolbar.Avalonia;

/// <summary>A toolbar check box for enabling or disabling an option.</summary>
/// <remarks>Uses the native CheckBox theme and supports its checked and indeterminate states.</remarks>
public class ToolbarCheckBox : CheckBox, IToolbarItem
{
    /// <summary>Initializes a new instance with its toolbar styling class.</summary>
    public ToolbarCheckBox()
    {
        Classes.Add("ToolbarCheckBox");
    }

    #region Overrides of StyledElement

    /// <summary>Gets the control type used to resolve the control theme.</summary>
    protected override Type StyleKeyOverride => typeof(CheckBox);

    #endregion
}
