using Microsoft.EntityFrameworkCore;
using MVC_1.Entities;
namespace MVC_1.Contexts.Configurations
{
    public class GymUserConfigurations<T> : IEntityTypeConfiguration<T> where T : GymUser
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<T> builder)
        {

            builder.Property(x => x.Name)
                .HasColumnType("nvarchar")
                .HasMaxLength(50);


             builder.Property(x => x.Phone)
                .HasColumnType("nvarchar")
                .HasMaxLength(11);




               builder.Property(x => x.Email)
                .HasColumnType("nvarchar")
                .HasMaxLength(100);

            builder.ComplexProperty(x => x.Address);

            builder.HasIndex(x => x.Email).IsUnique();
            builder.HasIndex(x => x.Phone).IsUnique();

            builder.ToTable(T =>
            {

                T.HasCheckConstraint("CK_GymUser_EmailCheck", "Email Like '%@%.com'");
                T.HasCheckConstraint("GymUser_PhoneCheck","LEN(Phone) = 11 AND (Phone LIKE'010%' OR Phone LIKE'011%' OR Phone LIKE'012%' OR Phone LIKE'015%')");

            });





        }
    }
}
