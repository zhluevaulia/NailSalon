namespace NailSalon
{
    class мастера
    {
        public int ID { get; set; }
        private string фио { get; set; }
        private string Телефон { get; set; }

        public string ФИО
        {
            get { return фио; }
            set { фио = value; }
        }

        public string телефон
        {
            get { return Телефон; }
            set { Телефон = value; }
        }

        public мастера() { }
        public мастера(string фио, string Телефон)
        {
            this.ФИО = фио;
            this.телефон = Телефон;
        }
    }
}
