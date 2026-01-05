using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using SQLite;

namespace FlagQuiz.Models;

public class GameResult
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public string Difficulty { get; set; } = "";
    public int Score { get; set; }
    public int CorrectCount { get; set; }
    public DateTime PlayedAtUtc { get; set; }
}

