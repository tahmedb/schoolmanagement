using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Microsoft.Extensions.DependencyInjection;
using SchoolManagement.Desktop.Services;
using SchoolManagement.Desktop.ViewModels;
using SchoolManagement.Desktop.Views;
using SchoolManagement.Domain.Services.Interfaces;

namespace SchoolManagement.Desktop.Views;

public partial class LoginView : UserControl
{
    private string _username = string.Empty;

    public LoginView()
    {
        InitializeComponent();
    }

    private void LoginView_Loaded(object sender, RoutedEventArgs e)
    {
        UsernameBox.Focus();
        Keyboard.Focus(UsernameBox);
    }

    private void UsernameBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        _username = UsernameBox.Text;
        ErrorText.Text = string.Empty;
    }

    private void UsernameBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            PasswordBox.Focus();
        }
    }

    private void PasswordBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            PerformLogin();
        }
    }

    private async void SignInButton_Click(object sender, RoutedEventArgs e)
    {
        PerformLogin();
    }

    private async void PerformLogin()
    {
        var password = PasswordBox.Password;
        if (string.IsNullOrWhiteSpace(_username) || string.IsNullOrWhiteSpace(password))
        {
            ErrorText.Text = "Please enter username and password.";
            return;
        }

        var authService = App.ServiceProvider.GetRequiredService<IAuthService>();
        var sessionService = App.ServiceProvider.GetRequiredService<ISessionService>();

        SignInButton.IsEnabled = false;
        SignInButton.Content = "Signing in...";
        ErrorText.Text = string.Empty;

        try
        {
            var user = await authService.LoginAsync(_username, password);
            if (user == null)
            {
                ErrorText.Text = "Invalid username or password.";
                return;
            }

            sessionService.Login(user);
            var mainWindow = App.ServiceProvider.GetRequiredService<MainWindow>();
            Application.Current.MainWindow = mainWindow;
            mainWindow.Show();
            Window.GetWindow(this)?.Close();
        }
        catch (System.Exception ex)
        {
            ErrorText.Text = $"Login failed: {ex.Message}";
        }
        finally
        {
            SignInButton.IsEnabled = true;
            SignInButton.Content = "Sign In";
        }
    }
}
