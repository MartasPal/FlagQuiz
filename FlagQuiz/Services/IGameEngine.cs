using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using FlagQuiz.Models;

namespace FlagQuiz.Services;

public interface IGameEngine
{
    string Normalize(string s);
    bool IsCorrectAnswer(Country country, string userInput);
}

