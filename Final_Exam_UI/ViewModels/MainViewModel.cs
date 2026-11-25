using CommunityToolkit.Mvvm.ComponentModel;

namespace Final_Exam_UI.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    [ObservableProperty] public partial string Greeting { get; set; } = "Welcome to Avalonia!";
}