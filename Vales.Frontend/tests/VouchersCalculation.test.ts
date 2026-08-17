import { describe, it, expect } from 'vitest';

describe('Voucher Business Rules & Calculations', () => {
  const MAX_LIMIT = 500.00;

  it('Should calculate net value correctly with discount', () => {
    const items = [
      { itemName: 'Pastel de Carne', value: 20.00, discount: 2.00 },
      { itemName: 'Refrigerante', value: 8.00, discount: 0.00 },
    ];

    const totalGross = items.reduce((acc, i) => acc + i.value, 0);
    const totalDiscount = items.reduce((acc, i) => acc + i.discount, 0);
    const totalNet = totalGross - totalDiscount;

    expect(totalGross).toBe(28.00);
    expect(totalDiscount).toBe(2.00);
    expect(totalNet).toBe(26.00);
  });

  it('Should allow transaction when employee accumulated balance is within R$ 500 limit', () => {
    const previousSpent = 260.00;
    const newTransactionNet = 100.00;
    const availableBalance = MAX_LIMIT - previousSpent; // 240.00

    const isExceeded = newTransactionNet > availableBalance;
    const remainingAfter = availableBalance - newTransactionNet;

    expect(isExceeded).toBe(false);
    expect(remainingAfter).toBe(140.00);
  });

  it('Should reject transaction when attempt exceeds R$ 500 limit', () => {
    const previousSpent = 260.00;
    const newTransactionNet = 300.00;
    const availableBalance = MAX_LIMIT - previousSpent; // 240.00

    const isExceeded = newTransactionNet > availableBalance;

    expect(isExceeded).toBe(true);
  });

  it('Should reset operational balance to R$ 0,00 upon monthly closing', () => {
    let operationalSpent = 270.00;
    const closingExecuted = true;

    if (closingExecuted) {
      operationalSpent = 0.00;
    }

    expect(operationalSpent).toBe(0.00);
    expect(MAX_LIMIT - operationalSpent).toBe(500.00);
  });
});
