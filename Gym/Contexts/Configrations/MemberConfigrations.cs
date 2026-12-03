using Gym.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gym.Contexts.Configrations
{
    //public class MemberConfigration :GymUserConfigurations<Member> , IEntityTypeConfiguration<Member>
    //{
    //    public new void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Member> builder)
    //    {
    //        base.Configure(builder);
    //        builder.Property(x => x.CreatedAt)
    //            .HasColumnName("CreatedAt")
    //            .HasColumnType("varchar")
    //            .HasDefaultValueSql("GETDATE()");
    //    }
    //}
    public class MemberConfigration : GymUserConfigurations<Member>, IEntityTypeConfiguration<Member>
    {
        public new void Configure(EntityTypeBuilder<Member> builder)
        {

            builder.Property(x => x.CreatedAt)
                .HasDefaultValueSql("GETDATE()")
                .HasColumnName("JoinDate");

            base.Configure(builder);
        }
    }
}
