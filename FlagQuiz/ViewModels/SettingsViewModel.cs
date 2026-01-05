using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FlagQuiz.Models;
using FlagQuiz.Services;

namespace FlagQuiz.ViewModels;

public partial class SettingsViewModel : BaseViewModel
{
    private readonly ISettingsService _settings;

    public SettingsViewModel(ISettingsService settings)
    {
        _settings = settings;
        SelectedDifficulty = _settings.Difficulty;
    }

    [ObservableProperty]
    private Difficulty selectedDifficulty;

    partial void OnSelectedDifficultyChanged(Difficulty value)
    {
        _settings.Difficulty = value;
        StatusMessage = $"Difficulty saved: {value}";
    }

    [RelayCommand]
    public void ClearMessage() => StatusMessage = "";
}

