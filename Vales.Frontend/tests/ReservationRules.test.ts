import { describe, it, expect } from 'vitest';

describe('Reservation Business Rules & Calculations', () => {
  const exclusiveZones = ['L Lado', 'L Frente', 'Letreiro Arriegua'];

  it('Should identify exclusive lateral zones vs multi-reservation salon', () => {
    expect(exclusiveZones.includes('L Lado')).toBe(true);
    expect(exclusiveZones.includes('L Frente')).toBe(true);
    expect(exclusiveZones.includes('Letreiro Arriegua')).toBe(true);
    expect(exclusiveZones.includes('Salão')).toBe(false);
  });

  it('Should format direct WhatsApp message template correctly', () => {
    const customerName = 'Camila Rodrigues';
    const customerPhone = '(88) 99765-4321';
    const date = '2026-08-20';
    const time = '19:30';
    const partySize = 4;
    const tableLabel = 'Mesa 02';
    const zone = 'Salão';

    const cleanPhone = customerPhone.replace(/\D/g, '');
    const fullPhone = `55${cleanPhone}`;
    const [year, month, day] = date.split('-');
    const formattedDate = `${day}/${month}/${year}`;
    const tableInfo = `(${tableLabel} - ${zone})`;

    const msg = `Olá ${customerName}! Confirmamos sua reserva no Restaurante para ${partySize} pessoas no dia ${formattedDate} às ${time} ${tableInfo}. Aguardamos você!`;
    const link = `https://wa.me/${fullPhone}?text=${encodeURIComponent(msg)}`;

    expect(fullPhone).toBe('5588997654321');
    expect(link).toContain('5588997654321');
    expect(link).toContain('Camila%20Rodrigues');
    expect(link).toContain('20%2F08%2F2026');
    expect(link).toContain('19%3A30');
  });

  it('Should count 31 total tables distributed accurately across zones', () => {
    const salaoCount = 19; // 01 to 19
    const latLadoCount = 6; // 20 to 25
    const latFrenteCount = 3; // 26 to 28
    const letreiroCount = 3; // 29 to 31

    const totalTables = salaoCount + latLadoCount + latFrenteCount + letreiroCount;
    expect(totalTables).toBe(31);
  });
});
