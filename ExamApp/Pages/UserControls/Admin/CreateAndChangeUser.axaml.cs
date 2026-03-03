using Avalonia.Controls;
using Avalonia.Interactivity;
using ExamApp.Data;
using ExamApp.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace ExamApp.Pages.UserControls.Admin;

public partial class CreateAndChangeUser : Window
{
    private User? _user;

    public CreateAndChangeUser()
    {
        InitializeComponent();
        
        var roles = App.DbContext.Roles.ToList();
        RoleComboBox.ItemsSource = roles;
        
        _user = VariableData.selectedUser;
        if (_user != null)
        {
            TxtUserID.Text = _user.UserId.ToString();
            TxtLogin.Text = _user.Login;
            TxtPassword.Text = _user.Password;
            TxtUserName.Text = _user.UserName;
            RoleComboBox.SelectedItem = roles.FirstOrDefault(r => r.RoleId == _user.RoleId);
        }
        else
        {
            TxtUserID.Text = "";
        }
    }

    private void SaveButton_Click(object? sender, RoutedEventArgs e)
    {
        if (_user == null)
        {
            _user = new User
            {
                Login = TxtLogin.Text,
                Password = TxtPassword.Text,
                UserName = TxtUserName.Text,
                RoleId = (RoleComboBox.SelectedItem as Role)?.RoleId ?? 1
            };
            App.DbContext.Users.Add(_user);
        }
        else
        {
            _user.Login = TxtLogin.Text;
            _user.Password = TxtPassword.Text;
            _user.UserName = TxtUserName.Text;
            _user.RoleId = (RoleComboBox.SelectedItem as Role)?.RoleId ?? _user.RoleId;
        }

        App.DbContext.SaveChanges();
        Close();
    }

    private void DeleteButton_Click(object? sender, RoutedEventArgs e)
    {
        if (_user != null)
        {
            App.DbContext.Users.Remove(_user);
            App.DbContext.SaveChanges();
            Close();
        }
    }
}