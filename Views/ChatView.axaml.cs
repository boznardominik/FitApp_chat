using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace FitApp_Test_1.Views;

public partial class ChatView : UserControl
{
    public ChatView()
    {
        InitializeComponent();
    }
    private void InitializeComponent()
    {
           AvaloniaXamlLoader.Load(this);
    }

}