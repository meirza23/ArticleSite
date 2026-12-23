namespace YoutubeBlog.Web.Consts
{
    public static class RoleConsts
    {
        public const string Admin = "Admin";
        public const string Moderator = "Moderator";
        public const string User = "User";
        public const string AdminOrModerator = Admin + "," + Moderator;
        public const string AllRoles = Admin + "," + Moderator + "," + User;
    }
}
