MiniToolbar.Avalonia
==========
[![Nuget](https://img.shields.io/nuget/v/MiniToolbar.Avalonia?style=flat-square&logo=nuget&color=blue)](https://www.nuget.org/packages/MiniToolbar.Avalonia)

**MiniToolbar.Avalonia** provides a minimalistic toolbar implementation for **[Avalonia](https://avaloniaui.net/)**.

[<img src="screenshot.png" width="800" />](screenshot.png)

Compatibility
------------
- Avalonia 12
- .NET 10

Installation
------------
Install the package from NuGet:

```bash
dotnet add package MiniToolbar.Avalonia
```

Setup
-----
Add the toolbar styles to your application styles:

```xml
<Application xmlns="https://github.com/avaloniaui"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
             xmlns:toolbar="clr-namespace:MiniToolbar.Avalonia.Themes;assembly=MiniToolbar.Avalonia"
             x:Class="MyApp.App">
  <Application.Styles>
    <FluentTheme />
    <toolbar:MiniToolbarStyles />
  </Application.Styles>
</Application>
```

Basic Concepts / API
--------------------
- `Toolbar` (`MiniToolbar.Avalonia.Toolbar`)
  - A templated control that hosts a sequence of toolbar items.
  - `Orientation`: `Horizontal` or `Vertical`.
  - `DisplayMode`: `Normal` or `Compact`.
  - `Items`: direct content collection for toolbar item controls.
  - `ItemsSource`: bindable source mirrored into `Items` for collections of `IToolbarItem` controls.
  - Template part: `PART_ToolbarPanel` (`StackPanel`) where item controls are inserted.

- `ToolbarButton` (`MiniToolbar.Avalonia.ToolbarButton`)
  - A lightweight button intended for use inside a `Toolbar`.
  - `Icon`: optional icon content. Controls and images are supported by the default templates.
  - `Text`: optional label text shown with or instead of the icon depending on styles and display mode.
  - Inherits the normal Avalonia `Button` command, content, and click APIs.

- Other toolbar items
  - `ToolbarCheckBox`
  - `ToolbarComboBox`
  - `ToolbarLabel`
  - `ToolbarSeparator`

Usage Examples
--------------
XAML example:

```xml
<Window xmlns="https://github.com/avaloniaui"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:toolbar="clr-namespace:MiniToolbar.Avalonia;assembly=MiniToolbar.Avalonia">
  <toolbar:Toolbar Orientation="Horizontal" DisplayMode="Normal">
    <toolbar:ToolbarButton Text="New" Click="New_Click" />
    <toolbar:ToolbarButton Text="Open" Click="Open_Click" />
    <toolbar:ToolbarSeparator />
    <toolbar:ToolbarLabel>Mode</toolbar:ToolbarLabel>
    <toolbar:ToolbarComboBox SelectedIndex="0">
      <ComboBoxItem>Avalonia</ComboBoxItem>
      <ComboBoxItem>.NET MAUI</ComboBoxItem>
      <ComboBoxItem>WinForms</ComboBoxItem>
    </toolbar:ToolbarComboBox>
    <toolbar:ToolbarCheckBox>Enabled</toolbar:ToolbarCheckBox>
  </toolbar:Toolbar>
</Window>
```

Code-behind example using `ItemsSource`:

```csharp
using System.Collections.ObjectModel;
using Avalonia.Controls;
using MiniToolbar.Avalonia;

public partial class MainWindow : Window
{
    public ObservableCollection<IToolbarItem> ToolbarItems { get; } = new();

    public MainWindow()
    {
        InitializeComponent();

        ToolbarItems.Add(new ToolbarButton { Text = "New" });
        ToolbarItems.Add(new ToolbarButton { Text = "Open" });
        ToolbarItems.Add(new ToolbarSeparator());
        ToolbarItems.Add(new ToolbarCheckBox { Content = "Enabled" });

        this.FindControl<Toolbar>("MyToolbar")!.ItemsSource = ToolbarItems;
    }
}
```

Notes and Tips
--------------
- Use `DisplayMode="Compact"` to hide button text when an icon is available.
- `ToolbarButton` raises the usual Avalonia `Button` events and supports the usual button APIs.
- For advanced visuals, provide additional `DataTemplate`s or custom styles in your application theme files. See the `Themes` folder and `DemoApp` for examples.

License
-------
MiniToolbar.Avalonia is licensed under the terms of the MIT license (<http://opensource.org/licenses/MIT>, see LICENSE.txt).
