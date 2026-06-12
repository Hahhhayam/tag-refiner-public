using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TagRefiner.Domain.Skills;
using TagRefiner.Domain.Skills.ValueObjects;

namespace TagRefiner.Infrastructure.Persistence.Configurations;

internal sealed class SkillConfiguration : IEntityTypeConfiguration<Skill>
{
    public void Configure(EntityTypeBuilder<Skill> builder)
    {
        builder.ToTable("Skills");
        builder.HasKey(s => s.Id);

        builder.Property(s => s.Id).ValueGeneratedNever();

        builder.OwnsOne(s => s.CanonicalName, name =>
        {
            name.Property(n => n.Value)
                .HasColumnName("CanonicalName")
                .HasMaxLength(256)
                .IsRequired();

            name.HasIndex(n => n.Value).IsUnique();
        });
    }
}
