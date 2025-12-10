using Application.Holliday.Create;
using Application.User.Login;
using System;
using System.Collections.Generic;
using System.Text;
using Xunit.Sdk;

namespace Application.Tests.Holliday
{
    public class CreateTests
    {
        private static readonly Guid NewGuid = Guid.NewGuid();

        [Theory]
        [InlineData(null, 2, 1, true, CreateHollidayCommandValidator.MissingName)]
        [InlineData("name", null, 1, true, CreateHollidayCommandValidator.MissingNbParticipant)]
        [InlineData("name", 2, null, true, $"{CreateHollidayCommandValidator.MissingStartDate};{CreateHollidayCommandValidator.MissingEndDate}")]
        [InlineData("name", 2, 1, false, CreateHollidayCommandValidator.MissingCreatorId)]
        public async Task Validation_ShouldReturnError(string? name, int? nbOfParticipant, int? dateTimeOffsetMonth, bool addCreator, string errorMessage)
        {
            var startDate = dateTimeOffsetMonth.HasValue 
                ? (DateTimeOffset?) DateTimeOffset.Now.AddDays(1)
                : null;
            var endDate = dateTimeOffsetMonth.HasValue
                ? (DateTimeOffset?) startDate!.Value.AddMonths(dateTimeOffsetMonth.Value)
                : null;
            var creatorId = addCreator
                ? (Guid?)NewGuid
                : null;

            var createHollidayCommand = new CreateHollidayCommand(name, nbOfParticipant, startDate, endDate, creatorId);
            var validator = new CreateHollidayCommandValidator();

            var result = await validator.ValidateAsync(createHollidayCommand);

            Assert.NotEmpty(result.Errors);
            var expectedErrors = errorMessage.Split(';');
            var foundErrors = result.Errors.Select(e => e.ErrorMessage);

            foreach (var expectedError in expectedErrors)
            {
                Assert.Contains(expectedError, foundErrors);
            }
        }

        [Theory]
        [InlineData(1)]
        [InlineData(101)]
        public async Task Validation_InvalidParticipants_ShouldReturnError(int? nbOfParticipant)
        {
            var startDate = DateTimeOffset.Now.AddDays(1);
            var endDate = startDate.AddMonths(1);

            var createHollidayCommand = new CreateHollidayCommand("name", nbOfParticipant, startDate, endDate, NewGuid);
            var validator = new CreateHollidayCommandValidator();

            var result = await validator.ValidateAsync(createHollidayCommand);

            Assert.NotEmpty(result.Errors);
            Assert.Equal(CreateHollidayCommandValidator.InvalidNbParticipant, string.Join(',', result.Errors));
        }

        [Fact]
        public async Task Validation_InvalidStartDateNotFutur_ShouldReturnError()
        {
            var startDate = DateTimeOffset.Now;
            var endDate = startDate.AddMonths(1);

            var createHollidayCommand = new CreateHollidayCommand("name", 3, startDate, endDate, NewGuid);
            var validator = new CreateHollidayCommandValidator();

            var result = await validator.ValidateAsync(createHollidayCommand);

            Assert.NotEmpty(result.Errors);
            Assert.Equal(CreateHollidayCommandValidator.InvalidStartDate, string.Join(',', result.Errors));
        }

        [Fact]
        public async Task Validation_InvalidEndDateBeforeStart_ShouldReturnError()
        {
            var startDate = DateTimeOffset.Now.AddDays(1);
            var endDate = startDate.AddMonths(-1);

            var createHollidayCommand = new CreateHollidayCommand("name", 3, startDate, endDate, NewGuid);
            var validator = new CreateHollidayCommandValidator();

            var result = await validator.ValidateAsync(createHollidayCommand);

            Assert.NotEmpty(result.Errors);
            Assert.Equal(CreateHollidayCommandValidator.InvalidEndDate, string.Join(',', result.Errors));
        }
    }
}
