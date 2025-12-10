using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Configuration
{
    public class JwtOption
    {
        public const string Key = "Jwt";

        public string? Issuer { get; set; }
        public string? Audience { get; set; }
        public int ExpirationInMin { get; set; }
        public string SecurityKey { get; set; } = string.Empty;
    }
}
