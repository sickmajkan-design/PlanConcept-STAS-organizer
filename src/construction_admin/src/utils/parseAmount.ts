/**
 * A typed number in either habit: "1.250,50", "1,250.50", "10.000" (ten thousand), "12.50", "12,5".
 * A lone dot followed by exactly three digits is a thousands separator; money has two decimals.
 * NaN when it is not a number, 0 for an empty field (as Number() gives).
 */
export function parseAmount(text: string): number {
  let value = text.replace(/[\s\u20ac]/g, '');

  if (/^-?[1-9]\d{0,2}(\.\d{3})+(,\d*)?$/.test(value)) value = value.replace(/\./g, '').replace(',', '.');
  else if (/^-?[1-9]\d{0,2}(,\d{3})+\.\d*$/.test(value)) value = value.replace(/,/g, '');
  else value = value.replace(',', '.');

  return Number(value);
}
