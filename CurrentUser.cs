namespace dnevnik
{
    public class CurrentUser
    {
        public int Id { get; set; }
        public string Имя { get; set; } = string.Empty;
        public string Фамилия { get; set; } = string.Empty;
        public string Отчество { get; set; } = string.Empty;
        public string Логин { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Телефон { get; set; } = string.Empty;
        public int RoleId { get; set; }
        public string Роль { get; set; } = string.Empty;
        public int? ClassId { get; set; }
        public string Класс { get; set; } = string.Empty;
        public bool Активен { get; set; }

        public string ПолноеИмя => $"{Фамилия} {Имя} {Отчество}".Trim();
        public string КраткоеИмя => $"{Имя} {Фамилия}";
    }
}
