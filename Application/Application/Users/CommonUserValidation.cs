using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace Application.Users
{
    public class CommonUserValidation<T> : AbstractValidator<T>
    {
        protected static Regex EmailValidation = new Regex(@"^[\w-\.]+@([\w-]+\.)+[\w-]{2,4}$", RegexOptions.Compiled);
    }
}
