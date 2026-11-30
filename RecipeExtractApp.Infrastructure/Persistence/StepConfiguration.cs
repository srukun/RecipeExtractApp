using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RecipeExtractApp.Domain.Recipes;


namespace RecipeExtractApp.Infrastructure.Persistence;

internal sealed class StepConfiguration : IEntityTypeConfiguration<Step>
{
    public void Configure(EntityTypeBuilder<Step> builder)
    {
        builder.ToTable("Steps");
        builder.Property(s => s.Text).HasMaxLength(2000);
    }
}
