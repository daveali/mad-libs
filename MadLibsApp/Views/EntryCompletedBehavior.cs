using System.Windows.Input;
using Microsoft.Maui.Controls;

namespace MadLibsApp.Views;

/// <summary>
/// Behavior that binds an Entry's Completed event to an ICommand.
/// The Entry's text is passed as the command parameter.
/// </summary>
public class EntryCompletedBehavior : Behavior<Entry>
{
    public static readonly BindableProperty CommandProperty =
        BindableProperty.Create(
            nameof(Command),
            typeof(ICommand),
            typeof(EntryCompletedBehavior),
            null);

    public ICommand Command
    {
        get => (ICommand)GetValue(CommandProperty);
        set => SetValue(CommandProperty, value);
    }

    protected override void OnAttachedTo(Entry entry)
    {
        entry.Completed += OnCompleted;
        base.OnAttachedTo(entry);
    }

    protected override void OnDetachingFrom(Entry entry)
    {
        entry.Completed -= OnCompleted;
        base.OnDetachingFrom(entry);
    }

    private void OnCompleted(object? sender, EventArgs e)
    {
        if (sender is not Entry entry)
            return;

        if (Command?.CanExecute(entry.Text) == true)
        {
            Command.Execute(entry.Text);
        }
    }
}
