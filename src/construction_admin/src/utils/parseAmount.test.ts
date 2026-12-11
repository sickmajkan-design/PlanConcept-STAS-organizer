import { describe, expect, it } from 'vitest';
import { parseAmount } from './parseAmount';

describe('parseAmount', () => {
  it.each([
    ['450.5', 450.5],
    ['12.50', 12.5],
    ['12,50', 12.5],
    ['10.000', 10000],
    ['1.250,50', 1250.5],
    ['1,250.50', 1250.5],
    ['1.250.000', 1250000],
    [' 1 250,50 \u20ac', 1250.5],
    ['0.125', 0.125],
    ['1500', 1500],
    ['-12,5', -12.5],
    ['', 0],
  ])('reads %s as %d', (text, expected) => {
    expect(parseAmount(text)).toBe(expected);
  });

  it.each(['abc', '12.5.0', '1,2,3', '8h'])('refuses %s', (text) => {
    expect(parseAmount(text)).toBeNaN();
  });

  it('keeps a saved amount as it was when the field is left untouched', () => {
    for (const saved of [450.5, 12.55, 1234.56, 0.5, 1000]) expect(parseAmount(String(saved))).toBe(saved);
  });
});
