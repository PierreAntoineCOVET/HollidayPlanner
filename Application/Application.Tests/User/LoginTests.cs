using Application.Users.Login;
using Application.Users.Register;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Tests.User
{
    public class LoginTests
    {
        [Theory]
        [InlineData(null, null, 2, $"{LoginQueryValidator.MissingEmail};{LoginQueryValidator.MissingPassword}")]
        [InlineData("", "", 3, $"{LoginQueryValidator.MissingEmail};{LoginQueryValidator.InvalidEmail};{LoginQueryValidator.MissingPassword}")]
        [InlineData("email@plop.com", null, 1, LoginQueryValidator.MissingPassword)]
        [InlineData(null, "pass", 1, LoginQueryValidator.MissingEmail)]
        [InlineData("email", "pass", 1, LoginQueryValidator.InvalidEmail)]
        public async Task Validation_ShouldReturnError(string? email, string? password, int errorCount, string errorMessage)
        {
            var loginQuery = new LoginQuery(email, password);
            var validator = new LoginQueryValidator();

            var result = await validator.ValidateAsync(loginQuery);

            Assert.NotEmpty(result.Errors);
            Assert.Equal(errorCount, result.Errors.Count);
            Assert.Equal(errorMessage, string.Join(';', result.Errors.Select(e => e.ErrorMessage)));

        }

        [Fact]
        public async Task Validation_ShouldPass()
        {
            var loginQuery = new LoginQuery("email@lol.com", "Qwerty@123");
            var validator = new LoginQueryValidator();

            var result = await validator.ValidateAsync(loginQuery);

            Assert.Empty(result.Errors);
        }
    }
}
