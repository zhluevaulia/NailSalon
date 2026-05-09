namespace NailSalon
{
    public class Пользователь
    {
        public int ID { get; set; }
        public string Логин { get; set; }
        public string Пароль { get; set; }
        public string Роль { get; set; }
        public int? СвязанныйID { get; set; }
    }
}