using MadLibsApp.Views;
using Microsoft.Maui.Controls;
using System.Windows.Input;
using NSubstitute;

namespace MadLibsApp.Tests.Behaviors;

public class EntryCompletedBehaviorTests
{
        [Fact]
    public void Command_Property_CanBeGetAndSet()
        {
            // Arrange
        var behavior = new EntryCompletedBehavior();
        var command = Substitute.For<ICommand>();

            // Act
        behavior.Command = command;

            // Assert
        behavior.Command.Should().BeSameAs(command);
        }

        [Fact]
    public void Command_Default_IsNull()
        {
            // Arrange & Act
        var behavior = new EntryCompletedBehavior();

            // Assert
        behavior.Command.Should().BeNull();
        }

        [Fact]
    public void Behavior_ImplementsCorrectBaseType()
        {
            // Act
        var behavior = new EntryCompletedBehavior();

            // Assert
        behavior.Should().BeAssignableTo<Behavior<Entry>>();
        }

        [Fact]
    public void CommandProperty_IsBindableProperty()
        {
            // Act & Assert
        EntryCompletedBehavior.CommandProperty.Should().NotBeNull();
        EntryCompletedBehavior.CommandProperty.PropertyName.Should().Be("Command");
        }
}
