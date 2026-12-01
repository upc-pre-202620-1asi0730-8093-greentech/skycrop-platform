using GreenTech.SkyCrop.Platform.Shared.Domain.Model.Aggregates;

namespace GreenTech.SkyCrop.Platform.Subscriptions.Domain.Model.Aggregates;

public sealed class SubscriptionPlan : AggregateRoot
{
    public const int NameMaxLength = 100;
    public const int CurrencyLength = 3;

    private SubscriptionPlan() { }

    public SubscriptionPlan(int id, string name, decimal price, string currency, IEnumerable<string> features)
    {
        if (id <= 0)
            throw new ArgumentException("Plan id must be positive.", nameof(id));
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Plan name is required.", nameof(name));
        if (price <= 0)
            throw new ArgumentException("Plan price must be greater than zero.", nameof(price));
        if (string.IsNullOrWhiteSpace(currency) || currency.Trim().Length != CurrencyLength)
            throw new ArgumentException("Currency must be a 3-letter ISO code.", nameof(currency));

        Id = id;
        Name = name.Trim();
        Price = decimal.Round(price, 2, MidpointRounding.AwayFromZero);
        Currency = currency.Trim().ToUpperInvariant();
        Features = features?.Where(f => !string.IsNullOrWhiteSpace(f)).Select(f => f.Trim()).ToList()
                   ?? throw new ArgumentNullException(nameof(features));
    }

    public int Id { get; private set; }
    public string Name { get; private set; } = null!;
    public decimal Price { get; private set; }
    public string Currency { get; private set; } = null!;
    public List<string> Features { get; private set; } = [];
}
