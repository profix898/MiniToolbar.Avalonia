using System;
using Avalonia.Controls;

namespace MiniToolbar.Avalonia;

/// <summary>A toolbar slider for selecting a value within a range.</summary>
/// <remarks>The slider orientation is independent of the containing toolbar orientation. Uses the native Slider theme and value APIs.</remarks>
public class ToolbarSlider : Slider, IToolbarItem
{
    /// <summary>Initializes a new instance with its toolbar styling class.</summary>
    public ToolbarSlider()
    {
        Classes.Add("ToolbarSlider");
    }

    /// <summary>Gets the control type used to resolve the control theme.</summary>
    protected override Type StyleKeyOverride => typeof(Slider);
}
