using Microsoft.EntityFrameworkCore;
using SimpleMVCApp.Models;

namespace SimpleMVCApp.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<BlogPost> BlogPosts { get; set; }
}
