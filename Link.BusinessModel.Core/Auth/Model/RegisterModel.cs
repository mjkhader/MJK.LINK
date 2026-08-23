using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Link.BusinessModel.Core.Auth.Model
{
    public class RegisterModel

    {
        [Required, StringLength(100)]
        public string FirstName { get; set; }
        [Required, StringLength(100)]
        public string LastName { get; set; }
        [Required, StringLength(50)]
        public string UserName { get; set; }
        [Required, StringLength(128)]
        public string Email { get; set; }
        [Required, StringLength(256)]
        public string Password { get; set; }
        // Role to assign (e.g. "User", "Nutritionist", "Restaurant", "Driver")
        [StringLength(50)]
        public string? Role { get; set; }

        // Optional profile fields depending on role
        public string? Phone { get; set; }
        public string? RestaurantName { get; set; }
        public string? VehicleType { get; set; }

    }
}
