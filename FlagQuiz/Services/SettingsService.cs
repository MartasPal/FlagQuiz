using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using FlagQuiz.Models;

namespace FlagQuiz.Services;

public class SettingsService : ISettingsService
{
    private const string DifficultyKey = "difficulty";

    public Difficulty Difficulty
    {
        get
        {
            var raw = Preferences.Get(DifficultyKey, Difficulty.Easy.ToString());
            return Enum.TryParse(raw, out Difficulty d) ? d : Difficulty.Easy;
        }
        set => Preferences.Set(DifficultyKey, value.ToString());
    }
}
 
