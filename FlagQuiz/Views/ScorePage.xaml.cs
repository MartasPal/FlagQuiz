using FlagQuiz.ViewModels;

namespace FlagQuiz.Views;

public partial class ScorePage : ContentPage
{
    private readonly ScoreViewModel _vm;

    public ScorePage(ScoreViewModel vm)
    {
        InitializeComponent();
        BindingContext = _vm = vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _vm.LoadCommand.ExecuteAsync(null);
    }
}
