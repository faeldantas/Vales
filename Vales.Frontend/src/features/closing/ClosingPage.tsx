import React, { useEffect, useState } from 'react';
import { closingService } from '../../services/closingService';
import { Closing, ClosingPreview, ExecuteClosingRequest } from '../../types';
import { getErrorMessage } from '../../services/api';
import { useAuth } from '../../contexts/AuthContext';
import { exportPreviewPayrollToCSV, exportHistoricalClosingToCSV } from '../../utils/exportPayroll';
import {
  CalendarCheck,
  CheckCircle2,
  AlertCircle,
  Clock,
  History,
  DollarSign,
  Users,
  Receipt,
  X,
  Eye,
  AlertTriangle,
  Calendar,
  Wallet,
  FileSpreadsheet,
  Download,
  TrendingDown
} from 'lucide-react';

export const ClosingPage: React.FC = () => {
  const [preview, setPreview] = useState<ClosingPreview | null>(null);
  const [closingsHistory, setClosingsHistory] = useState<Closing[]>([]);
  const [isLoadingPreview, setIsLoadingPreview] = useState(true);
  const [isLoadingHistory, setIsLoadingHistory] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [successMessage, setSuccessMessage] = useState<string | null>(null);

  // Execution Modal
  const [isExecuteOpen, setIsExecuteOpen] = useState(false);
  const [isSubmitting, setIsSubmitting] = useState(false);
  const [closingNotes, setClosingNotes] = useState('');
  const [executeError, setExecuteError] = useState<string | null>(null);

  // Detail Modal
  const [selectedClosing, setSelectedClosing] = useState<Closing | null>(null);
  const [isLoadingDetail, setIsLoadingDetail] = useState(false);

  const { hasPermission } = useAuth();

  useEffect(() => {
    loadPreview();
    loadHistory();
  }, []);

  const loadPreview = async () => {
    setIsLoadingPreview(true);
    try {
      const data = await closingService.getCurrentPreview();
      setPreview(data);
    } catch (err) {
      setError(getErrorMessage(err));
    } finally {
      setIsLoadingPreview(false);
    }
  };

  const loadHistory = async () => {
    setIsLoadingHistory(true);
    try {
      const data = await closingService.getPaged(1, 20);
      setClosingsHistory(data.items);
    } catch (err) {
      console.error(err);
    } finally {
      setIsLoadingHistory(false);
    }
  };

  const handleOpenExecute = () => {
    setClosingNotes('');
    setExecuteError(null);
    setIsExecuteOpen(true);
  };

  const handleExecuteSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!preview) return;

    setIsSubmitting(true);
    setExecuteError(null);
    try {
      const request: ExecuteClosingRequest = {
        year: preview.year,
        month: preview.month,
        notes: closingNotes.trim() || undefined
      };
      await closingService.executeClosing(request);
      setIsExecuteOpen(false);
      setSuccessMessage(`Fechamento da folha da competência ${preview.month}/${preview.year} executado com sucesso! Vales consolidados e saldos reinicializados para R$ 0,00.`);
      loadPreview();
      loadHistory();
      setTimeout(() => setSuccessMessage(null), 5000);
    } catch (err) {
      setExecuteError(getErrorMessage(err));
    } finally {
      setIsSubmitting(false);
    }
  };

  const handleViewDetail = async (closingId: string) => {
    setIsLoadingDetail(true);
    try {
      const data = await closingService.getById(closingId);
      setSelectedClosing(data);
    } catch (err) {
      setError(getErrorMessage(err));
    } finally {
      setIsLoadingDetail(false);
    }
  };

  const handleExportPreview = () => {
    if (preview) {
      exportPreviewPayrollToCSV(preview);
    }
  };

  const handleExportHistorical = (closing: Closing) => {
    exportHistoricalClosingToCSV(closing);
  };

  const formatCurrency = (val: number) => {
    return new Intl.NumberFormat('pt-BR', { style: 'currency', currency: 'BRL' }).format(val);
  };

  const formatDate = (dateStr: string) => {
    return new Date(dateStr).toLocaleString('pt-BR', {
      day: '2-digit',
      month: '2-digit',
      year: 'numeric',
      hour: '2-digit',
      minute: '2-digit'
    });
  };

  const monthNames = [
    'Janeiro', 'Fevereiro', 'Março', 'Abril', 'Maio', 'Junho',
    'Julho', 'Agosto', 'Setembro', 'Outubro', 'Novembro', 'Dezembro'
  ];

  return (
    <div>
      {/* Header */}
      <div style={{ display: 'flex', alignItems: 'center', justifyContent: 'space-between', marginBottom: '24px', flexWrap: 'wrap', gap: '16px' }}>
        <div>
          <h2>Fechamento & Folha de Pagamento Geral</h2>
          <p style={{ color: 'var(--text-muted)', fontSize: '0.875rem' }}>
            Consolidação de salários de todos os funcionários: Quinzena no <strong>Dia 20 (50%)</strong> e Pagamento Final no <strong>Dia 05</strong> (50% menos vales)
          </p>
        </div>
        <div style={{ display: 'flex', gap: '10px', flexWrap: 'wrap' }}>
          {preview && preview.employees.length > 0 && (
            <button
              onClick={handleExportPreview}
              className="btn btn-outline"
              title="Baixar planilha da folha em formato CSV / Excel"
            >
              <FileSpreadsheet size={18} color="var(--success)" />
              <span>Exportar Planilha (Excel / CSV)</span>
            </button>
          )}

          {hasPermission('voucher.close') && preview && preview.employees.length > 0 && (
            <button onClick={handleOpenExecute} className="btn btn-primary">
              <CalendarCheck size={18} />
              <span>Executar Fechamento da Folha</span>
            </button>
          )}
        </div>
      </div>

      {successMessage && (
        <div className="alert alert-success">
          <CheckCircle2 size={18} />
          <span>{successMessage}</span>
        </div>
      )}

      {error && (
        <div className="alert alert-danger">
          <AlertCircle size={18} />
          <span>{error}</span>
        </div>
      )}

      {/* Current Period Preview Section */}
      <div className="card" style={{ marginBottom: '28px' }}>
        <div style={{ display: 'flex', alignItems: 'center', justifyContent: 'space-between', marginBottom: '20px', flexWrap: 'wrap', gap: '12px' }}>
          <div>
            <h3>Demonstrativo Geral da Folha — Competência Vigente</h3>
            <p style={{ color: 'var(--text-muted)', fontSize: '0.8rem' }}>
              Resumo financeiro completo com todos os funcionários ativos da empresa
            </p>
          </div>
          {preview && (
            <div style={{ display: 'flex', alignItems: 'center', gap: '8px' }}>
              <span className="badge badge-info" style={{ fontSize: '0.85rem', padding: '6px 12px' }}>
                {monthNames[preview.month - 1]} / {preview.year}
              </span>
              <span className="badge badge-success" style={{ fontSize: '0.8rem', padding: '6px 10px' }}>
                {preview.totalEmployeesCount} Funcionários Ativos
              </span>
            </div>
          )}
        </div>

        {isLoadingPreview ? (
          <div style={{ display: 'flex', justifyContent: 'center', padding: '36px' }}>
            <div className="spinner spinner-dark"></div>
          </div>
        ) : preview && preview.employees.length === 0 ? (
          <div className="empty-state" style={{ padding: '32px 16px' }}>
            <Users className="empty-state-icon" />
            <p style={{ fontWeight: 600, color: 'var(--text-primary)' }}>Nenhum funcionário ativo cadastrado no sistema.</p>
          </div>
        ) : preview ? (
          <>
            {/* Payment Summary KPIs Grid */}
            <div className="kpi-grid" style={{ marginBottom: '24px', gridTemplateColumns: 'repeat(auto-fit, minmax(210px, 1fr))' }}>
              <div className="kpi-card" style={{ padding: '16px' }}>
                <div className="kpi-info">
                  <h4>Folha Bruta Total</h4>
                  <div className="kpi-value currency" style={{ fontSize: '1.4rem' }}>
                    {formatCurrency(preview.totalBaseSalary)}
                  </div>
                  <p className="kpi-subtext">Soma dos salários base</p>
                </div>
                <div className="kpi-icon primary">
                  <DollarSign size={20} />
                </div>
              </div>

              <div className="kpi-card" style={{ padding: '16px' }}>
                <div className="kpi-info">
                  <h4>Quinzena (Dia 20)</h4>
                  <div className="kpi-value currency" style={{ color: 'var(--accent)', fontSize: '1.4rem' }}>
                    {formatCurrency(preview.totalAdvanceAmount)}
                  </div>
                  <p className="kpi-subtext">50% pago no Dia 20</p>
                </div>
                <div className="kpi-icon accent">
                  <Calendar size={20} />
                </div>
              </div>

              <div className="kpi-card" style={{ padding: '16px' }}>
                <div className="kpi-info">
                  <h4>Desconto Vales</h4>
                  <div className="kpi-value currency" style={{ color: 'var(--danger)', fontSize: '1.4rem' }}>
                    - {formatCurrency(preview.totalAmountToDeduct)}
                  </div>
                  <p className="kpi-subtext">{preview.totalEmployeesWithDeductionsCount} com vales ({preview.totalVouchersCount} total)</p>
                </div>
                <div className="kpi-icon warning">
                  <Receipt size={20} />
                </div>
              </div>

              <div className="kpi-card" style={{ padding: '16px' }}>
                <div className="kpi-info">
                  <h4>A Pagar no Dia 05</h4>
                  <div className="kpi-value currency" style={{ color: 'var(--success)', fontSize: '1.4rem' }}>
                    {formatCurrency(preview.totalFinalPaymentAmount)}
                  </div>
                  <p className="kpi-subtext">Quinzena menos vales</p>
                </div>
                <div className="kpi-icon success">
                  <Wallet size={20} />
                </div>
              </div>

              <div className="kpi-card" style={{ padding: '16px' }}>
                <div className="kpi-info">
                  <h4>Total Líquido Folha</h4>
                  <div className="kpi-value currency" style={{ color: 'var(--primary)', fontSize: '1.4rem' }}>
                    {formatCurrency(preview.totalNetPayroll)}
                  </div>
                  <p className="kpi-subtext">Quinzena + Dia 05</p>
                </div>
                <div className="kpi-icon primary">
                  <Users size={20} />
                </div>
              </div>
            </div>

            {/* Complete Payroll Table */}
            <div className="table-container">
              <table className="table">
                <thead>
                  <tr>
                    <th>Funcionário</th>
                    <th>Cargo</th>
                    <th>Telefone</th>
                    <th>Salário Base</th>
                    <th>Quinzena (Dia 20 - 50%)</th>
                    <th>Desconto de Vales</th>
                    <th>A Pagar no Dia 05</th>
                    <th>Total Líquido Mês</th>
                    <th>Status Vales</th>
                  </tr>
                </thead>
                <tbody>
                  {preview.employees.map((emp) => (
                    <tr key={emp.employeeId}>
                      <td>
                        <strong>{emp.employeeName}</strong>
                      </td>
                      <td>
                        <span className="badge badge-info">{emp.employeePosition}</span>
                      </td>
                      <td style={{ fontSize: '0.8rem', color: 'var(--text-muted)' }}>
                        {emp.employeePhone || '—'}
                      </td>
                      <td className="currency" style={{ fontWeight: 600 }}>
                        {formatCurrency(emp.baseSalary)}
                      </td>
                      <td className="currency" style={{ color: 'var(--accent)', fontWeight: 600 }}>
                        {formatCurrency(emp.advanceAmount)}
                      </td>
                      <td>
                        {emp.totalAmountToDeduct > 0 ? (
                          <div>
                            <span className="currency" style={{ color: 'var(--danger)', fontWeight: 600 }}>
                              - {formatCurrency(emp.totalAmountToDeduct)}
                            </span>
                            <span style={{ display: 'block', fontSize: '0.725rem', color: 'var(--text-muted)' }}>
                              ({emp.vouchersCount} vale{emp.vouchersCount === 1 ? '' : 's'})
                            </span>
                          </div>
                        ) : (
                          <span style={{ fontSize: '0.8rem', color: 'var(--text-subtle)' }}>
                            R$ 0,00 (Sem vales)
                          </span>
                        )}
                      </td>
                      <td>
                        <strong className="currency" style={{ fontSize: '0.95rem', color: 'var(--success-text)' }}>
                          {formatCurrency(emp.finalPaymentAmount)}
                        </strong>
                      </td>
                      <td className="currency" style={{ fontWeight: 700, color: 'var(--text-primary)' }}>
                        {formatCurrency(emp.totalNetSalary)}
                      </td>
                      <td>
                        {emp.totalAmountToDeduct > 0 ? (
                          <span className="badge badge-warning">A descontar</span>
                        ) : (
                          <span className="badge badge-success">Integral</span>
                        )}
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          </>
        ) : null}
      </div>

      {/* Closings History Section */}
      <div className="card">
        <div style={{ display: 'flex', alignItems: 'center', justifyContent: 'space-between', marginBottom: '18px', flexWrap: 'wrap', gap: '10px' }}>
          <div style={{ display: 'flex', alignItems: 'center', gap: '8px' }}>
            <History size={20} color="var(--text-muted)" />
            <div>
              <h3>Histórico de Fechamentos Anteriores</h3>
              <p style={{ color: 'var(--text-muted)', fontSize: '0.8rem' }}>Registros consolidados de folha preservados permanentemente</p>
            </div>
          </div>
        </div>

        {isLoadingHistory ? (
          <div style={{ display: 'flex', justifyContent: 'center', padding: '36px' }}>
            <div className="spinner spinner-dark"></div>
          </div>
        ) : closingsHistory.length === 0 ? (
          <div className="empty-state">
            <Clock className="empty-state-icon" />
            <p>Nenhum fechamento registrado anteriormente no histórico.</p>
          </div>
        ) : (
          <div className="table-container">
            <table className="table">
              <thead>
                <tr>
                  <th>Competência</th>
                  <th>Data de Execução</th>
                  <th>Responsável</th>
                  <th>Funcionários</th>
                  <th>Quinzena (Dia 20)</th>
                  <th>Vales Descontados</th>
                  <th>Pago no Dia 05</th>
                  <th>Observações</th>
                  <th style={{ textAlign: 'right' }}>Ações</th>
                </tr>
              </thead>
              <tbody>
                {closingsHistory.map((h) => (
                  <tr key={h.id}>
                    <td>
                      <strong>{monthNames[h.month - 1]} / {h.year}</strong>
                    </td>
                    <td style={{ fontSize: '0.825rem', color: 'var(--text-muted)' }}>
                      {formatDate(h.closingDate)}
                    </td>
                    <td>{h.closedByUserName}</td>
                    <td>{h.totalEmployeesCount} funcionário(s)</td>
                    <td className="currency" style={{ color: 'var(--accent)' }}>
                      {formatCurrency(h.totalAdvanceAmount || (h.totalEmployeesCount * 810))}
                    </td>
                    <td>
                      <strong className="currency" style={{ color: 'var(--danger)' }}>
                        - {formatCurrency(h.totalAmountDeducted)}
                      </strong>
                    </td>
                    <td>
                      <strong className="currency" style={{ color: 'var(--success-text)' }}>
                        {formatCurrency(h.totalFinalPaymentAmount || ((h.totalEmployeesCount * 810) - h.totalAmountDeducted))}
                      </strong>
                    </td>
                    <td style={{ fontSize: '0.8rem', color: 'var(--text-muted)' }}>
                      {h.notes || '—'}
                    </td>
                    <td style={{ textAlign: 'right' }}>
                      <div style={{ display: 'flex', justifyContent: 'flex-end', gap: '6px' }}>
                        <button
                          onClick={() => handleViewDetail(h.id)}
                          className="btn btn-outline btn-sm"
                          title="Visualizar detalhes do fechamento"
                        >
                          <Eye size={14} />
                          <span>Ver</span>
                        </button>
                      </div>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        )}
      </div>

      {/* Execute Closing Modal */}
      {isExecuteOpen && preview && (
        <div className="modal-backdrop">
          <div className="modal-content" style={{ maxWidth: '660px' }}>
            <div className="modal-header">
              <div style={{ display: 'flex', alignItems: 'center', gap: '8px' }}>
                <AlertTriangle size={20} color="var(--warning)" />
                <h3>Confirmar Fechamento da Folha — {monthNames[preview.month - 1]}/{preview.year}</h3>
              </div>
              <button onClick={() => setIsExecuteOpen(false)} className="btn btn-outline btn-sm" style={{ border: 'none' }}>
                <X size={18} />
              </button>
            </div>

            <form className="modal-form" onSubmit={handleExecuteSubmit}>
              <div className="modal-body">
                {executeError && (
                  <div className="alert alert-danger">
                    <AlertCircle size={18} />
                    <span>{executeError}</span>
                  </div>
                )}

                <div style={{
                  backgroundColor: 'var(--warning-light)',
                  border: '1px solid var(--warning-border)',
                  borderRadius: 'var(--radius-md)',
                  padding: '16px',
                  marginBottom: '18px'
                }}>
                  <h4 style={{ color: 'var(--warning-text)', fontSize: '0.9rem', marginBottom: '8px' }}>
                    Resumo Consolidado de Pagamento:
                  </h4>
                  <ul style={{ paddingLeft: '20px', fontSize: '0.825rem', color: 'var(--warning-text)', lineHeight: '1.6' }}>
                    <li><strong>Total de Funcionários</strong>: {preview.totalEmployeesCount} colaboradores na folha.</li>
                    <li><strong>Folha Bruta Total</strong>: {formatCurrency(preview.totalBaseSalary)}.</li>
                    <li><strong>Quinzena (Dia 20)</strong>: Total de <strong>{formatCurrency(preview.totalAdvanceAmount)}</strong> (50% do salário).</li>
                    <li><strong>Total Descontado em Vales</strong>: <strong>- {formatCurrency(preview.totalAmountToDeduct)}</strong> ({preview.totalVouchersCount} vales).</li>
                    <li><strong>Total Líquido a Pagar no Dia 05</strong>: <strong>{formatCurrency(preview.totalFinalPaymentAmount)}</strong>.</li>
                    <li>O saldo operacional de vales de todos os funcionários voltará para <strong>R$ 0,00</strong> para a próxima competência.</li>
                  </ul>
                </div>

                <div className="form-group">
                  <label className="form-label" htmlFor="closing-notes">Observações do Fechamento</label>
                  <input
                    id="closing-notes"
                    type="text"
                    className="form-input"
                    placeholder="Ex: Fechamento regular da folha referente ao dia 05"
                    value={closingNotes}
                    onChange={(e) => setClosingNotes(e.target.value)}
                  />
                </div>
              </div>

              <div className="modal-footer">
                <button type="button" onClick={() => setIsExecuteOpen(false)} className="btn btn-outline">
                  Cancelar
                </button>
                <button
                  type="submit"
                  className="btn btn-primary"
                  disabled={isSubmitting}
                >
                  {isSubmitting ? 'Executando...' : 'Confirmar e Consolidar Folha'}
                </button>
              </div>
            </form>
          </div>
        </div>
      )}

      {/* Detail Modal */}
      {selectedClosing && (
        <div className="modal-backdrop">
          <div className="modal-content" style={{ maxWidth: '780px' }}>
            <div className="modal-header">
              <div>
                <h3>Demonstrativo Fechado — {monthNames[selectedClosing.month - 1]} / {selectedClosing.year}</h3>
                <p style={{ fontSize: '0.75rem', color: 'var(--text-muted)' }}>Executado em {formatDate(selectedClosing.closingDate)} por {selectedClosing.closedByUserName}</p>
              </div>
              <div style={{ display: 'flex', gap: '8px', alignItems: 'center' }}>
                <button
                  onClick={() => handleExportHistorical(selectedClosing)}
                  className="btn btn-outline btn-sm"
                  title="Exportar este fechamento para planilha CSV / Excel"
                >
                  <FileSpreadsheet size={16} color="var(--success)" />
                  <span>Baixar Planilha</span>
                </button>
                <button onClick={() => setSelectedClosing(null)} className="btn btn-outline btn-sm" style={{ border: 'none' }}>
                  <X size={18} />
                </button>
              </div>
            </div>
            <div className="modal-body">
              <div style={{ display: 'grid', gridTemplateColumns: 'repeat(4, 1fr)', gap: '12px', marginBottom: '20px', fontSize: '0.85rem' }}>
                <div>
                  <span style={{ color: 'var(--text-muted)' }}>Funcionários:</span>
                  <div><strong>{selectedClosing.totalEmployeesCount}</strong></div>
                </div>
                <div>
                  <span style={{ color: 'var(--text-muted)' }}>Quinzena (Dia 20):</span>
                  <div><strong className="currency" style={{ color: 'var(--accent)' }}>{formatCurrency(selectedClosing.totalAdvanceAmount || (selectedClosing.totalEmployeesCount * 810))}</strong></div>
                </div>
                <div>
                  <span style={{ color: 'var(--text-muted)' }}>Vales Descontados:</span>
                  <div><strong className="currency" style={{ color: 'var(--danger)' }}>- {formatCurrency(selectedClosing.totalAmountDeducted)}</strong></div>
                </div>
                <div>
                  <span style={{ color: 'var(--text-muted)' }}>Pago no Dia 05:</span>
                  <div><strong className="currency" style={{ color: 'var(--success-text)', fontSize: '1.05rem' }}>{formatCurrency(selectedClosing.totalFinalPaymentAmount || ((selectedClosing.totalEmployeesCount * 810) - selectedClosing.totalAmountDeducted))}</strong></div>
                </div>
              </div>

              <h4 style={{ fontSize: '0.9rem', marginBottom: '10px' }}>Detalhamento Completo dos Colaboradores:</h4>
              <div className="table-container">
                <table className="table">
                  <thead>
                    <tr>
                      <th>Funcionário</th>
                      <th>Cargo</th>
                      <th>Salário Base</th>
                      <th>Quinzena (Dia 20)</th>
                      <th>Vales</th>
                      <th>Pago no Dia 05</th>
                      <th>Total Líquido</th>
                    </tr>
                  </thead>
                  <tbody>
                    {selectedClosing.items?.map((item) => (
                      <tr key={item.id}>
                        <td><strong>{item.employeeName}</strong></td>
                        <td><span className="badge badge-info">{item.employeePosition}</span></td>
                        <td className="currency">{formatCurrency(item.baseSalary || 1620)}</td>
                        <td className="currency" style={{ color: 'var(--accent)' }}>{formatCurrency(item.advanceAmount || 810)}</td>
                        <td className="currency" style={{ color: item.totalAmount > 0 ? 'var(--danger)' : 'var(--text-muted)' }}>
                          {item.totalAmount > 0 ? `- ${formatCurrency(item.totalAmount)}` : 'R$ 0,00'}
                        </td>
                        <td><strong className="currency" style={{ color: 'var(--success-text)' }}>{formatCurrency(item.finalPaymentAmount || ((item.advanceAmount || 810) - item.totalAmount))}</strong></td>
                        <td className="currency" style={{ fontWeight: 700 }}>
                          {formatCurrency(item.totalNetSalary || ((item.advanceAmount || 810) + (item.finalPaymentAmount || ((item.advanceAmount || 810) - item.totalAmount))))}
                        </td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              </div>
            </div>
            <div className="modal-footer">
              <button onClick={() => setSelectedClosing(null)} className="btn btn-primary">
                Fechar
              </button>
            </div>
          </div>
        </div>
      )}
    </div>
  );
};
