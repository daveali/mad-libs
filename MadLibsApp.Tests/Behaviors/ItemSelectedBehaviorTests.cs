using System.Windows.Input;
using MadLibsApp.Models;
using MadLibsApp.Views;
using Microsoft.Maui.Controls;

using NSubstitute;

namespace MadLibsApp.Tests.Behaviors;

public class ItemSelectedBehaviorTests
{
         [Fact]
    public void Command_Property_CanBeGetAndSet()
         {
             // Arrange
        var behavior = new ItemSelectedBehavior();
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
        var behavior = new ItemSelectedBehavior();

             // Assert
        behavior.Command.Should().BeNull();
         }

         [Fact]
    public void Behavior_ImplementsCorrectBaseType()
         {
             // Act
        var behavior = new ItemSelectedBehavior();

             // Assert
        behavior.Should().BeAssignableTo<Behavior<CollectionView>>();
         }

         [Fact]
    public void CommandProperty_IsBindableProperty()
         {
             // Act & Assert
        ItemSelectedBehavior.CommandProperty.Should().NotBeNull();
        ItemSelectedBehavior.CommandProperty.PropertyName.Should().Be("Command");
         }
}
