using System;

namespace APSRA.API.Models.Auth
{
    public class AuthRequest
    {
        public string Username { get; set; }
        public string Password { get; set; }
    }

    public class TokenResult
    {
        public string Token { get; set; }
        public DateTime Expiry { get; set; }
        public string Username { get; set; }
        public string FullName { get; set; }
        public Guid? CompanyId { get; set; }
    }
}
