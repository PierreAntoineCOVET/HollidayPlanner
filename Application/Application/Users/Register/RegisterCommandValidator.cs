using FluentValidation;
using FluentValidation.Validators;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace Application.Users.Register
{
    public class RegisterCommandValidator : CommonUserValidation<RegisterCommand>
    {
        public const string MissingUserName = "Username is mandatory";
        public const string MissingEmail = "Email is mandatory";
        public const string InvalidEmail = "Email must be valid";
        public const string MissingPassword = "Password is mandatory";
        public const string MissingDigit = "Password must have one digit";
        public const string MissingLowerCase = "Password must have one lower case";
        public const string MissingUpperCase = "Password must have one upper case";
        public const string MissingNonAlpha = "Password must have one non alpha char";
        public const string MissingMinLength = "Password must be at least 8 char long";
        public const string MissingUnique = "Password must have at least 4 different char";

        private static Regex HasOneDigitRegex = new Regex(@"\d+", RegexOptions.Compiled);
        private static Regex HasLowerCaseRegex = new Regex(@"[a-z]", RegexOptions.Compiled);
        private static Regex HasUpperCaseRegex = new Regex(@"[A-Z]", RegexOptions.Compiled);
        private static Regex HasNonAlpha = new Regex(@"[^a-zA-Z]", RegexOptions.Compiled);

        public RegisterCommandValidator()
        {
            RuleFor(query => query.UserName)
                .NotEmpty().WithMessage(MissingUserName);

            RuleFor(query => query.Email)
                .NotEmpty().WithMessage(MissingEmail)
                .Matches(EmailValidation).WithMessage(InvalidEmail);

            RuleFor(query => query.Password)
                .NotEmpty().WithMessage(MissingPassword)
                .Matches(HasOneDigitRegex).WithMessage(MissingDigit)
                .Matches(HasLowerCaseRegex).WithMessage(MissingLowerCase)
                .Matches(HasUpperCaseRegex).WithMessage(MissingUpperCase)
                .Matches(HasNonAlpha).WithMessage(MissingNonAlpha)
                .MinimumLength(8).WithMessage(MissingMinLength)
                .Must(value => value != null && value.Distinct().Count() > 4).WithMessage(MissingUnique);
        }
    }
}
