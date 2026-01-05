using FlagQuiz.ViewModels;

namespace FlagQuiz.Views;

public partial class GamePage : ContentPage
{
    private readonly GameViewModel _vm;
    public GamePage(GameViewModel vm)
    {
        InitializeComponent();
        BindingContext = _vm = vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _vm.InitializeAsync();
    }
}
