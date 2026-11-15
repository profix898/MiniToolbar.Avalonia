using System;
using Avalonia.Controls;

namespace MiniToolbar.Avalonia;

/// <summary>A toolbar numeric input with increment and decrement actions.</summary>
/// <remarks>Uses the native NumericUpDown theme and its value, range, and increment APIs.</remarks>
public class ToolbarNumericUpDown : NumericUpDown, IToolbarItem
{
    /// <summary>Initializes a new instance with its toolbar styling class.</summary>
    public ToolbarNumericUpDown()
    {
        Classes.Add("ToolbarNumericUpDown");
    }

    /// <summary>Gets the control type used to resolve the control theme.</summary>
    protected override Type StyleKeyOverride => typeof(NumericUpDown);
}
