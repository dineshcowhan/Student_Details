using Microsoft.EntityFrameworkCore;

namespace GP_INFO_TASK2.Models
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext>options):base(options)
        { }
        public DbSet<DetailsModel> details { get; set; }
    }
}

