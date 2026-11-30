using Microsoft.EntityFrameworkCore;

namespace Login_Page.Config
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {


        }
    }
}
