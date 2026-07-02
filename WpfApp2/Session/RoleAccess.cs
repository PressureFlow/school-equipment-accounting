namespace WpfApp2.Session
{
    public static class RoleAccess
    {
        public static bool IsSystemAdministrator
        {
            get
            {
                string role = Normalize(CurrentUser.RoleName);
                return role.Contains("админ") ||
                       role.Contains("system") && role.Contains("admin");
            }
        }

        public static bool IsDirector
        {
            get
            {
                string role = Normalize(CurrentUser.RoleName);
                return role.Contains("директор") || role.Contains("director");
            }
        }

        public static bool IsTechnician
        {
            get
            {
                string role = Normalize(CurrentUser.RoleName);
                return role.Contains("техник") || role.Contains("technician");
            }
        }

        public static bool CanCreateRequests
        {
            get { return IsSystemAdministrator; }
        }

        public static bool CanManageRequests
        {
            get { return IsSystemAdministrator; }
        }

        public static bool CanProcessRequests
        {
            get { return IsTechnician; }
        }

        public static bool CanViewUsers
        {
            get { return IsSystemAdministrator || IsDirector; }
        }

        public static bool CanManageUsers
        {
            get { return IsSystemAdministrator; }
        }

        public static bool CanViewEquipment
        {
            get { return IsSystemAdministrator || IsDirector; }
        }

        public static bool CanManageEquipment
        {
            get { return IsSystemAdministrator; }
        }

        public static bool CanViewReports
        {
            get { return IsSystemAdministrator || IsTechnician || IsDirector; }
        }

        public static bool CanCreateReports
        {
            get { return IsTechnician; }
        }

        public static bool CanViewRequests
        {
            get { return IsSystemAdministrator || IsTechnician || IsDirector; }
        }

        private static string Normalize(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? string.Empty : value.ToLowerInvariant();
        }
    }
}
