using System.ComponentModel.DataAnnotations;

namespace MyMvcApp.Models;

public class Person
{
    [Required(ErrorMessage = "First Name is required")]
    public string FirstName { get; set; }

    [Required(ErrorMessage = "Last Name is required")]
    public string LastName { get; set; }
}