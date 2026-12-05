using IT3047C_FinalProject.Models;
using Microsoft.EntityFrameworkCore;

namespace IT3047C_FinalProject.Migrations 
{
    public class Team10Context : DbContext
    {
        public Team10Context(DbContextOptions<Team10Context> options) : base(options) { }

        public DbSet<TeamMember> TeamMembers { get; set; }
        public DbSet<TeamMemberBio> TeamMemberBios { get; set; }
        public DbSet<Game> VideoGames { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<TeamMemberBio>()
                .HasOne(bio => bio.TeamMember)
                .WithOne(teamMember => teamMember.Bio)
                .HasForeignKey<TeamMemberBio>(bio => bio.TeamMemberId)
                .OnDelete(DeleteBehavior.Cascade);

            // Add TeamMemberBio seed records here when profile data is available.
            modelBuilder.Entity<TeamMemberBio>().HasData(
                new
                {
                    Id = 1,
                    TeamMemberId = 1,
                    CollegeMajor = "IT Software Development",
                    Year = 4,
                    Age = 22
                }
            );

            modelBuilder.Entity<TeamMember>().HasData(
                new TeamMember
                {
                    Id = 1,
                    Name = "Grant Willis",
                    MNumber = "M17284310",
                    Email = "willisgr@mail.uc.edu",
                    GitHubUsername = "willisgr"
                },
                new TeamMember
                {
                    Id = 2,
                    Name = "Joel Agyeman",
                    MNumber = "M16458788",
                    Email ="agyemajl@mail.uc.edu",
                    GitHubUsername = "agyemajl"
                },
                new TeamMember
                {
                    Id = 3,
                    Name = "Josh Blank",
                    MNumber = "M16228800",
                    Email ="blankju@mail.uc.edu",
                    GitHubUsername = "youseejosh"
                }
            );
            //modelBuilder.Entity<Game>().HasData();
        }
        
    }
}
