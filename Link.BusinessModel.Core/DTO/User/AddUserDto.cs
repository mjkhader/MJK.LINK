using System;
using System.Collections.Generic;
using System.Text;

namespace Link.BusinessModel.Core.DTO.User
{
    public class AddUserDto
    {

        public string AspNetUserId { get; set; } = null!;

        public string FirstName { get; set; }
        public string? MidName { get; set; }
        public string LastName { get; set; }
        public decimal? Height { get; set; }
        public decimal? Weight { get; set; }
        public string? Goal { get; set; }
        public string UserName { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
    }
}
