using Avalonia.Controls;
using Avalonia.Interactivity;
using ExamApp.Data;
using ExamApp.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;


namespace ExamApp.Pages.UserControls.Admin;

public partial class CreateAndChangeRequest : Window
{
    private Request? _request;
    public CreateAndChangeRequest()
    {
        InitializeComponent();
        var status = App.DbContext.Statuses.ToList();
        statusT.ItemsSource = status;
        _request = VariableData.selectedRequest;
    }

    private void SaveButton_Click(object? sender, RoutedEventArgs e)
    {
    }
}