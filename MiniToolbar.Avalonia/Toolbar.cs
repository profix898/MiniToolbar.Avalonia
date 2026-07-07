using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;
using Avalonia.Metadata;

namespace MiniToolbar.Avalonia;

[TemplatePart("PART_ToolbarPanel", typeof(StackPanel))]
public class Toolbar : TemplatedControl
{
    #region DisplayModeEnum

    public enum DisplayModeEnum
    {
        Compact,
        Normal
    }

    #endregion

    private StackPanel? toolbarPanel;
    private INotifyCollectionChanged? itemsSourceCollectionChanged;

    public static readonly StyledProperty<Orientation> OrientationProperty = AvaloniaProperty.Register<Toolbar, Orientation>(nameof(Orientation));

    public static readonly StyledProperty<DisplayModeEnum> DisplayModeProperty = AvaloniaProperty.Register<Toolbar, DisplayModeEnum>(nameof(DisplayMode), DisplayModeEnum.Normal);

    public static readonly StyledProperty<IEnumerable<IToolbarItem>?> ItemsSourceProperty = AvaloniaProperty.Register<Toolbar, IEnumerable<IToolbarItem>?>(nameof(ItemsSource));

    public Toolbar()
    {
        Items.CollectionChanged += OnItemsCollectionChanged;
    }

    public Orientation Orientation
    {
        get { return GetValue(OrientationProperty); }
        set { SetValue(OrientationProperty, value); }
    }

    public DisplayModeEnum DisplayMode
    {
        get { return GetValue(DisplayModeProperty); }
        set { SetValue(DisplayModeProperty, value); }
    }

    [Content]
    public ObservableCollection<IToolbarItem> Items { get; } = new();

    public IEnumerable<IToolbarItem>? ItemsSource
    {
        internal get { return GetValue(ItemsSourceProperty); }
        set { SetValue(ItemsSourceProperty, value); }
    }

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);

        toolbarPanel = e.NameScope.Find<StackPanel>("PART_ToolbarPanel");
        if (toolbarPanel != null)
        {
            RebuildToolbarPanel();
            UpdateStyleClasses();
        }
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == OrientationProperty)
            UpdateStyleClasses();
        else if (change.Property == DisplayModeProperty)
            UpdateStyleClasses();
        else if (change.Property == ItemsSourceProperty)
        {
            if (itemsSourceCollectionChanged != null)
                itemsSourceCollectionChanged.CollectionChanged -= OnItemsSourceCollectionChanged;

            itemsSourceCollectionChanged = ItemsSource as INotifyCollectionChanged;
            if (itemsSourceCollectionChanged != null)
                itemsSourceCollectionChanged.CollectionChanged += OnItemsSourceCollectionChanged;

            UpdateItemsFromItemsSource();
        }
    }

    #region Private

    private void UpdateItemsFromItemsSource()
    {
        Items.Clear();

        if (ItemsSource != null)
        {
            foreach (var item in ItemsSource)
                Items.Add(item);
        }
    }

    private void OnItemsSourceCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        UpdateItemsFromItemsSource();
    }

    private void RebuildToolbarPanel()
    {
        if (toolbarPanel == null)
            return;

        toolbarPanel.Children.Clear();
        toolbarPanel.Children.AddRange(Items.OfType<Control>());
    }

    private void UpdateStyleClasses()
    {
        Classes.Set("Horizontal", Orientation == Orientation.Horizontal);
        Classes.Set("Vertical", Orientation == Orientation.Vertical);
        Classes.Set("CompactStyle", DisplayMode == DisplayModeEnum.Compact);
    }

    private static Control[] GetControls(IList? items)
    {
        return items?.OfType<Control>().ToArray() ?? Array.Empty<Control>();
    }

    private void OnItemsCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (toolbarPanel == null)
            return;

        var newControls = GetControls(e.NewItems);
        var oldControls = GetControls(e.OldItems);

        switch (e.Action)
        {
            case NotifyCollectionChangedAction.Add:
                if (e.NewStartingIndex != -1)
                    toolbarPanel.Children.InsertRange(e.NewStartingIndex, newControls);
                else
                    toolbarPanel.Children.AddRange(newControls);
                break;
            case NotifyCollectionChangedAction.Remove:
                if (e.OldStartingIndex != -1)
                    toolbarPanel.Children.RemoveRange(e.OldStartingIndex, oldControls.Length);
                else
                    toolbarPanel.Children.RemoveAll(oldControls);
                break;
            case NotifyCollectionChangedAction.Replace:
                if (e.OldStartingIndex != -1)
                {
                    toolbarPanel.Children.RemoveRange(e.OldStartingIndex, oldControls.Length);
                    toolbarPanel.Children.InsertRange(e.OldStartingIndex, newControls);
                }
                else
                {
                    toolbarPanel.Children.RemoveAll(oldControls);
                    toolbarPanel.Children.AddRange(newControls);
                }
                break;
            case NotifyCollectionChangedAction.Move:
                RebuildToolbarPanel();
                break;
            case NotifyCollectionChangedAction.Reset:
                RebuildToolbarPanel();
                break;
            default:
                throw new ArgumentOutOfRangeException();
        }
    }

    #endregion
}
