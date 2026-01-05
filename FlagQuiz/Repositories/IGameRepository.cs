using FlagQuiz.Models;

namespace FlagQuiz.Repositories;

public interface IGameRepository
{
    Task InitializeAsync();

    Task<HashSet<string>> GetUsedCountriesAsync(Difficulty difficulty);
    Task MarkCountryUsedAsync(Difficulty difficulty, string countryName);
    Task ResetUsedAsync(Difficulty difficulty);

    Task AddResultAsync(GameResult result);
    Task<List<GameResult>> GetLastResultsAsync(int count);
    Task<GameResult?> GetBestResultAsync();
}
