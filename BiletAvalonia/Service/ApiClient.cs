using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;

namespace BiletAvalonia.models;
public class ApiClient()
{
    private const string BaseUrl = "http://localhost:5185/";
    private static readonly HttpClient httpClient = new() {BaseAddress = new Uri(BaseUrl)};
    private static JsonSerializerOptions options = new()
    {
        PropertyNameCaseInsensitive = true,
        Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };
    public async Task<List<User>?> GetUsersAsync()
    {
        var response = await httpClient.GetFromJsonAsync<List<User>>("api/User/GetAll", options);
        return response;
    }
    public async Task<User?> GetByLogin(string login, string password)
    {
        var response = await httpClient.GetFromJsonAsync<User>($"api/User/GetByLogin/{login}/{password}", options);
        return response;
    }
    public async Task CreateUser(User user)
    {
        var response = await httpClient.PostAsJsonAsync($"api/User/Create", user, options);
        response.EnsureSuccessStatusCode();
    }


    public async Task<List<Patient>?> GetPatientAsync()
    {
        var response = await httpClient.GetFromJsonAsync<List<Patient>>("api/Patient/GetAll", options);
        return response;
    }
    public async Task CreatePatient(Patient patient)
    {
        var response = await httpClient.PostAsJsonAsync($"api/Patient/Create", patient, options);
        response.EnsureSuccessStatusCode();
    }
    public async Task ChangePatient(Patient patient)
    {
        var response = await httpClient.PutAsJsonAsync($"api/Patient/Change", patient, options);
        response.EnsureSuccessStatusCode();
    }
}