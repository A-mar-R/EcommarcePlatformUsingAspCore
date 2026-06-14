using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EcommarcePlatformUsingAspCore.Models;

public partial class SellerInfo
{
    public int SellerId { get; set; }

    [Required(ErrorMessage = "Enter Seller First Name")]
    public string SellerFirstName { get; set; } = null!;

    [Required(ErrorMessage = "Enter Seller Last Name")]
    public string SellerLastName { get; set; } = null!;

    [Required(ErrorMessage = "Enter Seller Email Address")]
    public string SellerEmail { get; set; } = null!;

    [Required(ErrorMessage = "Enter  Phone Number Correct")]
    [RegularExpression(@"^[0-9]{10}$", ErrorMessage = "Please enter a valid 10-digit phone number.")]
    public string SellerPhone { get; set; } = null!;

    [Required(ErrorMessage ="Enter Correct Seller Password")]
    [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$", ErrorMessage = "Min 8 characters, 1 upper, 1 lower, 1 number, 1 special")]
    public string SellerPassword { get; set; } = null!;

    [Required(ErrorMessage = "Please Enter Valid Date of Birth")]
    [DataType(DataType.Date)]
    public DateOnly? Dob { get; set; }

    [NotMapped]
    [Required]
    [Compare("SellerPassword", ErrorMessage = "Passwords do not match.")]
    public string ConfirmPassword { get; set; } = null!;
}
