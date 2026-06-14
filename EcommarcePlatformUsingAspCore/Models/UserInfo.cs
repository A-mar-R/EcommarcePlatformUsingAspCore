using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EcommarcePlatformUsingAspCore.Models;

public partial class UserInfo
{
    public int UserId { get; set; }

    [Required(ErrorMessage = "Enter  First Name Correct")]
    [StringLength(15,
    MinimumLength = 2,
    ErrorMessage = "First Name must be between 2 and 15 characters.")]
    public string FirstName { get; set; } = null!;

    [Required(ErrorMessage = "Enter  Last Name Correct")]
    [StringLength(15,
    MinimumLength = 2,
    ErrorMessage = "Last Name must be between 2 and 15 characters.")]
    public string LastName { get; set; } = null!;

    [Required(ErrorMessage = "Enter  Registered  User Email Id")]
    public string Email { get; set; } = null!;

    [Required(ErrorMessage = "Enter  Phone Number Correct")]
    [RegularExpression(@"^[0-9]{10}$", ErrorMessage = "Please enter a valid 10-digit phone number.")]
    public string Phone { get; set; } = null!;

    [Required(ErrorMessage = "Enter Correct Password")]
    [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$", ErrorMessage = "Min 8 characters, 1 upper, 1 lower, 1 number, 1 special")]
    public string Password { get; set; } = null!;

    [Required(ErrorMessage = "Please Enter Valid Date of Birth")]
    [DataType(DataType.Date)]
    public DateOnly? Dob { get; set; }

    [NotMapped]
    [Required]
    [Compare("Password", ErrorMessage = "Passwords do not match.")]
    public string ConfirmPassword { get; set; } = null!;

  
}
