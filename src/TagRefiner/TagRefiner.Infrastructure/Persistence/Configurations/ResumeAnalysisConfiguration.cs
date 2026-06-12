using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TagRefiner.Domain.ResumeAnalyses;

namespace TagRefiner.Infrastructure.Persistence.Configurations;

internal sealed class ResumeAnalysisConfiguration : IEntityTypeConfiguration<ResumeAnalysis>
{
    public void Configure(EntityTypeBuilder<ResumeAnalysis> builder)
    {
        builder.ToTable("ResumeAnalyses");
        builder.HasKey(r => r.Id);
        builder.Property(r => r.Id).ValueGeneratedNever();

        builder.Property(r => r.UserId);

        builder.Property(r => r.FinalizedTags)
            .HasColumnType("nvarchar(max)");

        builder.OwnsOne(r => r.ResumeSnapshot, rs =>
        {
            rs.Property(s => s.Text)
                .HasColumnName("ResumeSnapshot")
                .HasColumnType("nvarchar(max)")
                .IsRequired();
        });

        builder.OwnsOne(r => r.Processing, p =>
        {
            p.Property(x => x.State)
                .HasConversion<string>()
                .HasMaxLength(32)
                .HasColumnName("ProcessingState")
                .IsRequired();

            p.Property(x => x.StartedAt).HasColumnName("ProcessingStartedAt");
            p.Property(x => x.CompletedAt).HasColumnName("ProcessingCompletedAt");
            p.Property(x => x.FailureReason)
                .HasColumnName("ProcessingFailureReason")
                .HasMaxLength(1024);
        });

        // NerAnalysis — independent entity, always loaded
        builder.HasOne(r => r.NerAnalysis)
            .WithOne()
            .HasForeignKey<NerAnalysis>(n => n.AnalysisId)
            .IsRequired(false);

        builder.Navigation(r => r.NerAnalysis).AutoInclude();

        // LlmAnalysis — independent entities, always loaded
        builder.HasMany(r => r.LlmAnalyses)
            .WithOne()
            .HasForeignKey(l => l.AnalysisId);

        builder.Navigation(r => r.LlmAnalyses).AutoInclude();
    }
}
