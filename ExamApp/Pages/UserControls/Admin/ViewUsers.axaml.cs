using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using ExamApp.Data;
using System.Collections.Generic;
using System.Linq;
using ExamApp.Models;
using Microsoft.EntityFrameworkCore;

namespace ExamApp.Pages.UserControls.Admin;

public partial class ViewUsers : UserControl
{
    public ViewUsers()
    {
        InitializeComponent();
        LoadData();
    }

    private void LoadData()
    {
        var _users = App.DbContext.Users
            .Include(u => u.Role)
            .ToList();
        ClientDataGrid.ItemsSource = _users;
    }

    private async void ClientDataGrid_DoubleTapped(object? sender, Avalonia.Input.TappedEventArgs e)
        {
            if (ClientDataGrid.SelectedItem is not User selectedUser)
            {
                return;
            }
            
            VariableData.selectedUser = selectedUser;

            var parent = this.VisualRoot as Window;
            if (parent != null)
            {
                var editWindow = new CreateAndChangeUser();
                await editWindow.ShowDialog(parent);
                LoadData();
            }
        }
    }
