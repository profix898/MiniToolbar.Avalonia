using System;
using Avalonia.Controls;

namespace MiniToolbar.Avalonia;

/// <summary>Hosts arbitrary content as a toolbar item.</summary>
/// <remarks>Set Content to a control or use ContentTemplate to present data. The host supplies toolbar spacing without changing the content control theme.</remarks>
public class ToolbarItemHost : ContentControl, IToolbarItem
{
    /// <summary>Initializes a new instance with its toolbar styling class.</summary>
    public ToolbarItemHost()
    {
        Classes.Add("ToolbarItemHost");
    }

    /// <summary>Gets the control type used to resolve the control theme.</summary>
    protected override Type StyleKeyOverride => typeof(ContentControl);
}
