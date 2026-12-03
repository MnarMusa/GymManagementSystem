using Gym.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gym.Contexts.Configrations
{
    //public class PlanConfigraton : IEntityTypeConfiguration<Plan>
    //{
    //    public void Configure(EntityTypeBuilder<Plan> builder)
    //    {
    //        builder.Property(x => x.CreatedAt)
    //            .HasDefaultValueSql("GETDATE()");
    //        builder.Property(p => p.Price)
    //    .HasPrecision(18, 2);

    //        builder.ToTable(T =>
    //        {
    //            T.HasCheckConstraint("PlanDurationCheck", "Duration between 1 and 365");
    //        });
    //    }
    //}
    public class PlanConfigraton : IEntityTypeConfiguration<Plan>
    {
        public void Configure(EntityTypeBuilder<Plan> builder)
        {
            builder.Property(x => x.CreatedAt)
                .HasDefaultValueSql("GETDATE()");


            builder.ToTable(T =>
            {
                T.HasCheckConstraint(
        "PlanDurationCheck", "Duration between 1 and 365");
            });
        }
    }
}
