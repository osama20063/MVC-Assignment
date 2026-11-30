using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MVC_1.Entities;

namespace MVC_1.Contexts.Configurations
{
    public class SessionConfiguration : IEntityTypeConfiguration<Session>
    {
        public void Configure(EntityTypeBuilder<Session> builder)
        {
            builder.Property(x => x.CreatedAt)
                   .HasDefaultValueSql("GETDATE()");

            builder.HasOne(x => x.Trainer)
                   .WithMany(x => x.Seasions)
                   .HasForeignKey(x => x.TrainerId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.ToTable(T =>
            {
                T.HasCheckConstraint("SeasionCapacityCheck", "Capacity Between 1 and 25");
                T.HasCheckConstraint("SeasionEndDateAfterStartDate", "EndTime > StartTime");

            });
        }
    }
}
