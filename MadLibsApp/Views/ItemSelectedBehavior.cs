using System.Windows.Input;
using Microsoft.Maui.Controls;

namespace MadLibsApp.Views;

/// <summary>
/// Behavior that binds a CollectionView's selection changed event to an ICommand.
/// The selected item is passed as the command parameter.
/// After the command executes, the selection is cleared.
/// </summary>
public class ItemSelectedBehavior : Behavior<CollectionView>
{
    public static readonly BindableProperty CommandProperty =
        BindableProperty.Create(
            nameof(Command),
            typeof(ICommand),
            typeof(ItemSelectedBehavior),
            null);

    public ICommand Command
    {
        get => (ICommand)GetValue(CommandProperty);
        set => SetValue(CommandProperty, value);
    }

    protected override void OnAttachedTo(CollectionView collectionView)
    {
        collectionView.SelectionChanged += OnSelectionChanged;
        base.OnAttachedTo(collectionView);
    }

    protected override void OnDetachingFrom(CollectionView collectionView)
    {
        collectionView.SelectionChanged -= OnSelectionChanged;
        base.OnDetachingFrom(collectionView);
    }

    private void OnSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (sender is not CollectionView collectionView)
            return;

        var selectedItem = e.CurrentSelection.FirstOrDefault();
        collectionView.SelectedItem = null;

        if (selectedItem is not null && Command?.CanExecute(selectedItem) == true)
        {
            Command.Execute(selectedItem);
        }
    }
}
