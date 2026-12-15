using Avalonia.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FitApp_Test_1.Enums;
using FitApp_Test_1.Models;
using FitApp_Test_1.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitApp_Test_1.ViewModels;

public partial class ActivityViewModel : ViewModelBase
{
    private readonly FitAppRepository _repository;

    private int? _profileId;

    private Profile? _profile;

    private readonly List<ActivityDisplay> _allActivityRows = new();

    [ObservableProperty]
    private ObservableCollection<FitActivity> activities = new();

    [ObservableProperty]
    private ObservableCollection<ActivityDisplay> activitiesUI = new();

    [ObservableProperty]
    private ActivityDisplay? selectedUI;

    [ObservableProperty]
    private int sumActivities;

    [ObservableProperty]
    private List<string> sortOptions = new() { "Title", "Type", "Pace", "Distance", "Calories" };

    [ObservableProperty]
    private string selectedSort = "Type";

    [ObservableProperty]
    private string search = "";

    partial void OnSearchChanged(string value) => ApplySearchAndSort();

    




    // kar isnerta uporabnik
    [ObservableProperty]
    private string titleIn = "";
    [ObservableProperty]
    private ActivityType typeIn = ActivityType.Run;

    partial void OnTypeInChanged(ActivityType value)
    {
        SetPaceRange(value);
    }

    [ObservableProperty] private double distanceIn;
    [ObservableProperty] private double paceIn;
    [ObservableProperty] private double paceMin = 1;
    [ObservableProperty] private double paceMax = 10;
    [ObservableProperty] private double elevationIn;
    [ObservableProperty] private DateOnly dateIn = DateOnly.FromDateTime(DateTime.Today);
    [ObservableProperty] private string errorMessage = "";

    [ObservableProperty] private double cal;
    [ObservableProperty] private double calkm;
    [ObservableProperty] private double speed;
    [ObservableProperty] private string time = "";
    [ObservableProperty] private string typeU;

    [ObservableProperty] private bool detailsVsibility;

    public List<ActivityType> Types { get; } = Enum.GetValues<ActivityType>().ToList();

    public ActivityViewModel(FitAppRepository repository)
    {
        _repository = repository;
        SetPaceRange(TypeIn);
    }

    /// <summary>
    /// Glavni view model pokliče to metodo, ko uporabnik zamenja profil.
    /// S tem zagotovimo, da seznam nikoli ne kaže vadb drugega profila.
    /// </summary>
    public void SetProfile(Profile? profile)
    {
        _profile = profile;
        _profileId = profile?.Id;
        SelectedUI = null;
        RefreshActivities();
    }

    [RelayCommand]
    private void Sort()
    {
        ApplySearchAndSort();
    }

    [RelayCommand]
    private void AddActivity()
    {
        ErrorMessage = ValidateActivityInput();
        if (ErrorMessage.Length > 0) return;

        
        var activity = new FitActivity(titleIn, typeIn, distanceIn, paceIn, elevationIn, dateIn);
        // pri validateActivity se pregleda da prfileId ni null;
        _repository.AddActivity(_profileId!.Value, activity);
        TitleIn = "";
        DistanceIn = 0;
        ElevationIn = 0;
        ErrorMessage = "";
        RefreshActivities();
    }

    private string ValidateActivityInput()
    {
        if (_profileId is null)
            return "Select the profile first";
        if (!double.IsFinite(DistanceIn) || DistanceIn <= 0)
            return "Distance has to be a positive number";
        if (!double.IsFinite(ElevationIn) || ElevationIn < 0)
            return "Elevation ha so be 0 or positive number";
        return "";
    }

    [RelayCommand]
    private void RemoveSelected()
    {
        if (SelectedUI is null || _profileId is null) return;

        _repository.DeleteActivity(_profileId.Value, SelectedUI.Activity);
        SelectedUI = null;
        RefreshActivities();
    }
    private void SetPaceRange(ActivityType type)
    {
        (PaceMin, PaceMax, PaceIn) = type switch
        {
            ActivityType.Walk => (60.0 / 7, 60.0 / 1, 60 / 5),
            ActivityType.Run => (60 / 40, 60 / 7, 60 / 10),
            ActivityType.Cycling => (60 / 60, 60 / 1, 60 / 20),
            _ => (60 / 9, 60 / 1, 60 / 3)
        };
    }
    private void RefreshActivities()
    {
        List<FitActivity> activityList;

        if(_profileId.HasValue)
        {
            activityList = _repository.GetActivities(_profileId.Value);
        }
        else
        {
            activityList = new List<FitActivity>();
        }

        Activities = new ObservableCollection<FitActivity>(activityList);
        SumActivities = Activities.Count();
        _allActivityRows.Clear();

        foreach (var activity in Activities)
        {
            var calories = _profile is null ? 0 : Calculations.Cal(activity, _profile);
            _allActivityRows.Add(new ActivityDisplay 
            { 
                Activity = activity,
                Kcal = calories 
            });
        }
        ApplySearchAndSort();
    }
    private void ApplySearchAndSort()
    {
        IEnumerable<ActivityDisplay> results = _allActivityRows;

        if (!string.IsNullOrWhiteSpace(search))
        {
            results = results.Where(row => row.DisplayTitle.Contains(
                Search.Trim(), StringComparison.CurrentCultureIgnoreCase));
        }
       
        results = SelectedSort switch
        {
            "Title" => results.OrderBy(row => row.DisplayTitle, StringComparer.CurrentCultureIgnoreCase),
            "Pace" => results.OrderByDescending(row => row.Activity.Pace),
            "Distance" => results.OrderBy(row => row.Activity.Distance),
            "Calories" => results.OrderByDescending(row => row.Kcal),
            "Type" => results.OrderBy(row => row.Activity.Type)
        };

        ActivitiesUI = new ObservableCollection<ActivityDisplay>(results);
    }
    partial void OnSelectedUIChanged(ActivityDisplay? value)
    {
        if (value is null || _profile is null)
        {
            DetailsVsibility = false;
            return;
        }
        Cal = Calculations.Cal(value.Activity, _profile);
        Calkm = Calculations.CalKm(value.Activity, _profile);
        Speed = Calculations.PaceToSpeed(value.Activity);
        Time = value.Activity.HourMinSec();
        TypeU = value.Activity.Type.ToString();
        DetailsVsibility = true;

    } 
    
}
