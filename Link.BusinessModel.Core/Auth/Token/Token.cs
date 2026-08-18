using System;
using System.Collections.Generic;
using System.Text;

namespace Link.BusinessModel.Auth.Token
{
    public class TokenResponse
    {
        public string? AccessToken { get; set; }
        public string? RefreshToken { get; set; }
        public DateTime Expires { get; set; }
    }
    public class GenerateTokenRequest
    {
        public string? Id { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Email { get; set; }

        public List<string> Permissions { get; set; } = [];
        public List<string> Roles { get; set; } = [];
    }
    public class RefreshTokenRequest
    {
        public string? RefreshToken { get; set; }
    }

    public class TokenRequestModel
    {
        public string? Email { get; set; }
        public string Password { get; set; }

    }
}
