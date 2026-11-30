using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RecipeExtractApp.Domain.Recipes;

namespace RecipeExtractApp.Infrastructure.Persistence;

internal sealed class RecipeConfiguration : IEntityTypeConfiguration<Recipe>
{
    public void Configure(EntityTypeBuilder<Recipe> builder)
    {
        builder.ToTable("Recipes");

        builder.Property(r => r.Title).HasMaxLength(200);
        builder.Property(r => r.SourceUrl).HasMaxLength(2048);
        builder.Property(r => r.SourceSite).HasMaxLength(200);
        builder.Property(r => r.ImageUrl).HasMaxLength(2048);
        builder.Property(r => r.Servings).HasMaxLength(100);
        builder.Property(r => r.Notes).HasMaxLength(4000);

        builder.HasIndex(r => r.UserId);

        builder.HasMany(r => r.Ingredients).WithOne().HasForeignKey(i => i.RecipeId).OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(r => r.Steps).WithOne().HasForeignKey(s => s.RecipeId).OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(r => r.Tags).WithMany(t => t.Recipes).UsingEntity("RecipeTags");
    }
}
