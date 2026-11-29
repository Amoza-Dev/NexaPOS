using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NexaPOS.Domain.Entities;

namespace NexaPOS.Infrastructure.Persistence.Configurations;

public class NumberingSequenceConfiguration
    : IEntityTypeConfiguration<NumberingSequence>
{
    public void Configure(
        EntityTypeBuilder<NumberingSequence> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .ValueGeneratedNever();

        builder.Property(x => x.BranchId)
            .IsRequired();

        builder.Property(x => x.NumberingType)
            .IsRequired();

        builder.Property(x => x.CurrentNumber)
            .IsRequired();

        builder.HasIndex(x => new
        {
            x.BranchId,
            x.NumberingType
        })
        .IsUnique();

        builder.HasOne(x => x.Branch)
            .WithMany()
            .HasForeignKey(x => x.BranchId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}