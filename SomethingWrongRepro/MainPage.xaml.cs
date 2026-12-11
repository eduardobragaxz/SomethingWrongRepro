using Microsoft.UI.Xaml.Controls;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace SomethingWrongRepro;

public sealed partial class MainPage : Page
{
    readonly bool loadTextBlock;
    public MainPage()
    {
        InitializeComponent();
        loadTextBlock = true;
    }
}
