using System;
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
using Avalonia.Utilities;

namespace MiniToolbar.Avalonia;

/// <summary>Arranges toolbar controls in a horizontal or vertical row.</summary>
/// <remarks>Items must be distinct control instances, each belonging to only one parent. The default template requires a StackPanel named PART_ToolbarPanel and does not provide wrapping or overflow.</remarks>
[TemplatePart("PART_ToolbarPanel", typeof(StackPanel))]
public class Toolbar : TemplatedControl, IWeakEventSubscriber<NotifyCollectionChangedEventArgs>
{
    #region DisplayModeEnum

    /// <summary>Specifies the toolbar sizing and button label presentation.</summary>
    public enum DisplayModeEnum
    {
        /// <summary>Uses compact sizing and hides ToolbarButton labels when an icon is present.</summary>
        Compact,
        /// <summary>Uses normal sizing and displays ToolbarButton icons and labels.</summary>
        Normal
    }

    #endregion

    private StackPanel? toolbarPanel;
    private INotifyCollectionChanged? itemsSourceCollectionChanged;

    /// <summary>Identifies the <see cref="Orientation"/> styled property.</summary>
    public static readonly StyledProperty<Orientation> OrientationProperty = AvaloniaProperty.Register<Toolbar, Orientation>(nameof(Orientation));

    /// <summary>Identifies the <see cref="DisplayMode"/> styled property.</summary>
    public static readonly StyledProperty<DisplayModeEnum> DisplayModeProperty = AvaloniaProperty.Register<Toolbar, DisplayModeEnum>(nameof(DisplayMode), DisplayModeEnum.Normal);

    /// <summary>Identifies the <see cref="ItemsSource"/> styled property.</summary>
    public static readonly StyledProperty<IEnumerable<IToolbarItem>?> ItemsSourceProperty = AvaloniaProperty.Register<Toolbar, IEnumerable<IToolbarItem>?>(nameof(ItemsSource));

    /// <summary>Initializes an empty horizontal toolbar in normal display mode.</summary>
    public Toolbar()
    {
        Items.CollectionChanged += OnItemsCollectionChanged;
        UpdateStyleClasses();
    }

    /// <summary>Gets or sets the direction in which toolbar items are arranged.</summary>
    /// <remarks>Defaults to horizontal. This does not change the orientation of individual controls, such as sliders.</remarks>
    public Orientation Orientation
    {
        get { return GetValue(OrientationProperty); }
        set { SetValue(OrientationProperty, value); }
    }

    /// <summary>Gets or sets the sizing and button label mode.</summary>
    /// <remarks>Defaults to Normal. Native action controls keep their Content visible in both modes.</remarks>
    public DisplayModeEnum DisplayMode
    {
        get { return GetValue(DisplayModeProperty); }
        set { SetValue(DisplayModeProperty, value); }
    }

    /// <summary>Gets the ordered collection of toolbar items.</summary>
    /// <remarks>Add controls directly when ItemsSource is not used. Only items deriving from Avalonia Control are displayed. Modify the collection on the UI thread; removing a control does not dispose it.</remarks>
    [Content]
    public ObservableCollection<IToolbarItem> Items { get; } = new();

    /// <summary>Gets or sets the source of control instances mirrored into Items.</summary>
    /// <remarks>The default is null. Assigning a source replaces the items; assigning null after a source clears them. Sources implementing INotifyCollectionChanged are observed through a weak subscription. Mutate the source on the UI thread. Unchanged control instances are preserved during updates.</remarks>
    public IEnumerable<IToolbarItem>? ItemsSource
    {
        get { return GetValue(ItemsSourceProperty); }
        set { SetValue(ItemsSourceProperty, value); }
    }

    /// <summary>Attaches the item collection to the new template panel and releases the previous panel.</summary>
    /// <param name="e">The applied template and its name scope.</param>
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        toolbarPanel?.Children.Clear();
        base.OnApplyTemplate(e);

        toolbarPanel = e.NameScope.Find<StackPanel>("PART_ToolbarPanel");
        if (toolbarPanel != null)
        {
            RebuildToolbarPanel();
            UpdateStyleClasses();
        }
    }

    /// <summary>Updates layout classes and source subscriptions when toolbar properties change.</summary>
    /// <param name="change">The property change to process.</param>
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
                WeakEvents.CollectionChanged.Unsubscribe(itemsSourceCollectionChanged, this);

            itemsSourceCollectionChanged = ReferenceEquals(ItemsSource, Items) ? null : ItemsSource as INotifyCollectionChanged;
            if (itemsSourceCollectionChanged != null)
                WeakEvents.CollectionChanged.Subscribe(itemsSourceCollectionChanged, this);

            UpdateItemsFromItemsSource();
        }
    }

    #region Private

    private void UpdateItemsFromItemsSource()
    {
        if (ReferenceEquals(ItemsSource, Items))
            return;

        var sourceItems = ItemsSource?.ToArray() ?? Array.Empty<IToolbarItem>();
        for (var index = 0; index < sourceItems.Length; index++)
        {
            var item = sourceItems[index];
            if (index < Items.Count && ReferenceEquals(Items[index], item))
                continue;

            var oldIndex = -1;
            for (var candidate = index + 1; candidate < Items.Count; candidate++)
            {
                if (ReferenceEquals(Items[candidate], item))
                {
                    oldIndex = candidate;
                    break;
                }
            }

            if (oldIndex >= 0)
                Items.Move(oldIndex, index);
            else
                Items.Insert(index, item);
        }

        while (Items.Count > sourceItems.Length)
            Items.RemoveAt(Items.Count - 1);
    }

    void IWeakEventSubscriber<NotifyCollectionChangedEventArgs>.OnEvent(object? sender, WeakEvent ev, NotifyCollectionChangedEventArgs e)
    {
        UpdateItemsFromItemsSource();
    }

    private void RebuildToolbarPanel()
    {
        if (toolbarPanel == null)
            return;

        var controls = Items.OfType<Control>().ToArray();
        var children = toolbarPanel.Children;
        for (var index = 0; index < controls.Length; index++)
        {
            var control = controls[index];
            if (index < children.Count && ReferenceEquals(children[index], control))
                continue;

            var oldIndex = children.IndexOf(control);
            if (oldIndex >= 0)
                children.Move(oldIndex, index);
            else
                children.Insert(index, control);
        }

        while (children.Count > controls.Length)
            children.RemoveAt(children.Count - 1);
    }

    private void UpdateStyleClasses()
    {
        Classes.Set("Horizontal", Orientation == Orientation.Horizontal);
        Classes.Set("Vertical", Orientation == Orientation.Vertical);
        Classes.Set("CompactStyle", DisplayMode == DisplayModeEnum.Compact);
    }

    private void OnItemsCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        RebuildToolbarPanel();
    }

    #endregion
}
