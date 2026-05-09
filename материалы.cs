namespace NailSalon
{
    class материалы
    {
        public int ID { get; set; }
        private string Маркировка { get; set; }
        private string Цена { get; set; }
        private string Годен_до { get; set; }
        private string Цена_за_использование { get; set; }

        public string маркировка
        {
            get { return Маркировка; }
            set { Маркировка = value; }
        }

        public string цена
        {
            get { return Цена; }
            set { Цена = value; }
        }

        public string годен_до
        {
            get { return Годен_до; }
            set { Годен_до = value; }
        }

        public string цена_за_использование
        {
            get { return Цена_за_использование; }
            set { Цена_за_использование = value; }
        }

        public материалы() { }
        public материалы(string Маркировка, string Цена, string Годен_до, string Цена_за_использование)
        {
            this.маркировка = Маркировка;
            this.цена = Цена;
            this.годен_до = Годен_до;
            this.цена_за_использование = Цена_за_использование;
        }
    }
}
