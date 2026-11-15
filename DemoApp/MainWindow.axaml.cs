using System.Collections.ObjectModel;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Styling;
using Material.Icons;
using Material.Icons.Avalonia;
using MiniToolbar.Avalonia;

namespace DemoApp;

/// <summary>Demonstrates normal, compact, vertical, and dynamically populated toolbars.</summary>
public partial class MainWindow : Window
{
    private readonly ObservableCollection<IToolbarItem> liveItems = new();
    private int nextItem = 1;

    /// <summary>Initializes the window and its toolbar examples.</summary>
    public MainWindow()
    {
        InitializeComponent();
        RequestedThemeVariant = ThemeVariant.Light;
        LiveToolbar.ItemsSource = liveItems;
        AddLiveItem();
        AddLiveItem();
        AddLiveItem();
    }

    private void ToggleTheme(object? sender, RoutedEventArgs e)
    {
        var dark = ActualThemeVariant != ThemeVariant.Dark;
        RequestedThemeVariant = dark ? ThemeVariant.Dark : ThemeVariant.Light;
        ThemeButton.Content = dark ? "Switch to light" : "Switch to dark";
    }

    private void ToolbarAction(object? sender, RoutedEventArgs e)
    {
        if (sender is ToolbarButton button)
            ActionStatus.Text = $"{button.Text} selected";
    }

    private void MenuAction(object? sender, RoutedEventArgs e)
    {
        if (sender is MenuItem item)
            ActionStatus.Text = $"{item.Header} selected";
    }

    private void RunAction(object? sender, RoutedEventArgs e)
    {
        ActionStatus.Text = "Run selected";
    }

    private void AddLiveItem()
    {
        var button = new ToolbarButton
        {
            Text = $"Item {nextItem++}",
            Icon = new MaterialIcon { Kind = MaterialIconKind.StarOutline, Width = 24, Height = 24 }
        };
        button.Click += ToolbarAction;
        liveItems.Add(button);
        UpdateCollectionStatus();
    }

    private void AddItem(object? sender, RoutedEventArgs e)
    {
        if (liveItems.Count < 10)
            AddLiveItem();
    }

    private void MoveItem(object? sender, RoutedEventArgs e)
    {
        if (liveItems.Count > 1)
            liveItems.Move(0, liveItems.Count - 1);
        UpdateCollectionStatus();
    }

    private void RemoveItem(object? sender, RoutedEventArgs e)
    {
        if (liveItems.Count > 0)
            liveItems.RemoveAt(liveItems.Count - 1);
        UpdateCollectionStatus();
    }

    private void UpdateCollectionStatus()
    {
        CollectionStatus.Text = $"{liveItems.Count} items · ObservableCollection<IToolbarItem> bound to ItemsSource · maximum 10 in this demo";
    }
}
