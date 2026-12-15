using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using FitApp_Test_1.Enums;
namespace FitApp_Test_1.Models;

public class FitActivity // couldn't use name Activity because of repeated class name
{
    public int Id { get; set; }
    public string Title { get; set; }

    public ActivityType Type { get; set; }

    public double Distance { get; set; }

    public double Pace { get; set; }

    public double Elevation { get; set; }

    public DateOnly Date { get; set; }



    public FitActivity() { }

    public FitActivity(string title, ActivityType type, double distance, double pace, double elevation, DateOnly date)
    {
        Title = title;
        Type = type;
        Distance = distance;
        Pace = pace;
        Elevation = elevation;
        Date = date;
    }
}

