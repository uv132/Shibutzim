using Microsoft.EntityFrameworkCore;

namespace Shibutzim.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Corps> Corps { get; set; }
        public DbSet<Keyword> Keywords { get; set; }
        public DbSet<MilitaryRole> MilitaryRoles { get; set; }
        public DbSet<Candidate> Candidates { get; set; }
        public DbSet<RoleQuestion> RoleQuestions { get; set; }
    }
}

