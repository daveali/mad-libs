using MadLibsApp.ViewModels;

namespace MadLibsApp.Tests.ViewModels;

/// <summary>
/// Concrete implementation for testing ViewModelBase since it's abstract.
/// </summary>
public class TestableViewModel : ViewModelBase { }

public class ViewModelBaseTests
{
       [Fact]
    public void Constructor_IsBusy_DefaultIsFalse()
         {
            // Act
        var vm = new TestableViewModel();

            // Assert
        vm.IsBusy.Should().BeFalse();
         }

       [Fact]
    public void IsBusy_CanBeSetToTrue()
         {
            // Arrange
        var vm = new TestableViewModel();

            // Act
        vm.IsBusy = true;

            // Assert
        vm.IsBusy.Should().BeTrue();
         }

       [Fact]
    public void IsBusy_CanBeSetToFalse()
         {
            // Arrange
        var vm = new TestableViewModel();
        vm.IsBusy = true;

            // Act
        vm.IsBusy = false;

            // Assert
        vm.IsBusy.Should().BeFalse();
         }

       [Fact]
    public void ViewModelBase_InheritsFromObservableObject()
         {
            // Act
        var vm = new TestableViewModel();

            // Assert
        vm.Should().BeAssignableTo<CommunityToolkit.Mvvm.ComponentModel.ObservableObject>();
         }
}
