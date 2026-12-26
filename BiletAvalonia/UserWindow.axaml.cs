using System;
using System.Linq;
using System.Reflection.Metadata;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using BiletAvalonia.models;
using MsBox.Avalonia;

namespace BiletAvalonia;

public partial class UserWindow : Window
{
    public string? role { get; set; }
    public UserWindow(string Role)
    {
        InitializeComponent();
        role = Role;
        this.Loaded += onLoaded;
        changePatBtn.IsEnabled = false;
        if (Role == "DOCTOR")
        {
            doctorItem.IsVisible = false;
            sumPayNum.IsVisible = false;
            middlenamePatTB.IsVisible = false;
            namePatTB.IsVisible = false;
            surnamePatTB.IsVisible = false;
            phoneTB.IsVisible = false;
            addressTB.IsVisible = false;
            addPatBtn.IsVisible = false;
            changePatBtn.IsVisible = false;
        }
    }
    public UserWindow()
    {
        InitializeComponent();
    }
    ApiClient apiClient = new ApiClient();
    private async void onLoaded(object? sender, RoutedEventArgs e)
    {
        try
        {
            await LoadUser();
            await LoadPatient();
        }
        catch (Exception ex)
        {
            var box = MessageBoxManager.GetMessageBoxStandard("Ошибка", ex.ToString(), MsBox.Avalonia.Enums.ButtonEnum.Ok);
            await box.ShowAsync();
        }
    }
    private async Task LoadUser()
    {
        try
        {
            var list = await apiClient.GetUsersAsync();
            var list_doctor = list.Where(u => u.role == "DOCTOR");
            doctorLV.ItemsSource = list_doctor;
        }
        catch (Exception ex)
        {
            var box = MessageBoxManager.GetMessageBoxStandard("Ошибка", ex.ToString(), MsBox.Avalonia.Enums.ButtonEnum.Ok);
            await box.ShowAsync();
        }
    }
    private async Task LoadPatient()
    {
        try
        {
            var list = await apiClient.GetPatientAsync();
            patietnsLV.ItemsSource = list;
        }
        catch (Exception ex)
        {
            var box = MessageBoxManager.GetMessageBoxStandard("Ошибка", ex.ToString(), MsBox.Avalonia.Enums.ButtonEnum.Ok);
            await box.ShowAsync();
        }
    }
    private async void changePatBtn_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (patietnsLV.SelectedItem != null)
        {
            try
            {
                var patient = patietnsLV.SelectedItem as Patient;
                patient.sumPay = sumPayNum.Value.Value;
                await apiClient.ChangePatient(patient);
                await LoadPatient();
                patietnsLV.SelectedItem = null;
                sumPayNum.Value = null;
            }
            catch (Exception ex)
            {
                var box = MessageBoxManager.GetMessageBoxStandard("Ошибка", ex.ToString(), MsBox.Avalonia.Enums.ButtonEnum.Ok);
                await box.ShowAsync();
            }
        }
    }

    private async void addPatBtn_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        try
        {
            var patient = new Patient { id = 0, address = addressTB.Text, middlename = middlenamePatTB.Text, name = namePatTB.Text, phone = phoneTB.Text, sumPay = sumPayNum.Value.Value, surname = surnamePatTB.Text };
            await apiClient.CreatePatient(patient);
            await LoadPatient();
            addressTB.Clear();
            middlenamePatTB.Clear();
            namePatTB.Clear();
            phoneTB.Clear();
            surnamePatTB.Clear();
            sumPayNum.Value = null;
        }
        catch (Exception ex)
        {
            var box = MessageBoxManager.GetMessageBoxStandard("Ошибка", ex.ToString(), MsBox.Avalonia.Enums.ButtonEnum.Ok);
            await box.ShowAsync();
        }
    }

    private async void addBtn_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        try
        {
            var user = new User { login = loginTB.Text, middlename = middlenameTB.Text, name = nameTB.Text, password = passwordTB.Text, role = "DOCTOR", surname = surnameTB.Text, id = 0 };
            await apiClient.CreateUser(user);
            await LoadUser();
            loginTB.Clear();
            middlenameTB.Clear();
            nameTB.Clear();
            passwordTB.Clear();
            surnameTB.Clear();
        }
        catch (Exception ex)
        {
            var box = MessageBoxManager.GetMessageBoxStandard("Ошибка", ex.ToString(), MsBox.Avalonia.Enums.ButtonEnum.Ok);
            await box.ShowAsync();
        }
    }

    private async void patietnsLV_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (role == "DOCTOR")
        {
            if (patietnsLV.SelectedItem != null)
            {
                var patient = patietnsLV.SelectedItem as Patient;
                var box = MessageBoxManager.GetMessageBoxStandard("Данные", $"ФИО: {patient.surname} {patient.name} {patient.middlename} /nАдрес: {patient.address} /nТелефон: {patient.phone} /nЗадолженность: {patient.sumPay}", MsBox.Avalonia.Enums.ButtonEnum.Ok);
                await box.ShowAsync();
                return;
            }
        }
        if (patietnsLV.SelectedItem != null)
        {
        middlenamePatTB.IsVisible = false;
        namePatTB.IsVisible = false;
        surnamePatTB.IsVisible = false;
        phoneTB.IsVisible = false;
        addressTB.IsVisible = false;
        addPatBtn.IsVisible = false;
        changePatBtn.IsEnabled = true;
        }
        else
        {
        middlenamePatTB.IsVisible = true;
        namePatTB.IsVisible = true;
        surnamePatTB.IsVisible = true;
        phoneTB.IsVisible = true;
        addressTB.IsVisible = true;
        addPatBtn.IsVisible = true;
        changePatBtn.IsEnabled = false;
        }
    }
}