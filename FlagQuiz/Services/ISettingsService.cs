using FlagQuiz.Models;

namespace FlagQuiz.Services;

public interface ISettingsService
{
    Difficulty Difficulty { get; set; }
}
