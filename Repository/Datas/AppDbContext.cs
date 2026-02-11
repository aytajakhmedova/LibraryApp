using Microsoft.EntityFrameworkCore;
using Domain.Models;


namespace Repository.Datas
{
    public class AppDbContext:DbContext
    {
        public DbSet<Book> Books { get; set; }
        public DbSet<Author> Authors { get; set; }
        public DbSet<BookAuthor> BookAuthor { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=EFPA101Db;Trusted_Connection=True;TrustServerCertificate=True;");
        }
    }
}
