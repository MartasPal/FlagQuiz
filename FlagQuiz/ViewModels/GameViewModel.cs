using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FlagQuiz.Models;
using FlagQuiz.Repositories;
using FlagQuiz.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlagQuiz.ViewModels;

public partial class GameViewModel : BaseViewModel
{
    private readonly ISettingsService _settings;
    private readonly ICountriesApi _api;
    private readonly IGameRepository _repo;
    private readonly IGameEngine _engine;

    private List<Country> _pool = new();
    private HashSet<string> _used = new(StringComparer.OrdinalIgnoreCase);

    private Country? _current;

    [ObservableProperty] private string flagUrl = "";
    [ObservableProperty] private string userAnswer = "";
    [ObservableProperty] private string hintText = "";
    [ObservableProperty] private bool isHintVisible;
    [ObservableProperty] private string scoreText = "Score: 0";
    [ObservableProperty] private string levelText = "Level: 1";

    private int _score;
    private int _correct;
    private int _level;
    private bool _hintUsedThisRound;

    public GameViewModel(ISettingsService settings, ICountriesApi api, IGameRepository repo, IGameEngine engine)
    {
        _settings = settings;
        _api = api;
        _repo = repo;
        _engine = engine;
    }

    [RelayCommand]
    public async Task InitializeAsync()
    {
        if (IsBusy) return;
        IsBusy = true;

        try
        {
            StatusMessage = "Loading countries...";
            await _repo.InitializeAsync();

            var diff = _settings.Difficulty;
            _used = await _repo.GetUsedCountriesAsync(diff);

            _pool = await _api.GetCountriesAsync(diff, CancellationToken.None);

            ResetRunState();
            await NextAsync();
            StatusMessage = "";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private void ResetRunState()
    {
        _score = 0;
        _correct = 0;
        _level = 1;
        UpdateUiCounters();
    }

    private void UpdateUiCounters()
    {
        ScoreText = $"Score: {_score}";
        LevelText = $"Level: {_level}";
    }

    [RelayCommand]
    public async Task NextAsync()
    {
        IsHintVisible = false;
        HintText = "";
        _hintUsedThisRound = false;
        UserAnswer = "";

        if (_pool.Count == 0)
        {
            StatusMessage = "No data available.";
            return;
        }

        // Get next unused country
        var available = _pool.Where(c => !_used.Contains(c.Name)).ToList();

        if (available.Count == 0)
        {
            // Completed all levels for this difficulty
            await SaveResultAsync();
            StatusMessage = "You completed all flags! Result saved to Score.";
            return;
        }

        // Random pick
        var idx = Random.Shared.Next(available.Count);
        _current = available[idx];

        FlagUrl = _current.FlagUrl;
        StatusMessage = "";
        UpdateUiCounters();
    }

    [RelayCommand]
    public async Task HintAsync()
    {
        if (_current == null) return;
        if (_hintUsedThisRound) return;

        _score -= 2;
        _hintUsedThisRound = true;

        HintText = $"Answer: {_current.Name}";
        IsHintVisible = true;

        UpdateUiCounters();

        await SaveProgressSnapshotAsync();
    }


    [RelayCommand]
    public async Task SubmitAsync()
    {
        if (_current == null) return;

        var ok = _engine.IsCorrectAnswer(_current, UserAnswer);

        if (ok)
        {
            _score += 2;
            _correct += 1;

            _used.Add(_current.Name);
            await _repo.MarkCountryUsedAsync(_settings.Difficulty, _current.Name);

            _level += 1;
            UpdateUiCounters();

            await SaveProgressSnapshotAsync();

            StatusMessage = "Correct! +2 points";
            await NextAsync();
        }

        else
        {
            StatusMessage = "Wrong answer. Try again or use a hint.";
        }
    }

    [RelayCommand]
    public async Task ResetProgressAsync()
    {
        var diff = _settings.Difficulty;
        await _repo.ResetUsedAsync(diff);
        _used = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        ResetRunState();
        await NextAsync();

        StatusMessage = "Progress reset for current difficulty.";
    }

    private async Task SaveResultAsync()
    {
        await _repo.AddResultAsync(new GameResult
        {
            Difficulty = _settings.Difficulty.ToString(),
            Score = _score,
            CorrectCount = _correct,
            PlayedAtUtc = DateTime.UtcNow
        });
    }
    private async Task SaveProgressSnapshotAsync()
    {
        await _repo.AddResultAsync(new GameResult
        {
            Difficulty = _settings.Difficulty.ToString(),
            Score = _score,               
            CorrectCount = _correct,      
            PlayedAtUtc = DateTime.UtcNow
        });
    }

}

