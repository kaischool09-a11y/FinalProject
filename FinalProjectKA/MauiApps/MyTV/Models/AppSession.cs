namespace Models
{
    public static class AppSession
    {
        public static User? CurrentUser { get; set; }

        public static bool IsLoggedIn
        {
            get
            {
                return CurrentUser != null;
            }
        }

        public static string CurrentRole
        {
            get
            {
                if (CurrentUser == null)
                    return "Guest";

                return CurrentUser.Role;
            }
        }
    }
}