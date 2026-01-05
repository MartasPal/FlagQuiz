using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FlagQuiz.Models;
using FlagQuiz.Repositories;

namespace FlagQuiz.ViewModels;

public partial class ScoreViewModel : BaseViewModel
{
    private readonly IGameRepository _repo;

    [ObservableProperty] private List<GameResult> lastResults = new();
    [ObservableProperty] private string bestText = "";

    public ScoreViewModel(IGameRepository repo) => _repo = repo;

    [RelayCommand]
    public async Task LoadAsync()
    {
        try
        {
            await _repo.InitializeAsync();
            LastResults = await _repo.GetLastResultsAsync(20);

            var best = await _repo.GetBestResultAsync();
            BestText = best == null
                ? "Best: -"
                : $"Best: {best.Score} points ({best.Difficulty}) on {best.PlayedAtUtc.ToLocalTime():g}";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error: {ex.Message}";
        }
    }
}

