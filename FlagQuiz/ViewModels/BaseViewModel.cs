using CommunityToolkit.Mvvm.ComponentModel;

namespace FlagQuiz.ViewModels;

public partial class BaseViewModel : ObservableObject
{
    [ObservableProperty]
    private bool isBusy;

    [ObservableProperty]
    private string statusMessage = "";
}
