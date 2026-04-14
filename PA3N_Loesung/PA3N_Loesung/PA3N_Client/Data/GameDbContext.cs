using Microsoft.EntityFrameworkCore;

namespace PA3N_Client.Data
{
    public class GameDbContext : DbContext
    {
        public DbSet<SavedGame> SavedGames { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            options.UseSqlite("Data Source=minesweeper.db");
        }
    }
}
