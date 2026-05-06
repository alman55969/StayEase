namespace StayEase.Helpers
{
    public static class SessionManager
    {
        public static int UserId { get; set; }
        public static string UserName { get; set; }
        public static string Role { get; set; }

        public static void Clear()
        {
            UserId = 0;
            UserName = string.Empty;
            Role = string.Empty;
        }
    }
}