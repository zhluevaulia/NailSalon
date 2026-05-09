using System;

namespace NailSalon
{
    public class мастера
    {
        public int ID { get; set; }
        public string ФИО { get; set; }
        public string телефон { get; set; }
        public string Специализация { get; set; }
        public int Стаж { get; set; }
        public DateTime? ДатаТрудоустройства { get; set; }
        public string ГрафикРаботы { get; set; }
        public decimal Рейтинг { get; set; }
        public string Фотография { get; set; }

        public мастера() { }

        public мастера(string фио, string телефон)
        {
            this.ФИО = фио;
            this.телефон = телефон;
            this.ДатаТрудоустройства = DateTime.Today;
            this.Стаж = 0;
            this.Рейтинг = 0;
        }
    }
}