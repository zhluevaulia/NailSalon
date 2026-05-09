using System;

namespace NailSalon
{
    public class клиенты
    {
        public int ID { get; set; }
        public string ФИО { get; set; }
        public string телефон { get; set; }
        public DateTime? ДатаРождения { get; set; }
        public string Email { get; set; }
        public string Адрес { get; set; }
        public DateTime? ДатаПервойЗаписи { get; set; }
        public int КоличествоПосещений { get; set; }
        public decimal Скидка { get; set; }
        public string Комментарии { get; set; }

        public клиенты() { }

        public клиенты(string фио, string телефон)
        {
            this.ФИО = фио;
            this.телефон = телефон;
            this.ДатаПервойЗаписи = DateTime.Today;
            this.КоличествоПосещений = 0;
            this.Скидка = 0;
        }
    }
}