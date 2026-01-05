using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using FlagQuiz.Models;

namespace FlagQuiz.Services;

public interface ICountriesApi
{
    Task<List<Country>> GetCountriesAsync(Difficulty difficulty, CancellationToken ct);
}

