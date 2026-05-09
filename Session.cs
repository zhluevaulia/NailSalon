namespace NailSalon
{
    public static class Session
    {
        public static Пользователь CurrentUser { get; set; }

        public static bool IsAuthenticated => CurrentUser != null;
        public static bool IsAdmin => CurrentUser != null && CurrentUser.Роль == "Администратор";
        public static bool IsMaster => CurrentUser != null && CurrentUser.Роль == "Мастер";

        public static void Logout()
        {
            CurrentUser = null;
        }
    }
}