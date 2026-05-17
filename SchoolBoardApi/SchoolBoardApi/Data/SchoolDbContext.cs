using Microsoft.EntityFrameworkCore;
using SchoolBoardApi.Models;

namespace SchoolBoardApi.Data
{
    public class SchoolDbContext : DbContext
    {
        public SchoolDbContext(DbContextOptions<SchoolDbContext> options) : base(options) { }

        public DbSet<Substitution> Substitutions { get; set; }
    }
}