using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RecipeExtractApp.Domain.Recipes;

namespace RecipeExtractApp.Infrastructure.Persistence;

internal sealed class IngredientConfiguration : IEntityTypeConfiguration<Ingredient>
{
    public void Configure(EntityTypeBuilder<Ingredient> builder)
    {
        builder.ToTable("Ingredients");

        builder.Property(i => i.Quantity).HasPrecision(10, 3);
        builder.Property(i => i.Unit).HasMaxLength(50);
        builder.Property(i => i.Name).HasMaxLength(200);
        builder.Property(i => i.Note).HasMaxLength(500);
        builder.Property(i => i.OriginalText).HasMaxLength(500);
    }

}
