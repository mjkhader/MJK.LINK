using System;
using System.Collections.Generic;
using System.Text;

namespace Link.BusinessModel.Core.Auth.Model
{
    public class AuthModel
    {
        public string Message { get; set; }
        public bool IsAuthenticated { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public List<string> Roles { get; set; }
        public string Token { get; set; }
        public DateTime ExpiresOn { get; set; }
        // Profile ids (nullable depending on role)
        public int? UserId { get; set; }
        public int? NutritionistId { get; set; }
        public int? RestaurantId { get; set; }
        public int? DriverId { get; set; }
    }
}
