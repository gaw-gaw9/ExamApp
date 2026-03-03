using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using System;

namespace ExamApp.Pages;

public partial class AdminPage : Window
{
    public AdminPage()
    {
        InitializeComponent();
    }



    private void ViewRequestsButtonClick(object? sender, RoutedEventArgs e)
    {
        MainControl.Content = new UserControls.Admin.ViewRequests();
    }

    private void ViewUsersButtonClick(object? sender, RoutedEventArgs e)
    {
        MainControl.Content = new UserControls.Admin.ViewUsers();
    }

    private void CreateRequestsButton_Click(object? sender, RoutedEventArgs e)
    {
        var profilePage = new UserControls.Admin.CreateAndChangeRequest();
        profilePage.Show();
    }

    private void CreateUsersButton_Click(object? sender, RoutedEventArgs e)
    {
        var profilePage = new UserControls.Admin.CreateAndChangeUser();
        profilePage.Show();
    }
}