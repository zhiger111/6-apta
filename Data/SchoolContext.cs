using Microsoft.EntityFrameworkCore;
using _6_аптп.Models;

namespace _6_аптп.Data;

public class SchoolContext(DbContextOptions<SchoolContext> options) : DbContext(options)
{
    public DbSet<Student> Students => Set<Student>();
}
