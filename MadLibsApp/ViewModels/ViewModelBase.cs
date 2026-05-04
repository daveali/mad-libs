namespace MadLibsApp.ViewModels;

using CommunityToolkit.Mvvm.ComponentModel;

public abstract partial class ViewModelBase : ObservableObject
{
    public bool IsBusy { get; set; }
}
