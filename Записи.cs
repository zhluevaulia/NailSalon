using System;

namespace NailSalon
{
    public class Записи
    {
        public int ID { get; set; }
        public string ФИО_клиента { get; set; }
        public string Телефон { get; set; }
        public string Услуга { get; set; }
        public DateTime Дата { get; set; }
        public string Время { get; set; }
        public string Мастер { get; set; }
        public string Адрес_выезда { get; set; }
        public bool Выезд_на_дом { get; set; }

        public Записи() { }
    }
}