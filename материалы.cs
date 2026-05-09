namespace NailSalon
{
    public class материалы
    {
        public int ID { get; set; }
        public string маркировка { get; set; }
        public string цена { get; set; }
        public string годен_до { get; set; }
        public string цена_за_использование { get; set; }

        public материалы() { }
        public материалы(string маркировка, string цена, string годен_до, string цена_за_использование)
        {
            this.маркировка = маркировка;
            this.цена = цена;
            this.годен_до = годен_до;
            this.цена_за_использование = цена_за_использование;
        }
    }
}