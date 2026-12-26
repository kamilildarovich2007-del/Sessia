using System.ComponentModel.DataAnnotations;

namespace BiletApi.models;
public class Patient
{
    [Required]
    public int id {get;set;}
    [Required]
    public string name {get;set;}
    [Required]
    public string surname {get;set;}
    [Required]
    public string middlename {get;set;}
    [Required]
    [Phone]
    public string phone {get;set;}
    [Required]
    public string address {get;set;}
    [Required]
    public decimal sumPay {get;set;}
}