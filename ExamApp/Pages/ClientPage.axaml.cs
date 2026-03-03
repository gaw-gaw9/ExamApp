using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;

namespace ExamApp.Pages;

public partial class ClientPage : Window
{
    public ClientPage()
    {
        InitializeComponent();
    }

    private void ProfileButtonClick(object? sender, RoutedEventArgs e)
    {
        var profilePage = new UserControls.Client.ChangeProfile();
        profilePage.Show();
    }

    
    private void CreateRequestButtonClick(object? sender, RoutedEventArgs e)
    {
        var createRequestPage = new UserControls.Client.CreateRequest();
        createRequestPage.Show();
    }
}