using System.ComponentModel.DataAnnotations;

namespace _6_аптп.Models;

public class Student
{
    public int Id { get; set; }
    [Required, StringLength(80)] public string FirstName { get; set; } = "";
    [Required, StringLength(80)] public string LastName { get; set; } = "";
    [Required, StringLength(120)] public string Specialty { get; set; } = "";
    [EmailAddress, StringLength(160)] public string? Email { get; set; }
    public string? ProfileImagePath { get; set; }
}
