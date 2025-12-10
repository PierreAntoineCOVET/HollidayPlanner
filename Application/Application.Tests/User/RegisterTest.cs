using Application.User.Login;
using Application.User.Register;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Tests.User
{
    public class RegisterTest
    {
        [Theory]
        [InlineData(null, null, null, 3, $"{RegisterCommandValidator.MissingUserName};{RegisterCommandValidator.MissingEmail};{RegisterCommandValidator.MissingPassword}")]
        [InlineData("", "", "", 3, $"{RegisterCommandValidator.MissingUserName};{RegisterCommandValidator.MissingEmail};{RegisterCommandValidator.MissingPassword}")]
        [InlineData("ok", "inv", "Hello123$", 1, RegisterCommandValidator.InvalidEmail)]
        [InlineData("ok", "email@lol.com", "helloooo", 1, $"{RegisterCommandValidator.MissingDigit};{RegisterCommandValidator.MissingUpperCase};{RegisterCommandValidator.MissingNonAlpha}")]
        [InlineData("ok", "email@lol.com", "HH$8", 1, $"{RegisterCommandValidator.MissingLowerCase};{RegisterCommandValidator.MissingMinLength};{RegisterCommandValidator.MissingUnique}")]
        public async Task Validation_ShouldReturnError(string? username, string? email, string? password, int errorCount, string errorMessage)
        {
            var loginQuery = new RegisterCommand(username, email, password);
            var validator = new RegisterCommandValidator();

            var result = await validator.ValidateAsync(loginQuery);

            Assert.NotEmpty(result.Errors);
            Assert.True(result.Errors.Count >= errorCount);
            
            var foundErrors = result.Errors.Select(e => e.ErrorMessage);
            var expectedErrors = errorMessage.Split(';');

            foreach (var expectedError in expectedErrors)
            {
                Assert.Contains(expectedError, foundErrors);
            }
        }

        [Fact]
        public async Task Validation_ShouldPass()
        {
            var loginQuery = new RegisterCommand("UserName", "email@lol.com", "Qwerty@123");
            var validator = new RegisterCommandValidator();

            var result = await validator.ValidateAsync(loginQuery);

            Assert.Empty(result.Errors);
        }
    }
}
