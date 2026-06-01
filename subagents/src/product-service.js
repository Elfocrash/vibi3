// A small product service. Has a subtle pricing bug.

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
  // Bug: discount is applied per unit, not to the subtotal. The maths
  // happens to give the right answer for whole-percent discounts but
  // floating point error is worse than necessary.
  const unit = product.priceCents - product.priceCents * (discountPercent / 100);
  return unit * quantity;
}

export function listProducts() {
  return [...products.values()];
}

export function reset() {
  products.clear();
}
