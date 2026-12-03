using Gym.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gym.Contexts.Configrations
{
    //public class MembershipConfigration : IEntityTypeConfiguration<Member>
    //{
    //    public void Configure(EntityTypeBuilder<Member> builder)
    //    { 
    //        builder.HasKey(E => E.Id);
    //        builder.Property(x => x.CreatedAt)
    //           .HasDefaultValueSql("GETDATE()");

    //    }
    //}
    public class MembershipConfigration : IEntityTypeConfiguration<Membership>
    {
        public void Configure(EntityTypeBuilder<Membership> builder)
        {
            builder.HasKey(X => X.Id);
            builder.Property(x => x.CreatedAt)
                .HasDefaultValueSql("GETDATE()");

            builder.HasOne(x => x.Plan)
                .WithMany(m => m.Plansubscriptions)
                .HasForeignKey(x => x.PlanId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Member)
                .WithMany(m => m.MemberSubscriptions)
                .HasForeignKey(x => x.MemberId)
                .OnDelete(DeleteBehavior.Restrict);
            builder.Ignore(x => x.Status);

        }
    }
}
