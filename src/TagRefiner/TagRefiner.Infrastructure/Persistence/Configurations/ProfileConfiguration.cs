using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TagRefiner.Domain.Users;
using TagRefiner.Domain.Users.ValueObjects;

namespace TagRefiner.Infrastructure.Persistence.Configurations;

internal sealed class ProfileConfiguration : IEntityTypeConfiguration<Profile>
{
    public void Configure(EntityTypeBuilder<Profile> builder)
    {
        builder.ToTable("Profiles");
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id).ValueGeneratedNever();

        // Value objects — stay owned (inline / separate-table)
        builder.OwnsOne(p => p.DisplayName, dn =>
        {
            dn.Property(d => d.Value)
                .HasColumnName("DisplayName")
                .HasMaxLength(256)
                .IsRequired();
        });

        builder.OwnsOne(p => p.Avatar, avatar =>
        {
            avatar.Property(a => a.Value)
                .HasColumnName("AvatarUrl")
                .HasMaxLength(2048);
        });

        builder.OwnsOne(p => p.Resume, resume =>
        {
            resume.Property(r => r.Text)
                .HasColumnName("ResumeText")
                .HasColumnType("nvarchar(max)");
        });

        builder.OwnsMany(p => p.ContactLinks, cl =>
        {
            cl.ToTable("ContactLinks");
            cl.WithOwner().HasForeignKey("ProfileId");
            cl.HasKey("ProfileId", nameof(ContactLink.Kind), nameof(ContactLink.Value));

            cl.Property(c => c.Kind)
                .HasConversion<string>()
                .HasMaxLength(32)
                .IsRequired();

            cl.Property(c => c.Value)
                .HasMaxLength(2048)
                .IsRequired();
        });
        builder.Navigation(p => p.ContactLinks).AutoInclude();

        // Tags — independent entities, always loaded
        builder.HasMany(p => p.Tags)
            .WithOne();
        builder.Navigation(p => p.Tags).AutoInclude();
    }
}
