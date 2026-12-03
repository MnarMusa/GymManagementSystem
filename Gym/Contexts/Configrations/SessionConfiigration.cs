using Gym.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gym.Contexts.Configrations
{
    //public class SessionConfiigration : IEntityTypeConfiguration<Session>
    //{
    //    public void Configure(EntityTypeBuilder<Session> builder)
    //    {
    //        builder.Property(x => x.CreatedAt)
    //            .HasDefaultValueSql("GETDATE()");

    //        builder.HasOne(x => x.Trainer)
    //            .WithMany(t => t.Sessions)
    //            .HasForeignKey(x => x.TrainerId)
    //            .OnDelete(DeleteBehavior.Restrict);
    //        builder.ToTable(T =>
    //        {
    //            T.HasCheckConstraint("SessionCapacityCheck", "Capacity between 1 and 25");
    //            T.HasCheckConstraint("SessionEndDateAfterStartDate", "EndDate > StartDate");
    //        });

    //    }
    //}
    public class SessionConfiigration : IEntityTypeConfiguration<Session>
    {
        public void Configure(EntityTypeBuilder<Session> builder)
        {
            builder.Property(x => x.CreatedAt)
                .HasDefaultValueSql("GETDATE()");

            builder.HasOne(x => x.Trainer)
                .WithMany(t => t.Sessions)
                .HasForeignKey(x => x.TrainerId)
                .OnDelete(DeleteBehavior.Restrict);
            builder.ToTable(T =>
            {
                T.HasCheckConstraint("SessionCapacityCheck", "Capacity between 1 AND 25");
                T.HasCheckConstraint("SessionEndDateAfterStartDate", "EndDate > StartDate");
            });

        }
    }
}
