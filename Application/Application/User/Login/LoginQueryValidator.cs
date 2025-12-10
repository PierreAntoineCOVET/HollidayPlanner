using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Application.User.Login
{
    public class LoginQueryValidator: CommonUserValidation<LoginQuery>
    {
        public const string MissingEmail = "Email is mandatory";
        public const string InvalidEmail = "Email must be valid";
        public const string MissingPassword = "Password is mandatory";

        public LoginQueryValidator()
        {
            RuleFor(query => query.Email)
                .NotEmpty().WithMessage(MissingEmail)
                .Matches(EmailValidation).WithMessage(InvalidEmail);

            RuleFor(query => query.Password)
                .NotEmpty().WithMessage(MissingPassword);
        }
    }
}
