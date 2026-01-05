using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;
using FlagQuiz.Models;

namespace FlagQuiz.Services;

public class GameEngine : IGameEngine
{
    public bool IsCorrectAnswer(Country country, string userInput)
        => Normalize(userInput) == Normalize(country.Name);

    public string Normalize(string s)
    {
        s = (s ?? "").Trim().ToLowerInvariant();

        // Remove diacritics
        var formD = s.Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder();
        foreach (var ch in formD)
        {
            var uc = CharUnicodeInfo.GetUnicodeCategory(ch);
            if (uc != UnicodeCategory.NonSpacingMark)
                sb.Append(ch);
        }
        return sb.ToString().Normalize(NormalizationForm.FormC);
    }
}

