using Microsoft.EntityFrameworkCore;
using RecipeExtractApp.Domain.Recipes;
using RecipeExtractApp.Domain.Tags;

namespace RecipeExtractApp.Infrastructure.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Recipe> Recipies => Set<Recipe>();

    public DbSet<Tag> Tags => Set<Tag>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
