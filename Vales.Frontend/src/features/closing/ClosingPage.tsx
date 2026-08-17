import React, { useEffect, useState } from 'react';
import { closingService } from '../../services/closingService';
import { Closing, ClosingPreview, ExecuteClosingRequest } from '../../types';
import { getErrorMessage } from '../../services/api';
import { useAuth } from '../../contexts/AuthContext';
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
  AlertTriangle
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
      setSuccessMessage(`Fechamento da competência ${preview.month}/${preview.year} executado com sucesso! Os saldos operacionais dos funcionários foram zerados.`);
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
          <h2>Fechamento Mensal de Folha (Dia 5)</h2>
          <p style={{ color: 'var(--text-muted)', fontSize: '0.875rem' }}>
            Consolidação do consumo para desconto em folha e reinicialização obrigatória de saldos operacionais para R$ 0,00
          </p>
        </div>
        {hasPermission('voucher.close') && preview && preview.totalVouchersCount > 0 && (
          <button onClick={handleOpenExecute} className="btn btn-primary">
            <CalendarCheck size={18} />
            <span>Executar Fechamento do Período</span>
          </button>
        )}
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
            <h3>Competência Vigente em Aberto</h3>
            <p style={{ color: 'var(--text-muted)', fontSize: '0.8rem' }}>
              Vales acumulados que serão fechados e descontados no pagamento
            </p>
          </div>
          {preview && (
            <span className="badge badge-info" style={{ fontSize: '0.85rem', padding: '6px 12px' }}>
              {monthNames[preview.month - 1]} / {preview.year}
            </span>
          )}
        </div>

        {isLoadingPreview ? (
          <div style={{ display: 'flex', justifyContent: 'center', padding: '36px' }}>
            <div className="spinner spinner-dark"></div>
          </div>
        ) : preview && preview.totalVouchersCount === 0 ? (
          <div className="empty-state" style={{ padding: '32px 16px' }}>
            <CheckCircle2 className="empty-state-icon" style={{ color: 'var(--success)' }} />
            <p style={{ fontWeight: 600, color: 'var(--text-primary)' }}>Não há vales em aberto para fechamento no período atual.</p>
            <p style={{ fontSize: '0.8rem', color: 'var(--text-muted)' }}>Todos os consumos estão em dia ou o período acabou de ser fechado.</p>
          </div>
        ) : preview ? (
          <>
            <div className="kpi-grid" style={{ marginBottom: '20px' }}>
              <div className="kpi-card" style={{ padding: '16px' }}>
                <div className="kpi-info">
                  <h4>Total Previsto para Desconto</h4>
                  <div className="kpi-value currency" style={{ color: 'var(--danger)', fontSize: '1.5rem' }}>
                    {formatCurrency(preview.totalAmountToDeduct)}
                  </div>
                </div>
                <div className="kpi-icon warning">
                  <DollarSign size={20} />
                </div>
              </div>

              <div className="kpi-card" style={{ padding: '16px' }}>
                <div className="kpi-info">
                  <h4>Funcionários Envolvidos</h4>
                  <div className="kpi-value" style={{ fontSize: '1.5rem' }}>
                    {preview.totalEmployeesCount}
                  </div>
                </div>
                <div className="kpi-icon primary">
                  <Users size={20} />
                </div>
              </div>

              <div className="kpi-card" style={{ padding: '16px' }}>
                <div className="kpi-info">
                  <h4>Vales a Fechar</h4>
                  <div className="kpi-value" style={{ fontSize: '1.5rem' }}>
                    {preview.totalVouchersCount}
                  </div>
                </div>
                <div className="kpi-icon accent">
                  <Receipt size={20} />
                </div>
              </div>
            </div>

            <div className="table-container">
              <table className="table">
                <thead>
                  <tr>
                    <th>Funcionário</th>
                    <th>Cargo</th>
                    <th>Qtd. Vales</th>
                    <th>Total a Descontar em Folha</th>
                    <th>Saldo Pós-Fechamento</th>
                  </tr>
                </thead>
                <tbody>
                  {preview.employees.map((emp) => (
                    <tr key={emp.employeeId}>
                      <td><strong>{emp.employeeName}</strong></td>
                      <td><span className="badge badge-info">{emp.employeePosition}</span></td>
                      <td>{emp.vouchersCount} vale(s)</td>
                      <td>
                        <strong className="currency" style={{ color: 'var(--danger)' }}>
                          {formatCurrency(emp.totalAmountToDeduct)}
                        </strong>
                      </td>
                      <td>
                        <span className="badge badge-success">R$ 0,00 (Reset)</span>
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
        <div style={{ display: 'flex', alignItems: 'center', gap: '8px', marginBottom: '18px' }}>
          <History size={20} color="var(--text-muted)" />
          <div>
            <h3>Histórico de Fechamentos Anteriores</h3>
            <p style={{ color: 'var(--text-muted)', fontSize: '0.8rem' }}>Registros de auditoria preservados permanentemente</p>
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
                  <th>Total Descontado</th>
                  <th>Observações</th>
                  <th style={{ textAlign: 'right' }}>Detalhes</th>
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
                    <td>
                      <strong className="currency">{formatCurrency(h.totalAmountDeducted)}</strong>
                    </td>
                    <td style={{ fontSize: '0.8rem', color: 'var(--text-muted)' }}>
                      {h.notes || '—'}
                    </td>
                    <td style={{ textAlign: 'right' }}>
                      <button
                        onClick={() => handleViewDetail(h.id)}
                        className="btn btn-outline btn-sm"
                        title="Visualizar itens fechados"
                      >
                        <Eye size={14} />
                        <span>Ver Detalhes</span>
                      </button>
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
          <div className="modal-content">
            <div className="modal-header">
              <div style={{ display: 'flex', alignItems: 'center', gap: '8px' }}>
                <AlertTriangle size={20} color="var(--warning)" />
                <h3>Confirmar Fechamento Mensal</h3>
              </div>
              <button onClick={() => setIsExecuteOpen(false)} className="btn btn-outline btn-sm" style={{ border: 'none' }}>
                <X size={18} />
              </button>
            </div>

            <form onSubmit={handleExecuteSubmit}>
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
                  <h4 style={{ color: 'var(--warning-text)', fontSize: '0.9rem', marginBottom: '6px' }}>
                    Atenção à Regra de Negócio:
                  </h4>
                  <ul style={{ paddingLeft: '20px', fontSize: '0.825rem', color: 'var(--warning-text)', lineHeight: '1.6' }}>
                    <li>Todos os <strong>{preview.totalVouchersCount} vales abertos</strong> serão consolidados no fechamento de <strong>{monthNames[preview.month - 1]}/{preview.year}</strong>.</li>
                    <li>O valor total de <strong>{formatCurrency(preview.totalAmountToDeduct)}</strong> será lançado como desconto na folha de pagamento.</li>
                    <li>O saldo operacional de todos os <strong>{preview.totalEmployeesCount} funcionários voltará obrigatoriamente para R$ 0,00</strong> para o próximo ciclo.</li>
                  </ul>
                </div>

                <div className="form-group">
                  <label className="form-label" htmlFor="closing-notes">Observações do Fechamento</label>
                  <input
                    id="closing-notes"
                    type="text"
                    className="form-input"
                    placeholder="Ex: Fechamento regular referente à folha do dia 05"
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
                  {isSubmitting ? 'Executando...' : 'Confirmar e Resetar Saldos'}
                </button>
              </div>
            </form>
          </div>
        </div>
      )}

      {/* Detail Modal */}
      {selectedClosing && (
        <div className="modal-backdrop">
          <div className="modal-content" style={{ maxWidth: '640px' }}>
            <div className="modal-header">
              <h3>Detalhes do Fechamento — {monthNames[selectedClosing.month - 1]} / {selectedClosing.year}</h3>
              <button onClick={() => setSelectedClosing(null)} className="btn btn-outline btn-sm" style={{ border: 'none' }}>
                <X size={18} />
              </button>
            </div>
            <div className="modal-body">
              <div style={{ display: 'grid', gridTemplateColumns: 'repeat(2, 1fr)', gap: '12px', marginBottom: '20px', fontSize: '0.85rem' }}>
                <div>
                  <span style={{ color: 'var(--text-muted)' }}>Executado em:</span>
                  <div><strong>{formatDate(selectedClosing.closingDate)}</strong></div>
                </div>
                <div>
                  <span style={{ color: 'var(--text-muted)' }}>Responsável:</span>
                  <div><strong>{selectedClosing.closedByUserName}</strong></div>
                </div>
                <div>
                  <span style={{ color: 'var(--text-muted)' }}>Total Consolidado:</span>
                  <div><strong className="currency" style={{ color: 'var(--danger)', fontSize: '1.1rem' }}>{formatCurrency(selectedClosing.totalAmountDeducted)}</strong></div>
                </div>
                <div>
                  <span style={{ color: 'var(--text-muted)' }}>Funcionários:</span>
                  <div><strong>{selectedClosing.totalEmployeesCount}</strong></div>
                </div>
              </div>

              <h4 style={{ fontSize: '0.9rem', marginBottom: '10px' }}>Descontos Aplicados por Funcionário:</h4>
              <div className="table-container">
                <table className="table">
                  <thead>
                    <tr>
                      <th>Funcionário</th>
                      <th>Cargo</th>
                      <th>Qtd. Vales</th>
                      <th>Valor Descontado</th>
                    </tr>
                  </thead>
                  <tbody>
                    {selectedClosing.items?.map((item) => (
                      <tr key={item.id}>
                        <td><strong>{item.employeeName}</strong></td>
                        <td><span className="badge badge-info">{item.employeePosition}</span></td>
                        <td>{item.vouchersCount}</td>
                        <td><strong className="currency">{formatCurrency(item.totalAmount)}</strong></td>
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
