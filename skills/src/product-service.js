// Sample code for the bug-reporter skill exercise. Has at least one real
// bug (the discount maths is sloppy) so you have something concrete to
// report when you trigger the skill.

const products = new Map();

export function addProduct(sku, name, priceCents) {
  if (!sku) throw new Error("sku required");
  if (priceCents < 0) throw new Error("price must be non-negative");
  products.set(sku, { sku, name, priceCents });
  return products.get(sku);
}

export function priceFor(sku, quantity = 1, discountPercent = 0) {
  const product = products.get(sku);
  if (!product) return null;
  // Bug to report: discount applied per unit before multiplying out.
  const unit = product.priceCents - product.priceCents * (discountPercent / 100);
  return unit * quantity;
}

export function reset() {
  products.clear();
}
