namespace NailSalon
{
    class клиенты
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

        public клиенты() { }
        public клиенты(string фио, string Телефон)
        {
            this.ФИО = фио;
            this.телефон = Телефон;
        }

        /*public override string ToString()
        {
            return ФИО + " Телефон" + телефон;
        }*/
    }
}
