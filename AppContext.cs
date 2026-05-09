using System.Data.Entity;

namespace NailSalon
{
    class AppContext : DbContext
    {
        public DbSet<клиенты> клиенты { get; set; }
        public DbSet<мастера> мастера { get; set; }
        public DbSet<материалы> материалы { get; set; }
        public AppContext() : base("DefaultConnection") { }
    }
}
