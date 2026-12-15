using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace FitApp_Test_1.Views;

public partial class AddProfileView : UserControl
{
    public AddProfileView()
    {
        InitializeComponent();
    }
    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
    }
}