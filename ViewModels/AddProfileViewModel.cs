using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FitApp_Test_1.Enums;
using FitApp_Test_1.Models;
using FitApp_Test_1.Services;
using System;
using System.Buffers;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.InteropServices.Marshalling;
using System.Runtime.Intrinsics.X86;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace FitApp_Test_1.ViewModels;

public partial class AddProfileViewModel : ViewModelBase
{
    private readonly FitAppRepository _repository;


    // Dogodek sporoči glavnemu view modelu, da je profil uspešno shranjen.
    public event Action? ProfileSaved;

    // Ti dve vrednosti določita, ali obrazec ustvarja nov profil ali ureja obstoječega.
    public int? ProfileId { get; private set; }
    public bool NewProfile { get; private set; }


    [ObservableProperty] private string name = "";
    [ObservableProperty] private Gender gender;
    [ObservableProperty] private double weight;
    [ObservableProperty] private double height;
    [ObservableProperty] private string errorMessage = "";
    [ObservableProperty] private int birth;


    public ObservableCollection<int> BirthYears { get; } = new();

    

    public bool IsMale
    {
        get => gender == Gender.Male;
        set { if (value) gender = Gender.Male; }
    }
    public bool IsFemale
    {
        get => gender == Gender.Female;
        set { if (value) gender = Gender.Female; }
    }
    partial void OnGenderChanged(Gender value) 
    {
        OnPropertyChanged(nameof(IsMale));
        OnPropertyChanged(nameof(IsFemale));
    }

    public AddProfileViewModel(FitAppRepository repository)
    {
        _repository = repository;

        for (int year = DateTime.Today.Year; year >= DateTime.Today.Year - 100; year--)
        {
            BirthYears.Add(year);
        }
    }

    public void LoadProfile(Profile? profile)
    {
        if(profile != null)
        {
            ProfileId = profile.Id;
            NewProfile = false;

            name = profile.Name ?? "";
            gender = profile.Gender;
            weight = profile.Weight;
            height = profile.Height;
            birth = profile.Birth;
        }
        else
        {
            ProfileId = null;
            NewProfile = true;

            name = "";
            gender = Gender.Male;
            weight = 0;
            height = 0;
            birth = DateTime.Today.Year - 25;  // tukaj nastavim na neko povprecno leto
        }
    }
    [RelayCommand]
    private void Save()
    {
        ErrorMessage = ValidateProfile();
        if (ErrorMessage.Length > 0) return;

        var profile = new Profile(gender, weight, height, birth)
        {
            Id = NewProfile ? 0 : ProfileId ?? 0,
            Name = name.Trim()
        };

        ProfileId = _repository.SaveProfile(profile);
        NewProfile = false;

        ProfileSaved?.Invoke();
    }



    private string ValidateProfile()
    {
        if (string.IsNullOrWhiteSpace(name)) return "Enter your name";
        if (!double.IsFinite(weight) || weight < 40 || weight > 400) return "Weight has to be between 40 and 400 kg";
        if (!double.IsFinite(height) || height < 60 || height > 250) return "Height has to be between 60 and 250 cm";

        return "";
    }
}
