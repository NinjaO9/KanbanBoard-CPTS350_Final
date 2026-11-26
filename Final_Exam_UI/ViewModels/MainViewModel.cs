namespace Final_Exam_UI.ViewModels;

using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using Final_Exam_UI.Models;

public partial class MainViewModel : ViewModelBase
{
    [ObservableProperty]
    public partial bool IsPaneOpen { get; set; }

    public ObservableCollection<Button> NavItems { get; }

    public Button SelectedNavItem { get; set; }

    public MainViewModel()
    {
        IsPaneOpen = false;
        NavItems = new ObservableCollection<Button>();
    }

    public void TogglePaneCommand() => this.IsPaneOpen = !this.IsPaneOpen;
}