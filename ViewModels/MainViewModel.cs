using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FitApp_Test_1.Models;
using FitApp_Test_1.Services;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Net.WebSockets;
using System.Reflection.Metadata.Ecma335;
using System.Transactions;

namespace FitApp_Test_1.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    private readonly FitAppRepository _repository;


    [ObservableProperty]
    private ViewModelBase currentViewModel = null!;

    [ObservableProperty]
    private bool navigationVisibility;

    [ObservableProperty]
    private ObservableCollection<Profile> profiles = new();

    [ObservableProperty]
    private Profile? selectedProfile;


    public AddProfileViewModel AddProfileVM { get; }

    public ChatViewModel ChatVM { get; }

    public ActivityViewModel ActivityVM { get; }
    public ProfileViewModel ProfileVM { get; }
   // public StatisticsViewModel StatisticsVM { get; }

    public MainViewModel(FitAppRepository repository)
    {


        _repository = repository;


        AddProfileVM = new AddProfileViewModel(repository);
        ActivityVM = new ActivityViewModel(repository);
        ProfileVM = new ProfileViewModel(repository);
        // StatisticVM = new StatisticViewModel(repository);
        ChatVM = new ChatViewModel(new ChatService(repository));


        AddProfileVM.ProfileSaved += OnProfileSaved;
        

        LoadProfiles();
        ProfileVM.DeleteProfileRequested += OnDeleteProfileRequested;
    }


    private void LoadProfiles()
    {
        Profiles = new ObservableCollection<Profile>(_repository.GetProfiles());
        SelectedProfile = Profiles.FirstOrDefault();

        if(SelectedProfile is null)
        {
            AddProfileVM.LoadProfile(null);
            CurrentViewModel = AddProfileVM;
            NavigationVisibility = false;
            return;
        }
        CurrentViewModel = ProfileVM;
        NavigationVisibility = true;
    }
    partial void OnSelectedProfileChanged(Profile? value)
    {
        if (value is not null)
        {
            SetViewForProfile(value);
        }
        

    }
    private void SetViewForProfile(Profile profile)
    {
       ActivityVM.SetProfile(profile);
       ProfileVM.SetProfile(profile);
       ChatVM.SetProfile(profile);
      // StatisticVM.SetProfile(profile);
    }



    [RelayCommand]
    private void ShowAddProfile()
    {
        if(SelectedProfile is not null)
        {
            var latestProfile = _repository.GetProfile(SelectedProfile.Id);
            AddProfileVM.LoadProfile(latestProfile);
        }
        CurrentViewModel = AddProfileVM;
    }

    [RelayCommand]
    private void NewProfile()
    {
        AddProfileVM.LoadProfile(null);
        CurrentViewModel = AddProfileVM;
    }

    [RelayCommand]
    private void ShowActivity()
    {
        if (selectedProfile is null) return;

        NavigationVisibility = true;
        CurrentViewModel = ActivityVM;
    }
    [RelayCommand]
    private void ShowProfile() //
    {
        if (selectedProfile is null) return;
        NavigationVisibility = true;
        CurrentViewModel = ProfileVM;
    }
    [RelayCommand]
    private void ShowChat()
    {
        if (selectedProfile is null) return;
        NavigationVisibility = true;
        CurrentViewModel = ChatVM;
    }

    private void OnProfileSaved()
    {
        Profiles = new ObservableCollection<Profile>(_repository.GetProfiles());
        SelectedProfile = Profiles.FirstOrDefault(profile => profile.Id == AddProfileVM.ProfileId);

        // Nastavitev IzbranProfil zgoraj je že osvežila pripadajoče view modele.
        NavigationVisibility = SelectedProfile is not null;
        CurrentViewModel = ProfileVM;
    }
    private void OnDeleteProfileRequested()
    {
        if (SelectedProfile == null) return;

        _repository.DeleteProfile(SelectedProfile.Id);
        SelectedProfile = null;

        LoadProfiles();
    }
}
