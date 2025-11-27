using Microsoft.EntityFrameworkCore;

namespace testProject.Models
{
    public class AppbBContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options):base(options)
        {
        }
    }
}
