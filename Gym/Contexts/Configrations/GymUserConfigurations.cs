using Gym.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gym.Contexts.Configrations
{
    //public class GymUserConfigurations<T> : IEntityTypeConfiguration<T> where T : GymUser
    //{
        //public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<T> builder)
        //{

        //    builder.Property(x => x.Name)
        //        .HasColumnType("varchar")
        //        .HasMaxLength(50);
        //    builder.Property(x => x.Email)
        //        .HasColumnType("varchar")
        //        .HasMaxLength(100);
        //    builder.Property(x => x.Phone)
        //        .HasColumnType("varchar")
        //        .HasMaxLength(11);
        //    builder.ComplexProperty(x => x.Address);
        //    builder.HasIndex(x => x.Email).IsUnique();
        //    builder.HasIndex(x => x.Phone).IsUnique();

        //    builder.ToTable(T =>
        //    {
        //        T.HasCheckConstraint("CK_GymUser_Email", "Email LIKE '%@%.%'");
        //        T.HasCheckConstraint("CK_GymUser_Phone", "Phone LIKE '01[0125]%' AND LEN(Phone) = 11");

        //    });


        //}
        public class GymUserConfigurations<T> : IEntityTypeConfiguration<T> where T : GymUser
        {
            public void Configure(EntityTypeBuilder<T> builder)
            {

                builder.Property(x => x.Name)
                    .HasColumnType("varchar")
                    .HasMaxLength(50);

                builder.Property(x => x.Email)
                    .HasColumnType("varchar")
                    .HasMaxLength(100);

                builder.Property(x => x.Phone)
                    .HasColumnType("varchar")
                    .HasMaxLength(11);

                builder.ComplexProperty(x => x.Address);

                builder.HasIndex(x => x.Email).IsUnique();
                builder.HasIndex(x => x.Phone).IsUnique();

                builder.ToTable(T =>
                {
                    T.HasCheckConstraint("CK_GymUser_Email", "Email LIKE '_%@_%._%'");
                    T.HasCheckConstraint("CK_GymUser_Phone", "Phone LIKE '01[0125]%' AND LEN(Phone) = 11");

                });


            }
        }
    }

