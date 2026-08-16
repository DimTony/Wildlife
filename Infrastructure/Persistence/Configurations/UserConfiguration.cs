//using Domain.Entities;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.EntityFrameworkCore.Metadata.Builders;

//namespace Infrastructure.Persistence.Configurations;

//public sealed class UserConfiguration : IEntityTypeConfiguration<User>
//{
//    public void Configure(EntityTypeBuilder<User> builder)
//    {
//        builder.ToTable("Users");

//        builder.HasKey(x => x.Id);

//        builder.Property(x => x.FirstName)
//            .IsRequired()
//            .HasMaxLength(100);

//        builder.Property(x => x.LastName)
//            .IsRequired()
//            .HasMaxLength(100);

//        builder.Property(x => x.ProfilePictureUrl)
//            .HasMaxLength(2048);

//        builder.Property(x => x.Status)
//            .IsRequired()
//            .HasConversion<string>()
//            .HasMaxLength(50);

//        builder.Property(x => x.CreatedAt)
//            .IsRequired();

//        builder.Property(x => x.UpdatedAt)
//            .IsRequired();

//        // Identity fields
//        builder.Property(x => x.Email)
//            .HasMaxLength(256);

//        builder.Property(x => x.UserName)
//            .HasMaxLength(256);

//        // Useful indexes
//        builder.HasIndex(x => x.Email)
//            .IsUnique();

//        builder.HasIndex(x => x.UserName)
//            .IsUnique();
//    }
//}