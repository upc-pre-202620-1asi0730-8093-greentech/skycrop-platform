using GreenTech.SkyCrop.Platform.IAM.Domain.Model.Aggregates;
using Microsoft.EntityFrameworkCore;

namespace GreenTech.SkyCrop.Platform.IAM.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;

internal static class ModelBuilderExtensions
{
    internal static void ApplyIamConfiguration(this ModelBuilder builder)
    {
        builder.Entity<User>(user =>
        {
            user.ToTable("users");
            user.HasKey(entity => entity.Id);
            user.Property(entity => entity.Name).IsRequired().HasMaxLength(User.NameMaxLength);
            user.Property(entity => entity.Email).IsRequired().HasMaxLength(User.EmailMaxLength);
            user.Property(entity => entity.PasswordHash).IsRequired().HasMaxLength(User.PasswordHashMaxLength);
            user.HasIndex(entity => entity.Email).IsUnique();
        });
    }
}
