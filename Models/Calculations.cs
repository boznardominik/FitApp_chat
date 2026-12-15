using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FitApp_Test_1.Enums;

namespace FitApp_Test_1.Models;
public static class Calculations
{
    public static double PaceToSpeed(FitActivity activity)
    {
        return 60 / activity.Pace;
    }
    public static double MET(FitActivity activity)
    {
        var speed = PaceToSpeed(activity);


        return activity.Type switch
        {
            ActivityType.Walk => speed switch
            {
                >= 6.4 => 6.0,
                >= 5.6 => 5.3,
                >= 4.0 => 4.8,
                >= 3.0 => 2.5,
                _ => 1.0
            },
            ActivityType.Run => speed switch
            {
                >= 19 => 20,
                >= 16 => 17,
                >= 14 => 15.5,
                >= 12 => 12.5,
                >= 11 => 10,
                >= 6 => 8,
                _ => 5
            },
            ActivityType.Cycling => speed switch
            {
                >= 30 => 17,
                >= 27 => 13,
                >= 24 => 11,
                >= 20 => 9,
                >= 16 => 5,
                _ => 3
            },
            ActivityType.Swimming => speed switch
            {
                >= 3.5 => 17,
                >= 3 => 14,
                >= 2.5 => 13,
                >= 2 => 9,
                >= 1 => 5,
                _ => 4
            },
            _ => 1
        };

        
    }
   
    public static double BMR(Profile? profile)
    {
        if (profile == null) return 0;

        var sexAdjust = profile.Gender == Gender.Male ? 5 : 161;  // same thing as commenter text below
        /*
        var sexAdjust = 5;     
        
        if(profile.Gender == Enums.Female)  
        {
            sexAdjust = 161;
        }
        */
        return 10 * profile.Weight
             + 6.26 * profile.Height
             - 5 * CalculateAge(profile.Birth)
             + sexAdjust; 
    }
    public static int CalculateAge(int birth)
    {
        return DateTime.Today.Year - birth;
    }



    /// <summary> Adjusts MET depending on elevation gain </summary>
    public static double AdjustMET(FitActivity activity) 
    {
        var met = MET(activity);
        if (activity.Distance <= 0 || activity.Elevation <= 0) return met;

        var gradePercent = activity.Elevation / (activity.Distance * 1000) * 100;
        var gradeFactor = activity.Type == ActivityType.Cycling ? 0.2 : 0.5;
        return met + gradeFactor * gradePercent;
    }
    public static double TimeHour(FitActivity activity)
    {
        return activity.Pace <= 0 ? 0 : activity.Distance / PaceToSpeed(activity);
    }

    public static double TimeMin(FitActivity activity)
    {
        return Math.Round(TimeHour(activity) * 60, 2);
        
    }
    public static double Cal(FitActivity activity, Profile profile)
    {
        var adjustWeight = profile.Weight;
        var calories = AdjustMET(activity) * adjustWeight * TimeHour(activity);
        return Math.Round(calories, 2);
    }
    /// <summary> Distance has to be in kilometers </summary>
    public static double CalKm(FitActivity activity, Profile profile)
    {
        return activity.Distance <= 0 ? 0 : Cal(activity, profile) / activity.Distance;
    }

    public static string HourMinSec(this FitActivity activity)
    {
        var totalSec = (int)Math.Round(TimeMin(activity) * 60);
        int hours = totalSec / 3600;
        int minutes = totalSec % 3600 / 60;
        int seconds = totalSec % 60;
        return $"{hours:D2}:{minutes:D2}:{seconds:D2}";
    }
    public static double TotalDistance(IEnumerable<FitActivity> activities)
    {
        double skupno = 0;
        foreach(var activity in activities)
        {
            skupno =+ activity.Distance;
        }
        return skupno;
    }
    public static double TotalTime(IEnumerable<FitActivity> activities)
    {
        double skupno = 0;
        foreach (var activity in activities)
        {
            skupno = + TimeHour(activity);
        }
        return skupno;
    }
    public static double TotalCal(IEnumerable<FitActivity> activities, Profile? profile)
    {
        double skupno = 0;

        if (profile == null) return 0;

        foreach (var activity in activities)
        {
            skupno = + Cal(activity, profile);
        }
        return skupno;
    }
    public static double AvarageSpeed(IEnumerable<FitActivity> activities)
    {


        return TotalTime(activities) <= 0 ? 0 : TotalDistance(activities) / TotalTime(activities);
       
    }
}
