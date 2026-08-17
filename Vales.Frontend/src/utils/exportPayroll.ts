import { ClosingPreview, Closing, ClosingEmployeePreview, ClosingItem } from '../types';

const monthNames = [
  'Janeiro', 'Fevereiro', 'Março', 'Abril', 'Maio', 'Junho',
  'Julho', 'Agosto', 'Setembro', 'Outubro', 'Novembro', 'Dezembro'
];

export function exportPreviewPayrollToCSV(preview: ClosingPreview): void {
  const monthName = monthNames[preview.month - 1];
  const filename = `Folha_Pagamento_${monthName}_${preview.year}.csv`;

  const headers = [
    'Competência',
    'Nome do Funcionário',
    'Cargo',
    'Telefone',
    'Salário Base (R$)',
    'Quinzena Dia 20 - 50% (R$)',
    'Desconto Vales (R$)',
    'Qtd. Vales',
    'A Pagar Dia 05 (R$)',
    'Total Líquido Mês (R$)'
  ];

  const rows = preview.employees.map((emp: ClosingEmployeePreview) => [
    `"${monthName}/${preview.year}"`,
    `"${emp.employeeName}"`,
    `"${emp.employeePosition}"`,
    `"${emp.employeePhone || '—'}"`,
    emp.baseSalary.toFixed(2).replace('.', ','),
    emp.advanceAmount.toFixed(2).replace('.', ','),
    emp.totalAmountToDeduct.toFixed(2).replace('.', ','),
    emp.vouchersCount.toString(),
    emp.finalPaymentAmount.toFixed(2).replace('.', ','),
    emp.totalNetSalary.toFixed(2).replace('.', ',')
  ]);

  // Summary row at the bottom
  const summaryRow = [
    `"TOTAL GERAL DA FOLHA"`,
    `"${preview.totalEmployeesCount} Funcionários"`,
    `"—"`,
    `"—"`,
    preview.totalBaseSalary.toFixed(2).replace('.', ','),
    preview.totalAdvanceAmount.toFixed(2).replace('.', ','),
    preview.totalAmountToDeduct.toFixed(2).replace('.', ','),
    preview.totalVouchersCount.toString(),
    preview.totalFinalPaymentAmount.toFixed(2).replace('.', ','),
    preview.totalNetPayroll.toFixed(2).replace('.', ',')
  ];

  downloadCSV(filename, headers, rows, summaryRow);
}

export function exportHistoricalClosingToCSV(closing: Closing): void {
  const monthName = monthNames[closing.month - 1];
  const filename = `Fechamento_Consolidado_${monthName}_${closing.year}.csv`;

  const headers = [
    'Competência',
    'Nome do Funcionário',
    'Cargo',
    'Telefone',
    'Salário Base (R$)',
    'Quinzena Dia 20 (R$)',
    'Desconto Vales (R$)',
    'Qtd. Vales',
    'Pago Dia 05 (R$)',
    'Total Líquido (R$)'
  ];

  const rows = (closing.items || []).map((item: ClosingItem) => {
    const baseSalary = item.baseSalary || 1620.00;
    const advanceAmount = item.advanceAmount || (baseSalary / 2);
    const finalPayment = item.finalPaymentAmount || Math.max(0, advanceAmount - item.totalAmount);
    const netSalary = item.totalNetSalary || (advanceAmount + finalPayment);

    return [
      `"${monthName}/${closing.year}"`,
      `"${item.employeeName}"`,
      `"${item.employeePosition}"`,
      `"${item.employeePhone || '—'}"`,
      baseSalary.toFixed(2).replace('.', ','),
      advanceAmount.toFixed(2).replace('.', ','),
      item.totalAmount.toFixed(2).replace('.', ','),
      item.vouchersCount.toString(),
      finalPayment.toFixed(2).replace('.', ','),
      netSalary.toFixed(2).replace('.', ',')
    ];
  });

  const totalBase = closing.totalBaseSalary || (closing.items || []).reduce((acc, i) => acc + (i.baseSalary || 1620), 0);
  const totalAdvance = closing.totalAdvanceAmount || (closing.totalEmployeesCount * 810);
  const totalDeducted = closing.totalAmountDeducted;
  const totalFinal = closing.totalFinalPaymentAmount || (totalAdvance - totalDeducted);
  const totalNet = closing.totalNetPayroll || (totalAdvance + totalFinal);
  const totalVouchers = (closing.items || []).reduce((acc, i) => acc + i.vouchersCount, 0);

  const summaryRow = [
    `"TOTAL CONSOLIDADO"`,
    `"${closing.totalEmployeesCount} Funcionários"`,
    `"Fechado por: ${closing.closedByUserName}"`,
    `"—"`,
    totalBase.toFixed(2).replace('.', ','),
    totalAdvance.toFixed(2).replace('.', ','),
    totalDeducted.toFixed(2).replace('.', ','),
    totalVouchers.toString(),
    totalFinal.toFixed(2).replace('.', ','),
    totalNet.toFixed(2).replace('.', ',')
  ];

  downloadCSV(filename, headers, rows, summaryRow);
}

function downloadCSV(filename: string, headers: string[], rows: string[][], summaryRow?: string[]): void {
  // Semicolon separator for Brazilian Excel locale, with UTF-8 BOM
  const BOM = '\uFEFF';
  const csvContent = [
    headers.join(';'),
    ...rows.map(r => r.join(';')),
    ...(summaryRow ? ['', summaryRow.join(';')] : [])
  ].join('\r\n');

  const blob = new Blob([BOM + csvContent], { type: 'text/csv;charset=utf-8;' });
  const url = URL.createObjectURL(blob);
  const link = document.createElement('a');
  link.setAttribute('href', url);
  link.setAttribute('download', filename);
  document.body.appendChild(link);
  link.click();
  document.body.removeChild(link);
  URL.revokeObjectURL(url);
}
