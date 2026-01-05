using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using FlagQuiz.Models;
using SQLite;

namespace FlagQuiz.Repositories;

public class GameRepository : IGameRepository
{
    private readonly SQLiteAsyncConnection _db;

    public GameRepository(string dbPath)
    {
        _db = new SQLiteAsyncConnection(dbPath);
    }

    public async Task InitializeAsync()
    {
        await _db.CreateTableAsync<UsedCountry>();
        await _db.CreateTableAsync<GameResult>();
    }

    public async Task<HashSet<string>> GetUsedCountriesAsync(Difficulty difficulty)
    {
        var diff = difficulty.ToString();
        var rows = await _db.Table<UsedCountry>()
            .Where(x => x.Difficulty == diff)
            .ToListAsync();

        return rows.Select(x => x.CountryName).ToHashSet(StringComparer.OrdinalIgnoreCase);
    }

    public Task MarkCountryUsedAsync(Difficulty difficulty, string countryName)
    {
        return _db.InsertAsync(new UsedCountry
        {
            Difficulty = difficulty.ToString(),
            CountryName = countryName
        });
    }

    public async Task ResetUsedAsync(Difficulty difficulty)
    {
        var diff = difficulty.ToString();
        var rows = await _db.Table<UsedCountry>().Where(x => x.Difficulty == diff).ToListAsync();
        foreach (var r in rows)
            await _db.DeleteAsync(r);
    }

    public Task AddResultAsync(GameResult result) => _db.InsertAsync(result);

    public async Task<List<GameResult>> GetLastResultsAsync(int count)
    {
        return await _db.Table<GameResult>()
            .OrderByDescending(x => x.PlayedAtUtc)
            .Take(count)
            .ToListAsync();
    }

    public async Task<GameResult?> GetBestResultAsync()
    {
        return await _db.Table<GameResult>()
            .OrderByDescending(x => x.Score)
            .FirstOrDefaultAsync();
    }
}

