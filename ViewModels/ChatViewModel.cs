using CommunityToolkit.Mvvm.ComponentModel;
using FitApp_Test_1.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FitApp_Test_1.Models;
using CommunityToolkit.Mvvm.Input;

namespace FitApp_Test_1.ViewModels;

public partial class ChatViewModel : ViewModelBase
{
    private ChatService _chatService;

    [ObservableProperty]
    private ObservableCollection<ChatMessage> messages = new();

    [ObservableProperty]
    private string messageInput = string.Empty;

    [ObservableProperty]
    private string statusMessage = "Ask about your status or progress";

    [ObservableProperty]
    private bool isSending;

    [ObservableProperty]
    private string profileName = "";


    public ChatViewModel(ChatService chatService)
    {
        _chatService = chatService;
    }

    public void SetProfile(Profile profile)
    {
        _chatService.SetProfile(profile);
        ProfileName = profile.Name;
        messages.Clear();
    }

    [RelayCommand]
    private async Task SendMessageAsync()
    {
        var question = MessageInput.Trim();
        if (question.Length == 0 || IsSending) return;

        MessageInput = string.Empty;
        Messages.Add(new ChatMessage("Ti", question));
        IsSending = true;
        StatusMessage = "Fit AI is analyzing your question...";

        try
        {
            var answer = await _chatService.SendAsync(question);
            Messages.Add(new ChatMessage("Fit AI", answer));
            StatusMessage = "The answer is based on your activity data. Predictions are estimates.";
        }
        catch (Exception ex)
        {
            Messages.Add(new ChatMessage("Fit AI", ex.Message));
            StatusMessage = "Some problems accured";
        }
        finally
        {
            IsSending = false;
        }
    }
}
