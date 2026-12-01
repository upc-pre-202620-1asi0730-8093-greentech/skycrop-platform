using System.Text.Json;
using GreenTech.SkyCrop.Platform.Subscriptions.Domain.Model.Aggregates;
using GreenTech.SkyCrop.Platform.Subscriptions.Domain.Model.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace GreenTech.SkyCrop.Platform.Subscriptions.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;

internal static class ModelBuilderExtensions
{
    internal static void ApplySubscriptionsConfiguration(this ModelBuilder builder)
    {
        var utcTime = new ValueConverter<DateTimeOffset, DateTime>(
            value => value.UtcDateTime,
            value => new DateTimeOffset(DateTime.SpecifyKind(value, DateTimeKind.Utc)));

        var nullableUtcTime = new ValueConverter<DateTimeOffset?, DateTime?>(
            value => value.HasValue ? value.Value.UtcDateTime : null,
            value => value.HasValue ? new DateTimeOffset(DateTime.SpecifyKind(value.Value, DateTimeKind.Utc)) : null);

        var featuresConverter = new ValueConverter<List<string>, string>(
            value => JsonSerializer.Serialize(value, (JsonSerializerOptions?)null),
            value => JsonSerializer.Deserialize<List<string>>(value, (JsonSerializerOptions?)null) ?? new List<string>());

        var featuresComparer = new ValueComparer<List<string>>(
            (left, right) => left != null && right != null ? left.SequenceEqual(right) : left == right,
            values => values.Aggregate(0, (hash, value) => HashCode.Combine(hash, value)),
            values => values.ToList());

        var subscriptionStatusConverter = new ValueConverter<SubscriptionStatus, string>(
            value => value.ToString().ToUpperInvariant(),
            value => Enum.Parse<SubscriptionStatus>(value, true));

        var paymentStatusConverter = new ValueConverter<PaymentStatus, string>(
            value => value.ToString().ToUpperInvariant(),
            value => Enum.Parse<PaymentStatus>(value, true));

        var plan = builder.Entity<SubscriptionPlan>();
        plan.ToTable("subscription_plans");
        plan.HasKey(entity => entity.Id);
        plan.Property(entity => entity.Name)
            .IsRequired()
            .HasMaxLength(SubscriptionPlan.NameMaxLength);
        plan.Property(entity => entity.Price)
            .HasPrecision(10, 2)
            .IsRequired();
        plan.Property(entity => entity.Currency)
            .IsRequired()
            .HasMaxLength(SubscriptionPlan.CurrencyLength)
            .IsFixedLength();
        var featuresProperty = plan.Property(entity => entity.Features)
            .HasColumnType("longtext")
            .HasConversion(featuresConverter)
            .IsRequired();
        featuresProperty.Metadata.SetValueComparer(featuresComparer);
        plan.Ignore(entity => entity.DomainEvents);

        plan.HasData(
            new
            {
                Id = 1,
                Name = "Starter",
                Price = 19.00m,
                Currency = "USD",
                Features = new List<string>
                {
                    "Up to 5 plots",
                    "Basic NDVI reports",
                    "Email alerts"
                }
            },
            new
            {
                Id = 2,
                Name = "Pro",
                Price = 49.00m,
                Currency = "USD",
                Features = new List<string>
                {
                    "Up to 25 plots",
                    "Drone route planning",
                    "Seasonal analytics & PDF export"
                }
            },
            new
            {
                Id = 3,
                Name = "Enterprise",
                Price = 99.00m,
                Currency = "USD",
                Features = new List<string>
                {
                    "Unlimited plots",
                    "Priority diagnostics",
                    "Team collaboration & API access"
                }
            });

        var subscription = builder.Entity<Subscription>();
        subscription.ToTable("subscriptions");
        subscription.HasKey(entity => entity.Id);
        subscription.Property(entity => entity.UserId).IsRequired();
        subscription.Property(entity => entity.PlanId).IsRequired();
        subscription.Property(entity => entity.PlanName)
            .IsRequired()
            .HasMaxLength(Subscription.PlanNameMaxLength);
        subscription.Property(entity => entity.Status)
            .HasConversion(subscriptionStatusConverter)
            .HasMaxLength(20)
            .IsRequired();
        subscription.Property(entity => entity.StartedAt)
            .HasConversion(nullableUtcTime);
        subscription.Property(entity => entity.ExpiresAt)
            .HasConversion(nullableUtcTime);
        subscription.Property(entity => entity.CancelledAt)
            .HasConversion(nullableUtcTime);
        subscription.HasIndex(entity => new { entity.UserId, entity.Status });
        subscription.HasOne<SubscriptionPlan>()
            .WithMany()
            .HasForeignKey(entity => entity.PlanId)
            .OnDelete(DeleteBehavior.Restrict);
        subscription.Ignore(entity => entity.DomainEvents);

        var payment = builder.Entity<Payment>();
        payment.ToTable("payments");
        payment.HasKey(entity => entity.Id);
        payment.Property(entity => entity.UserId).IsRequired();
        payment.Property(entity => entity.SubscriptionId).IsRequired();
        payment.Property(entity => entity.PlanId).IsRequired();
        payment.Property(entity => entity.Amount)
            .HasPrecision(10, 2)
            .IsRequired();
        payment.Property(entity => entity.Currency)
            .IsRequired()
            .HasMaxLength(Payment.CurrencyLength)
            .IsFixedLength();
        payment.Property(entity => entity.Status)
            .HasConversion(paymentStatusConverter)
            .HasMaxLength(20)
            .IsRequired();
        payment.Property(entity => entity.Provider)
            .IsRequired()
            .HasMaxLength(Payment.ProviderMaxLength);
        payment.Property(entity => entity.ExternalOrderId)
            .IsRequired()
            .HasMaxLength(Payment.ExternalIdMaxLength);
        payment.Property(entity => entity.ExternalCaptureId)
            .HasMaxLength(Payment.ExternalIdMaxLength);
        payment.Property(entity => entity.CreatedAt)
            .HasConversion(utcTime)
            .IsRequired();
        payment.HasIndex(entity => entity.UserId);
        payment.HasIndex(entity => entity.ExternalOrderId).IsUnique();
        payment.HasOne<Subscription>()
            .WithMany()
            .HasForeignKey(entity => entity.SubscriptionId)
            .OnDelete(DeleteBehavior.Restrict);
        payment.HasOne<SubscriptionPlan>()
            .WithMany()
            .HasForeignKey(entity => entity.PlanId)
            .OnDelete(DeleteBehavior.Restrict);
        payment.Ignore(entity => entity.DomainEvents);
    }
}
