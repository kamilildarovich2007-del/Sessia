using System.ComponentModel.DataAnnotations;

namespace BiletAvalonia.models;
public class User
{
    [Required]
    public int id {get;set;}
    [Required]
    public string login {get;set;}
    [Required]
    public string password {get;set;}
    [Required]
    public string name {get;set;}
    [Required]
    public string surname {get;set;}
    public string? middlename {get;set;}
    [Required]
    public string role {get;set;}
}