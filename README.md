# MiniToolbar.Avalonia

[![NuGet](https://img.shields.io/nuget/v/MiniToolbar.Avalonia?style=flat-square&logo=nuget&color=blue)](https://www.nuget.org/packages/MiniToolbar.Avalonia)

Toolbar controls for **Avalonia 12.1.6+ / .NET 10** applications: horizontal or vertical layouts, normal and compact display modes, resource images, control icons, and live item collections.

[![Normal, compact, and vertical toolbars from the demo](screenshot.png)](screenshot.png)

*Toolbar-only view of the demo: icon labels, an embedded PNG, text-only fallback, disabled actions, selectors, and checkboxes.*

## Quick start

```powershell
dotnet add package MiniToolbar.Avalonia
```

The current package requires Avalonia **12.1.6 or later** and .NET 10. Register the toolbar styles after your application theme in `App.axaml`:

```xml
<Application xmlns="https://github.com/avaloniaui"
             xmlns:toolbar="clr-namespace:MiniToolbar.Avalonia.Themes;assembly=MiniToolbar.Avalonia">
    <Application.Styles>
        <FluentTheme />
        <toolbar:MiniToolbarStyles />
    </Application.Styles>
</Application>
```

## Basic usage

```xml
<toolbar:Toolbar xmlns="https://github.com/avaloniaui"
                 xmlns:toolbar="clr-namespace:MiniToolbar.Avalonia;assembly=MiniToolbar.Avalonia">
    <toolbar:ToolbarButton Text="Open" Icon="avares://MyApp/Assets/Open.png"
                           ToolTip.Tip="Open a document" Command="{Binding OpenCommand}" />
    <toolbar:ToolbarSeparator />
    <toolbar:ToolbarLabel Content="View" />
    <toolbar:ToolbarComboBox SelectedIndex="0">
        <ComboBoxItem Content="Design" />
        <ComboBoxItem Content="Preview" />
    </toolbar:ToolbarComboBox>
    <toolbar:ToolbarCheckBox Content="Snap" IsChecked="True" />
</toolbar:Toolbar>
```

Use your application's assembly name in place of `MyApp`, provide `OpenCommand` on the binding source, and include the PNG as an Avalonia resource:

```xml
<ItemGroup>
    <AvaloniaResource Include="Assets\Open.png" />
</ItemGroup>
```

When compiled bindings are enabled, declare the containing view's `x:DataType` for its view model. You can also handle the usual `Click` event instead of binding a command.

## Controls

| Control                 | Purpose                                                                         |
| ----------------------- | ------------------------------------------------------------------------------- |
| `Toolbar`               | Hosts `IToolbarItem` controls in a stack panel                                  |
| `ToolbarButton`         | Button with optional `Icon`, `Text`, and normal Avalonia command/click behavior |
| `ToolbarLabel`          | Label for a nearby action or selector                                           |
| `ToolbarComboBox`       | Standard combo box sized for a toolbar                                          |
| `ToolbarCheckBox`       | Standard checkbox sized for a toolbar                                           |
| `ToolbarSeparator`      | Separator that follows the toolbar's orientation and display mode               |
| `ToolbarToggleButton`   | On/off actions using `IsChecked`, such as bold or snap mode                     |
| `ToolbarDropDownButton` | Opens a `Flyout` or `MenuFlyout`                                                |
| `ToolbarSplitButton`    | Primary command with a separate dropdown action                                 |
| `ToolbarTextBox`        | Search or filter text input                                                     |
| `ToolbarNumericUpDown`  | Numeric input with minimum, maximum, and increment                              |
| `ToolbarSlider`         | Continuous adjustment such as opacity or zoom                                   |
| `ToolbarItemHost`       | Hosts an arbitrary control, such as a progress indicator or status badge        |

All controls are in the `MiniToolbar.Avalonia` namespace. Styles are in `MiniToolbar.Avalonia.Themes`.

### Orientation and display mode

`Orientation` defaults to `Horizontal`; set it to `Vertical` for a side toolbar. `DisplayMode` defaults to `Normal`.

```xml
<toolbar:Toolbar Orientation="Vertical" DisplayMode="Compact">
    <toolbar:ToolbarButton Text="Open" Icon="avares://MyApp/Assets/Open.png" ToolTip.Tip="Open" />
    <toolbar:ToolbarSeparator />
    <toolbar:ToolbarButton Text="Publish" />
</toolbar:Toolbar>
```

Compact mode hides labels on buttons that have icons, while text-only buttons remain readable. Changing the mode, orientation, icon, or text at runtime updates the presentation. An empty or whitespace icon string is treated as no icon.

### Icons and button content

`Icon` accepts an absolute `avares://` image path, a `Bitmap` or other `IImage`, or an Avalonia control such as `PathIcon`, `Image`, or a Material icon. String paths also work through bindings. Resource paths are resolved by Avalonia's bitmap loader; the asset must be included in the assembly named by the URI.

Image sources use `ToolbarButtonImageSize` (24 by default). Control icons are displayed directly; set their dimensions or style them in your application. Material Icons is used by the demo and is not a dependency of the toolbar package.

`Text` supplies the label and default accessible name. If `Text` is empty, the template displays the inherited `Content`/`ContentTemplate` instead. In compact mode, this content follows the same icon/text visibility rules. Give icon-only actions a tooltip and an `AutomationProperties.Name` when no `Text` is available. Padding, corner radius, keyboard activation, focus feedback, disabled state, `Command`, and `CommandParameter` use the normal button APIs.

### More toolbar controls

The additional controls inherit Avalonia's native behavior and use toolbar sizing. Toggle, dropdown, and split buttons use `Content` (text or a control), rather than `ToolbarButton.Icon`/`Text`. Their content stays visible in compact mode. A dropdown button opens its flyout; a split button runs its command from the primary part and opens the flyout from its arrow.

```xml
<toolbar:Toolbar DisplayMode="Compact">
    <toolbar:ToolbarToggleButton Content="B" FontWeight="Bold" IsChecked="True"
                                 AutomationProperties.Name="Bold" />
    <toolbar:ToolbarDropDownButton Content="Export">
        <toolbar:ToolbarDropDownButton.Flyout>
            <MenuFlyout>
                <MenuItem Header="Export as PNG" Command="{Binding ExportPngCommand}" />
                <MenuItem Header="Export as PDF" Command="{Binding ExportPdfCommand}" />
            </MenuFlyout>
        </toolbar:ToolbarDropDownButton.Flyout>
    </toolbar:ToolbarDropDownButton>
    <toolbar:ToolbarSeparator />
    <toolbar:ToolbarTextBox PlaceholderText="Search…" Text="{Binding SearchText}"
                           AutomationProperties.Name="Search" />
    <toolbar:ToolbarNumericUpDown Minimum="1" Maximum="100" Value="12"
                                 AutomationProperties.Name="Font size" />
    <toolbar:ToolbarSlider Minimum="0" Maximum="100" Value="60"
                          AutomationProperties.Name="Opacity" />
    <toolbar:ToolbarItemHost>
        <ProgressBar Width="80" Height="4" Value="60" />
    </toolbar:ToolbarItemHost>
</toolbar:Toolbar>
```

These controls can also be added through `ItemsSource`. Set widths to fit your layout; the stack layout does not wrap or provide an overflow menu. `ToolbarItemHost` preserves the hosted control's own sizing and behavior. Setting the toolbar's orientation changes item placement, not a slider's own orientation.

### Dynamic items

Add controls directly to `Items`, or assign an `IEnumerable<IToolbarItem>` to `ItemsSource`. Observable sources update automatically:

```csharp
using System.Collections.ObjectModel;
using MiniToolbar.Avalonia;

var items = new ObservableCollection<IToolbarItem>
{
    new ToolbarButton { Text = "Open" },
    new ToolbarSeparator(),
    new ToolbarCheckBox { Content = "Snap", IsChecked = true }
};
var toolbar = new Toolbar { ItemsSource = items };

items.Add(new ToolbarButton { Text = "Publish" });
items.Move(items.Count - 1, 0);
items.RemoveAt(items.Count - 1);
```

`ItemsSource` is mirrored into `Items`; replacing or clearing the source updates that collection. Prefer changing the source while it is assigned. Source changes preserve unchanged control instances and their visual attachment. A plain enumerable is a snapshot until a different source instance is assigned; use `ObservableCollection` for live changes. Update collections on the UI thread.

Items are control instances, not data models: the toolbar does not create controls through item templates. Custom items can implement `IToolbarItem`; only those deriving from `Control` are displayed. Use distinct control instances, each belonging to one toolbar at a time. Removing an item does not dispose resources owned by your application.

## Styling

The default styles include light and dark colors. Override resources in application or container scope:

| Resource                                                         | Default                               |
| ---------------------------------------------------------------- | ------------------------------------- |
| `ToolbarNormalHeight` / `ToolbarCompactHeight`                   | 60 / 40                               |
| `ToolbarButtonNormalHeight` / `ToolbarButtonCompactHeight`       | 48 / 32                               |
| `ToolbarButtonWidth`                                             | 32 minimum content width              |
| `ToolbarButtonImageSize`                                         | 24                                    |
| `ToolbarSeparatorNormalHeight` / `ToolbarSeparatorCompactHeight` | 42 / 24                               |
| `ToolbarComboBoxNormalHeight` / `ToolbarComboBoxCompactHeight`   | 48 / 28                               |
| `ToolbarInputNormalHeight` / `ToolbarInputCompactHeight`         | 32 / 28 for text and numeric inputs   |
| `ToolbarTextBoxMinWidth` / `ToolbarNumericUpDownMinWidth`        | 140 / 90                              |
| `ToolbarSliderMinWidth` / `ToolbarSliderMinHeight`               | 100 for horizontal / vertical sliders |

Color resources include `ToolbarBackgroundColor`, `ToolbarBorderColor`, `ToolbarTextColor`, `ToolbarBackgroundHover`, `ToolbarBackgroundPressed`, and `ToolbarSeparatorColor`. Size and color overrides can update at runtime. Increase toolbar/button heights when using larger icons or content.

A custom `Toolbar` template should provide a `StackPanel` named `PART_ToolbarPanel`. A custom button theme can replace the default icon/content presentation.

### Custom themes
Register your Avalonia theme before `MiniToolbarStyles`. Native toolbar controls retain that theme's templates and behavior; the application must supply themes for the native controls it uses. MiniToolbar's dimensions and spacing are dynamic resources in `Themes/MiniToolbarStyles.axaml`; its light/dark brushes are in the merged `Themes/Colors.axaml` dictionary. Native template internals remain the responsibility of the host theme.

Override resources on a toolbar or enclosing container, for example:

```xml
<toolbar:Toolbar xmlns="https://github.com/avaloniaui"
                 xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
                 xmlns:toolbar="clr-namespace:MiniToolbar.Avalonia;assembly=MiniToolbar.Avalonia">
    <toolbar:Toolbar.Resources>
        <x:Double x:Key="ToolbarComboBoxMinWidth">160</x:Double>
        <x:Double x:Key="ToolbarButtonNormalHeight">52</x:Double>
        <Thickness x:Key="ToolbarActionPadding">12,4</Thickness>
        <CornerRadius x:Key="ToolbarControlCornerRadius">6</CornerRadius>
    </toolbar:Toolbar.Resources>
    <toolbar:ToolbarToggleButton Content="Snap" />
</toolbar:Toolbar>
```

Spacing resources include `ToolbarButtonPadding`, `ToolbarButtonTextPadding`, `ToolbarButtonSpacing`, `ToolbarActionPadding`, `ToolbarInputPadding`, `ToolbarComboBoxPadding`, and `ToolbarCheckBoxPadding`. Margins use `ToolbarButtonMargin`, `ToolbarItemMargin` (combo boxes, check boxes, horizontal separators), `ToolbarActionMargin`, `ToolbarInputMargin` (inputs and content hosts), `ToolbarHorizontalSpacing` (horizontal panel and slider), `ToolbarVerticalPanelMargin`, `ToolbarVerticalSeparatorMargin`, and `ToolbarVerticalSliderMargin`. Labels share `ToolbarButtonPadding`.

Use `ToolbarButtonCornerRadius` / `ToolbarControlCornerRadius` for rounding and `ToolbarHorizontalBorderThickness`, `ToolbarVerticalBorderThickness`, `ToolbarButtonBorderThickness`, `ToolbarButtonFocusBorderThickness`, and `ToolbarComboBoxItemBorderThickness` for borders. `ToolbarControlMinHeight` defaults to zero so native action buttons and inputs can fit compact rows; `ToolbarButtonDisabledOpacity` controls disabled button opacity. All width and height defaults, including `ToolbarComboBoxMinWidth`, can be overridden without replacing a template. Explicit values on individual controls take precedence.

## Demo and development

```powershell
dotnet run --project DemoApp/DemoApp.csproj
dotnet build MiniToolbar.Avalonia.slnx -c Release
```

The demo shows normal, compact, and vertical toolbars; embedded PNG and Material icons; disabled actions; light/dark switching; toggle/dropdown/split buttons; text, numeric, and slider inputs; custom hosted content; and live add/move/remove operations through `ItemsSource`. The vertical demo is a conventional tool strip with action buttons, icon toggles, and separators. Inputs, menus, and the status badge are shown in the horizontal examples. Every toolbar item remains supported in either toolbar orientation. The README screenshot captures only its toolbar preview.

Release packages are written to `Build/Release/Packages`. Versioning uses `v`-prefixed Git tags and the repository's build-number suffix.

## License

MIT. See [LICENSE.txt](LICENSE.txt).
