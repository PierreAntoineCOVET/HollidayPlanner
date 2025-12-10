namespace Application.Configuration
{
    public class SeededUserOption
    {
        public const string Key = "SeededUsers";

        public string UserName { get; set; } = string.Empty;

        public string Password { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;
    }
}
