using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;

namespace Assignment.Areas.Identity.Data;

// Add profile data for application users by adding properties to the ApplicationUser class
public class ApplicationUser : IdentityUser
{
    [PersonalData]
    [Column(TypeName = "nvarchar(100)")]
    public string FirstName { get; set; }

    [PersonalData]
    [Column(TypeName = "nvarchar(100)")]
    public string LastName { get; set; }

    public bool AccountDisableStatus { get; set; }

    public DateTime CreationDate { get; set; } = DateTime.UtcNow;

}

public class AdminLogin
{
    public int Id { get; set; }

    [Required]
    [Column(TypeName = "nvarchar(100)")]
    [EmailAddress]
    public string Admin_Email { get; set; }

    [Required]
    [Column(TypeName = "nvarchar(100)")]
    [DataType(DataType.Password)]
    public string Admin_Password { get; set; }
}




