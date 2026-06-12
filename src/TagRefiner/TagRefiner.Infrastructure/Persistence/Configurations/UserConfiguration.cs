using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TagRefiner.Domain.Users;
using TagRefiner.Domain.Users.ValueObjects;

namespace TagRefiner.Infrastructure.Persistence.Configurations;

internal sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users");
        builder.HasKey(u => u.Id);
        builder.Property(u => u.Id).ValueGeneratedNever();

        // Value objects — stay owned (inline columns)
        builder.OwnsOne(u => u.Email, email =>
        {
            email.Property(e => e.Value)
                .HasColumnName("Email")
                .HasMaxLength(256)
                .IsRequired();

            email.HasIndex(e => e.Value).IsUnique();
        });

        builder.OwnsOne(u => u.PasswordHash, ph =>
        {
            ph.Property(p => p.Value)
                .HasColumnName("PasswordHash")
                .HasMaxLength(72)
                .IsRequired();
        });

        // ManualOverrides — value-object audit log, stays owned
        builder.OwnsMany(u => u.ManualOverrides, mo =>
        {
            mo.ToTable("ManualOverrides");
            mo.WithOwner().HasForeignKey("UserId");
            mo.HasKey("UserId", nameof(ManualOverride.SkillId), nameof(ManualOverride.OccurredAt));

            mo.Property(m => m.SkillId).IsRequired();
            mo.Property(m => m.Kind)
                .HasConversion<string>()
                .HasMaxLength(32)
                .IsRequired();
            mo.Property(m => m.OldLevel).HasConversion<string>().HasMaxLength(16);
            mo.Property(m => m.NewLevel).HasConversion<string>().HasMaxLength(16);
            mo.Property(m => m.OccurredAt).IsRequired();
        });
        builder.Navigation(u => u.ManualOverrides).AutoInclude();

        // Profile — independent entity, always loaded
        builder.HasOne(u => u.Profile)
            .WithOne()
            .HasForeignKey<Profile>("UserId")
            .IsRequired(true);
        builder.Navigation(u => u.Profile).AutoInclude();
    }
}
