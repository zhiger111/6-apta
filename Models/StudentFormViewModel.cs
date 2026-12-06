using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace _6_аптп.Models;

public class StudentFormViewModel
{
    public int Id { get; set; }
    [Required, StringLength(80)] public string FirstName { get; set; } = "";
    [Required, StringLength(80)] public string LastName { get; set; } = "";
    [Required, StringLength(120)] public string Specialty { get; set; } = "";
    [EmailAddress, StringLength(160)] public string? Email { get; set; }
    public string? ProfileImagePath { get; set; }
    public IFormFile? Photo { get; set; }
}
