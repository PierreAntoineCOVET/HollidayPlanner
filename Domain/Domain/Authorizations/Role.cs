using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Authorizations
{
    public static class Role
    {
        public static IEnumerable<string> PossibleRoles = [Administrator, HolidayAdministrator, User];

        public const string Administrator = "Administrator";
        public const string HolidayAdministrator = "HolidayAdministrator";
        public const string User = "User";
    }
}
