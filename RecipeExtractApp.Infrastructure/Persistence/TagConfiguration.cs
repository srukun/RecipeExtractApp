using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RecipeExtractApp.Domain.Tags;

namespace RecipeExtractApp.Infrastructure.Persistence;

internal sealed class TagConfiguration : IEntityTypeConfiguration<Tag>
{
    public void Configure(EntityTypeBuilder<Tag> builder) 
    {
        builder.ToTable("Tags");

        builder.Property(t => t.Name).HasMaxLength(50);

        builder.HasIndex(t => new { t.UserId, t.Name }).IsUnique();
    }
}
