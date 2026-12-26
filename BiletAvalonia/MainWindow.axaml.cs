using System;
using System.Threading.Tasks;
using Avalonia.Controls;
using BiletAvalonia.models;
using MsBox.Avalonia;

namespace BiletAvalonia;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }
    ApiClient apiClient = new ApiClient();
    private async void loginBtn_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        try
        {
            var user = await apiClient.GetByLogin(loginTb.Text, passwordTb.Text);
            if (user == null)
            {
                var box = MessageBoxManager.GetMessageBoxStandard("Ошибка", "Пользователь не найден", MsBox.Avalonia.Enums.ButtonEnum.Ok);
                await box.ShowAsync();
                return;
            }
            UserWindow userWindow = new UserWindow(user.role);
            userWindow.Show();
            this.Close();
        }
        catch (Exception ex)
        {
            var box = MessageBoxManager.GetMessageBoxStandard("Ошибка", ex.ToString(), MsBox.Avalonia.Enums.ButtonEnum.Ok);
            await box.ShowAsync();
        }
    }
}