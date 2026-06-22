using Application.Holiday.Create;

namespace Application.Tests.Holiday
{
    public class CreateTests
    {
        private static readonly Guid NewGuid = Guid.NewGuid();

        [Theory]
        [InlineData(null, 2, 1, true, CreateHolidayCommandValidator.MissingName)]
        [InlineData("name", null, 1, true, CreateHolidayCommandValidator.MissingNbParticipant)]
        [InlineData("name", 2, null, true, $"{CreateHolidayCommandValidator.MissingStartDate};{CreateHolidayCommandValidator.MissingEndDate}")]
        [InlineData("name", 2, 1, false, CreateHolidayCommandValidator.MissingCreatorId)]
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

            var createHolidayCommand = new CreateHolidayCommand(name, nbOfParticipant, startDate, endDate, creatorId);
            var validator = new CreateHolidayCommandValidator();

            var result = await validator.ValidateAsync(createHolidayCommand);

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

            var createHolidayCommand = new CreateHolidayCommand("name", nbOfParticipant, startDate, endDate, NewGuid);
            var validator = new CreateHolidayCommandValidator();

            var result = await validator.ValidateAsync(createHolidayCommand);

            Assert.NotEmpty(result.Errors);
            Assert.Equal(CreateHolidayCommandValidator.InvalidNbParticipant, string.Join(',', result.Errors));
        }

        [Fact]
        public async Task Validation_InvalidStartDateNotFutur_ShouldReturnError()
        {
            var startDate = DateTimeOffset.Now;
            var endDate = startDate.AddMonths(1);

            var createHolidayCommand = new CreateHolidayCommand("name", 3, startDate, endDate, NewGuid);
            var validator = new CreateHolidayCommandValidator();

            var result = await validator.ValidateAsync(createHolidayCommand);

            Assert.NotEmpty(result.Errors);
            Assert.Equal(CreateHolidayCommandValidator.InvalidStartDate, string.Join(',', result.Errors));
        }

        [Fact]
        public async Task Validation_InvalidEndDateBeforeStart_ShouldReturnError()
        {
            var startDate = DateTimeOffset.Now.AddDays(1);
            var endDate = startDate.AddMonths(-1);

            var createHolidayCommand = new CreateHolidayCommand("name", 3, startDate, endDate, NewGuid);
            var validator = new CreateHolidayCommandValidator();

            var result = await validator.ValidateAsync(createHolidayCommand);

            Assert.NotEmpty(result.Errors);
            Assert.Equal(CreateHolidayCommandValidator.InvalidEndDate, string.Join(',', result.Errors));
        }
    }
}
