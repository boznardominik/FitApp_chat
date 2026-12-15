using CommunityToolkit.Mvvm.ComponentModel;
using FitApp_Test_1.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FitApp_Test_1.Enums;

namespace FitApp_Test_1.ViewModels;

public partial class ActivityDisplay : ObservableObject
{
    [ObservableProperty]
    private FitActivity activity = new();
    [ObservableProperty]
    private double kcal;

    public string DisplayTitle => string.IsNullOrWhiteSpace(Activity.Title)
        ? Activity.Type.ToString()
        : Activity.Title;

    partial void OnActivityChanged(FitActivity value)
    {
        OnPropertyChanged(nameof(DisplayTitle));
        OnPropertyChanged(nameof(DifColour));
        OnPropertyChanged(nameof(BackColour));
    }

    public string DifColour
    {
        get
        {
            return activity.Type switch
            {
                ActivityType.Walk => "#15803D",
                ActivityType.Run => "#C2410C",
                ActivityType.Cycling => "#1D4ED8",
                ActivityType.Swimming => "#7E22CE",
                _ => "#475569"
            };
        }
    }
    public string BackColour
    {
        get
        {
            return activity.Type switch
            {
                ActivityType.Walk => "#DCFCE7",
                ActivityType.Run => "#FFEDD5",
                ActivityType.Cycling => "#DBEAFE",
                ActivityType.Swimming => "#F3E8FF",
                _ => "#F1F5F9"
            };
        }
    }
}
