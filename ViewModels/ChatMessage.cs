using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitApp_Test_1.ViewModels;

public class ChatMessage
{
    public string Role { get; } 
    public string Text { get; } 

    public ChatMessage(string role, string text)
    {
        Role = role;
        Text = text;
    }
}
