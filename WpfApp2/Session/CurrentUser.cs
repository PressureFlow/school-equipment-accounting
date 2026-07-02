namespace WpfApp2.Session
{
    public static class CurrentUser
    {
        public static int UserID { get; set; }
        public static string FullName { get; set; }
        public static int RoleID { get; set; }
        public static string RoleName { get; set; }

        public static bool IsLoggedIn
        {
            get { return UserID > 0; }
        }
    }
}
