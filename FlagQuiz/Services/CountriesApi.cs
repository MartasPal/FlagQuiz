using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Text.Json;
using FlagQuiz.Models;

namespace FlagQuiz.Services;

public class CountriesApi : ICountriesApi
{
    private readonly HttpClient _http;

    public CountriesApi(HttpClient http) => _http = http;

    public async Task<List<Country>> GetCountriesAsync(Difficulty difficulty, CancellationToken ct)
    {
        var url = difficulty == Difficulty.Easy
            ? "https://restcountries.com/v3.1/region/europe"
            : "https://restcountries.com/v3.1/all";

        using var resp = await _http.GetAsync(url, ct);
        resp.EnsureSuccessStatusCode();

        var json = await resp.Content.ReadAsStringAsync(ct);
        var items = JsonSerializer.Deserialize<List<RestCountryDto>>(json, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        }) ?? new();

        return items
            .Where(x => x?.Name?.Common != null && x.Flags?.Png != null)
            .Select(x => new Country
            {
                Name = x!.Name!.Common!,
                FlagUrl = x.Flags!.Png!
            })
            .GroupBy(x => x.Name) // avoid duplicates by name
            .Select(g => g.First())
            .ToList();
    }

    private sealed class RestCountryDto
    {
        public NameDto? Name { get; set; }
        public FlagsDto? Flags { get; set; }

        public sealed class NameDto { public string? Common { get; set; } }
        public sealed class FlagsDto { public string? Png { get; set; } }
    }
}

