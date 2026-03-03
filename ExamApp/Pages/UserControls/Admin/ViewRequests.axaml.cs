using System;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using ExamApp.Data;
using ExamApp.Models;
using Microsoft.EntityFrameworkCore;

namespace ExamApp.Pages.UserControls.Admin;

public partial class ViewRequests : UserControl
{
    public ViewRequests()
    {
        InitializeComponent();
        LoadRequests();
    }

    internal void Show()
    {
        throw new NotImplementedException();
    }

    private void LoadRequests()
    {
        var _requests = App.DbContext.Requests
            .Include(r => r.User)
            .ToList();
        RequestDataGrid.ItemsSource = _requests;
    }
    
    private async void RequestDataGrid_DoubleTapped(object? sender, Avalonia.Input.TappedEventArgs e)
    {
        if (RequestDataGrid.SelectedItem is not Request selectedRequest)
        {
            return;
        }
            
        VariableData.selectedRequest = selectedRequest;

        var parent = this.VisualRoot as Window;
        if (parent != null)
        {
            var editWindow = new CreateAndChangeRequest();
            await editWindow.ShowDialog(parent);
            LoadRequests();
        }
    }
}
