using Avalonia.Controls;
using Avalonia.Interactivity;
using System.Linq;
using ExamApp.Models;

namespace ExamApp;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void LoginButtonClick(object? sender, RoutedEventArgs e)
    {
        if (string.IsNullOrEmpty(LoginBox.Text) || string.IsNullOrEmpty(PasswordBox.Text))
        {
            return;
        }
        
        var user = App.DbContext.Users.FirstOrDefault(u => u.Login == LoginBox.Text && u.Password == PasswordBox.Text);
        
        if (user == null)
        {
            return;
        }
        
        if (user.RoleId == 1)
        {
            var admingPage = new Pages.AdminPage();
            VariableData.CurrentUser = user;
            admingPage.Show();
        }
            
        else if (user.RoleId == 2)
        {
            var clientPage = new Pages.ClientPage();
            VariableData.CurrentUser = user;
            clientPage.Show();
        }
        else if (user.RoleId == 3)
        {
            var operatorPage= new Pages.OperatorPage();
            VariableData.CurrentUser = user;
            operatorPage.Show();
        }
    }
}
