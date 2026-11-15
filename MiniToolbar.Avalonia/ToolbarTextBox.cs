using System;
using Avalonia.Controls;

namespace MiniToolbar.Avalonia;

/// <summary>A toolbar text input for searches, filters, or other editable text.</summary>
/// <remarks>Uses the native TextBox theme and editing APIs. Width and height defaults can be overridden through MiniToolbar resources.</remarks>
public class ToolbarTextBox : TextBox, IToolbarItem
{
    /// <summary>Initializes a new instance with its toolbar styling class.</summary>
    public ToolbarTextBox()
    {
        Classes.Add("ToolbarTextBox");
    }

    /// <summary>Gets the control type used to resolve the control theme.</summary>
    protected override Type StyleKeyOverride => typeof(TextBox);
}
