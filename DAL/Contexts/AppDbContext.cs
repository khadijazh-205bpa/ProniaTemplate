using Microsoft.EntityFrameworkCore;
using ProniaTemplate.Models;

namespace ProniaTemplate.DAL.Contexts;

public class AppDbContext : DbContext

{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    
         
    
    public DbSet<Product> Products { get; set; }
    public DbSet<Sliders>Sliders { get; set; }
    public DbSet<Image>Images { get; set; }
    public DbSet<Category>Categories { get; set; }
    public DbSet<Tags> Tags { get; set; }
    }
