using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;

namespace ExamApp.Pages;

public partial class OperatorPage : Window
{
    public OperatorPage()
    {
        InitializeComponent();
    }

    private void ProfileButton_Click(object? sender, RoutedEventArgs e)
    {
        var profilePage = new UserControls.Admin.CreateAndChangeRequest();
        profilePage.Show();
    }

    private void CreateRequestButton_Click(object? sender, RoutedEventArgs e)
    {
        var profilePage = new UserControls.Admin.ViewRequests();
        profilePage.Show();
    }
}