using Avalonia.Controls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FitApp_Test_1.Models;
using FitApp_Test_1.Services;
using FitApp_Test_1.Enums;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Net.Cache;
using System.ComponentModel;


namespace FitApp_Test_1.ViewModels;

public partial class ProfileViewModel : ViewModelBase
{
    private readonly FitAppRepository _repository;

    public event Action? DeleteProfileRequested;
    public ProfileViewModel(FitAppRepository repository)
    {
        _repository = repository;
    }


    [ObservableProperty]
    private int age;
    [ObservableProperty]
    private Profile? thisProfile;
    [ObservableProperty]
    private double bmr;

    private int? _profileId;

    public void SetProfile(Profile? profile)
    {
        _profileId = profile?.Id;
        ThisProfile = profile;
        Bmr = Calculations.BMR(profile);
        Age = Calculations.CalculateAge(profile.Birth);
    }

    [RelayCommand]
    public void RefreshProfile()
    {

        if (_profileId.HasValue)
        {
            thisProfile = _repository.GetProfile(_profileId.Value);
        }
        else
        {
            thisProfile = null;
        }

        bmr = Calculations.BMR(thisProfile);
    }
    [RelayCommand] 
    private void Delete()
    {
        DeleteProfileRequested?.Invoke();
    }







}
