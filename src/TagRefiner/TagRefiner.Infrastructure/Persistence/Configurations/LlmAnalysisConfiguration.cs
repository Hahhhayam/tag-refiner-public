using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TagRefiner.Domain.ResumeAnalyses;

namespace TagRefiner.Infrastructure.Persistence.Configurations;

internal sealed class LlmAnalysisConfiguration : IEntityTypeConfiguration<LlmAnalysis>
{
    public void Configure(EntityTypeBuilder<LlmAnalysis> builder)
    {
        builder.ToTable("LlmAnalyses");
        builder.HasKey(l => l.Id);
        builder.Property(l => l.Id).ValueGeneratedNever();

        builder.Property(l => l.AnalysisId).IsRequired();
        builder.Property(l => l.SkillId).IsRequired();

        builder.Property(l => l.State)
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();

        // Context window — IEnumerable<string> stored as a JSON array column
        builder.Property(l => l.ContextWindow)
            .HasConversion(
                v => System.Text.Json.JsonSerializer.Serialize(v, (System.Text.Json.JsonSerializerOptions?)null),
                v => System.Text.Json.JsonSerializer.Deserialize<IEnumerable<string>>(v, (System.Text.Json.JsonSerializerOptions?)null)!)
            .HasColumnType("nvarchar(max)")
            .IsRequired();

        // Nullable — populated only when State == Complete
        builder.Property(l => l.PredictedLevel)
            .HasConversion<string>()
            .HasMaxLength(16);

        // PredictionConfidence — value object, owned inline
        builder.OwnsOne(l => l.PredictionConfidence, c =>
        {
            c.Property(x => x.Value)
                .HasColumnName("PredictionConfidence");
        });

        builder.Property(l => l.FailureReason)
            .HasMaxLength(1024);
    }
}
