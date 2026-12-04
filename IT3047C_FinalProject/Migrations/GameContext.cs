using Microsoft.EntityFrameworkCore;
using IT3047C_FinalProject.Models;


namespace IT3047C_FinalProject.Migrations
{
    public class GameContext : DbContext
        {
            public GameContext(DbContextOptions<GameContext> options)
                : base(options)
            {
            }

            public DbSet<Game> VideoGames { get; set; }
        }
}
