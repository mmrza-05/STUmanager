using Microsoft.EntityFrameworkCore;
using STum.Models.Entities;

namespace STum.Data
{
    public class STUmanagerDbContext: DbContext
    {
        public STUmanagerDbContext(DbContextOptions<STUmanagerDbContext> options) : base(options) 
        {
        }
           public DbSet<Student> students { get; set; }
    }
}
