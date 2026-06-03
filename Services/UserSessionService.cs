namespace EventEase.Services
{
    public class UserSessionService
    {
        public string UserName { get; set; } = "";

        public string UserEmail { get; set; } = "";

        public int RegisteredEventId { get; set; }

        public bool IsRegistered =>
            !string.IsNullOrWhiteSpace(UserName);
    }
}