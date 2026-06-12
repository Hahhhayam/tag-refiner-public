using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TagRefiner.Domain.ResumeAnalyses;

namespace TagRefiner.Infrastructure.Persistence.Configurations;

internal sealed class NerAnalysisConfiguration : IEntityTypeConfiguration<NerAnalysis>
{
    public void Configure(EntityTypeBuilder<NerAnalysis> builder)
    {
        builder.ToTable("NerAnalyses");
        builder.HasKey(n => n.Id);
        builder.Property(n => n.Id).ValueGeneratedNever();

        builder.Property(n => n.AnalysisId).IsRequired();

        builder.Property(n => n.State)
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(n => n.ResumeText)
            .HasColumnType("nvarchar(max)")
            .IsRequired();

        builder.Property(n => n.ResponseJson)
            .HasColumnType("nvarchar(max)");

        builder.Property(n => n.FailureReason)
            .HasMaxLength(1024);

        // DetectedSkills — value objects stored as a JSON column inside NerAnalyses
        builder.OwnsMany(n => n.DetectedSkills, ds =>
        {
            ds.ToJson();
            ds.Property(d => d.SkillName).HasMaxLength(256).IsRequired();
        });
    }
}
