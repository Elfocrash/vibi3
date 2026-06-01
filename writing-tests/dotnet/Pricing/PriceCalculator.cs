namespace Pricing;

/// <summary>
/// Calculates a final price from a unit price, quantity, optional promo code,
/// and country-based VAT. Plenty of branches; almost no tests. Fix that.
/// </summary>
public class PriceCalculator
{
    private readonly IReadOnlyList<DiscountTier> _tiers;
    private readonly IReadOnlyDictionary<string, PromoCode> _promos;

    public PriceCalculator(
        IReadOnlyList<DiscountTier>? tiers = null,
        IReadOnlyDictionary<string, PromoCode>? promos = null)
    {
        _tiers = tiers ?? DefaultTiers;
        _promos = promos ?? DefaultPromos;
    }

    public decimal Total(
        decimal unitPriceMinor,
        int quantity,
        string? promoCode = null,
        string? country = null)
    {
        if (unitPriceMinor < 0) throw new ArgumentOutOfRangeException(nameof(unitPriceMinor));
        if (quantity <= 0) return 0m;

        var subtotal = unitPriceMinor * quantity;
        var afterTier = ApplyTierDiscount(subtotal, quantity);
        var afterPromo = ApplyPromo(afterTier, promoCode);
        var withVat = ApplyVat(afterPromo, country);
        return Math.Round(withVat, 2, MidpointRounding.ToEven);
    }

    private decimal ApplyTierDiscount(decimal subtotal, int quantity)
    {
        var tier = _tiers.Where(t => quantity >= t.MinQuantity)
                         .OrderByDescending(t => t.MinQuantity)
                         .FirstOrDefault();
        if (tier is null) return subtotal;
        return subtotal * (1m - tier.PercentOff / 100m);
    }

    private decimal ApplyPromo(decimal amount, string? promoCode)
    {
        if (string.IsNullOrWhiteSpace(promoCode)) return amount;
        if (!_promos.TryGetValue(promoCode.Trim().ToUpperInvariant(), out var promo)) return amount;
        if (promo.Expired) return amount;

        return promo.Kind switch
        {
            PromoKind.Percent => amount * (1m - promo.Value / 100m),
            PromoKind.Flat => Math.Max(0m, amount - promo.Value),
            _ => amount
        };
    }

    private static decimal ApplyVat(decimal amount, string? country)
    {
        var rate = (country?.ToUpperInvariant()) switch
        {
            "GB" => 0.20m,
            "DE" => 0.19m,
            "US" => 0m,
            _ => 0m
        };
        return amount * (1m + rate);
    }

    public static readonly IReadOnlyList<DiscountTier> DefaultTiers = new[]
    {
        new DiscountTier(MinQuantity: 10, PercentOff: 5m),
        new DiscountTier(MinQuantity: 50, PercentOff: 10m),
        new DiscountTier(MinQuantity: 100, PercentOff: 15m)
    };

    public static readonly IReadOnlyDictionary<string, PromoCode> DefaultPromos =
        new Dictionary<string, PromoCode>(StringComparer.OrdinalIgnoreCase)
        {
            ["SAVE10"] = new(PromoKind.Percent, Value: 10m, Expired: false),
            ["FIVE"] = new(PromoKind.Flat, Value: 500m, Expired: false),
            ["LASTYEAR"] = new(PromoKind.Percent, Value: 25m, Expired: true)
        };
}

public sealed record DiscountTier(int MinQuantity, decimal PercentOff);

public sealed record PromoCode(PromoKind Kind, decimal Value, bool Expired);

public enum PromoKind
{
    Percent,
    Flat
}
