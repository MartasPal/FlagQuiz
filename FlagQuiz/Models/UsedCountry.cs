using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using SQLite;

namespace FlagQuiz.Models;

public class UsedCountry
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public string Difficulty { get; set; } = "";
    public string CountryName { get; set; } = "";
}
