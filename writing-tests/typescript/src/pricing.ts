// A small pricing calculator with bracket-tier discounts, promo codes, and
// country-based VAT. Plenty of branches; almost no tests. Fix that.

export type DiscountTier = { minQuantity: number; percentOff: number };

export type PromoKind = "percent" | "flat";

export type PromoCode = {
  kind: PromoKind;
  value: number;
  expired: boolean;
};

export const defaultTiers: DiscountTier[] = [
  { minQuantity: 10, percentOff: 5 },
  { minQuantity: 50, percentOff: 10 },
  { minQuantity: 100, percentOff: 15 }
];

export const defaultPromos: Record<string, PromoCode> = {
  SAVE10: { kind: "percent", value: 10, expired: false },
  FIVE: { kind: "flat", value: 500, expired: false },
  LASTYEAR: { kind: "percent", value: 25, expired: true }
};

export type CalculatorOptions = {
  tiers?: DiscountTier[];
  promos?: Record<string, PromoCode>;
};

export class PriceCalculator {
  private readonly tiers: DiscountTier[];
  private readonly promos: Record<string, PromoCode>;

  constructor(opts: CalculatorOptions = {}) {
    this.tiers = opts.tiers ?? defaultTiers;
    this.promos = opts.promos ?? defaultPromos;
  }

  total(
    unitPriceMinor: number,
    quantity: number,
    promoCode?: string,
    country?: string
  ): number {
    if (unitPriceMinor < 0) throw new RangeError("unitPriceMinor must be >= 0");
    if (quantity <= 0) return 0;

    const subtotal = unitPriceMinor * quantity;
    const afterTier = this.applyTier(subtotal, quantity);
    const afterPromo = this.applyPromo(afterTier, promoCode);
    const withVat = applyVat(afterPromo, country);
    return Math.round(withVat * 100) / 100;
  }

  private applyTier(subtotal: number, quantity: number): number {
    const tier = [...this.tiers]
      .filter((t) => quantity >= t.minQuantity)
      .sort((a, b) => b.minQuantity - a.minQuantity)[0];
    if (!tier) return subtotal;
    return subtotal * (1 - tier.percentOff / 100);
  }

  private applyPromo(amount: number, code?: string): number {
    if (!code || !code.trim()) return amount;
    const promo = this.promos[code.trim().toUpperCase()];
    if (!promo || promo.expired) return amount;
    if (promo.kind === "percent") return amount * (1 - promo.value / 100);
    if (promo.kind === "flat") return Math.max(0, amount - promo.value);
    return amount;
  }
}

function applyVat(amount: number, country?: string): number {
  const rate = (() => {
    switch (country?.toUpperCase()) {
      case "GB":
        return 0.2;
      case "DE":
        return 0.19;
      case "US":
        return 0;
      default:
        return 0;
    }
  })();
  return amount * (1 + rate);
}
