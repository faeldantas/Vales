import React, { useEffect, useState } from 'react';
import { voucherService, VoucherFilterParams } from '../../services/voucherService';
import { employeeService } from '../../services/employeeService';
import { Voucher, Employee, VoucherItemRequest, EmployeeBalance } from '../../types';
import { getErrorMessage } from '../../services/api';
import { useAuth } from '../../contexts/AuthContext';
import {
  Receipt,
  Plus,
  Search,
  X,
  Trash2,
  AlertCircle,
  CheckCircle2,
  CreditCard,
  AlertTriangle,
  FileText
} from 'lucide-react';

export const VouchersPage: React.FC = () => {
  const [vouchers, setVouchers] = useState<Voucher[]>([]);
  const [employees, setEmployees] = useState<Employee[]>([]);
  const [totalCount, setTotalCount] = useState(0);
  const [page, setPage] = useState(1);
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [successMessage, setSuccessMessage] = useState<string | null>(null);

  // Filters
  const [selectedEmployeeFilter, setSelectedEmployeeFilter] = useState('');
  const [isClosedFilter, setIsClosedFilter] = useState<boolean | undefined>(undefined);

  // Create Modal State
  const [isCreateOpen, setIsCreateOpen] = useState(false);
  const [isSubmitting, setIsSubmitting] = useState(false);
  const [createEmployeeId, setCreateEmployeeId] = useState('');
  const [createNotes, setCreateNotes] = useState('');
  const [selectedEmployeeBalance, setSelectedEmployeeBalance] = useState<EmployeeBalance | null>(null);
  const [items, setItems] = useState<VoucherItemRequest[]>([
    { itemName: '', description: '', value: 0, discount: 0 }
  ]);
  const [modalError, setModalError] = useState<string | null>(null);

  const { hasPermission } = useAuth();

  useEffect(() => {
    loadEmployees();
  }, []);

  useEffect(() => {
    loadVouchers();
  }, [page, selectedEmployeeFilter, isClosedFilter]);

  const loadEmployees = async () => {
    try {
      const res = await employeeService.getPaged({ pageSize: 100, activeOnly: true });
      setEmployees(res.items);
    } catch (err) {
      console.error(err);
    }
  };

  const loadVouchers = async () => {
    setIsLoading(true);
    setError(null);
    try {
      const params: VoucherFilterParams = {
        page,
        pageSize: 10,
        employeeId: selectedEmployeeFilter || undefined,
        isClosed: isClosedFilter
      };
      const res = await voucherService.getPaged(params);
      setVouchers(res.items);
      setTotalCount(res.totalCount);
    } catch (err) {
      setError(getErrorMessage(err));
    } finally {
      setIsLoading(false);
    }
  };

  const handleOpenCreate = () => {
    setCreateEmployeeId(employees.length > 0 ? employees[0].id : '');
    setCreateNotes('');
    setItems([{ itemName: '', description: '', value: 0, discount: 0 }]);
    setModalError(null);
    setIsCreateOpen(true);

    if (employees.length > 0) {
      fetchEmployeeBalance(employees[0].id);
    }
  };

  const handleEmployeeChange = (empId: string) => {
    setCreateEmployeeId(empId);
    if (empId) {
      fetchEmployeeBalance(empId);
    } else {
      setSelectedEmployeeBalance(null);
    }
  };

  const fetchEmployeeBalance = async (empId: string) => {
    try {
      const bal = await employeeService.getBalance(empId);
      setSelectedEmployeeBalance(bal);
    } catch (err) {
      console.error(err);
    }
  };

  const handleAddItem = () => {
    setItems([...items, { itemName: '', description: '', value: 0, discount: 0 }]);
  };

  const handleRemoveItem = (index: number) => {
    if (items.length <= 1) return;
    setItems(items.filter((_, idx) => idx !== index));
  };

  const handleItemChange = (index: number, field: keyof VoucherItemRequest, value: string | number) => {
    const updated = [...items];
    updated[index] = {
      ...updated[index],
      [field]: field === 'value' || field === 'discount' ? Number(value) || 0 : value
    };
    setItems(updated);
  };

  // Calculations for current form
  const totalGross = items.reduce((acc, item) => acc + (Number(item.value) || 0), 0);
  const totalDiscount = items.reduce((acc, item) => acc + (Number(item.discount) || 0), 0);
  const totalNet = totalGross - totalDiscount;

  const currentAvailable = selectedEmployeeBalance ? selectedEmployeeBalance.availableBalance : 500;
  const isLimitExceeded = totalNet > currentAvailable;
  const remainingAfterPurchase = currentAvailable - totalNet;

  const handleCreateSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!createEmployeeId) {
      setModalError('Por favor, selecione um funcionário.');
      return;
    }

    if (items.some(i => !i.itemName.trim() || i.value <= 0)) {
      setModalError('Todos os itens devem possuir nome e valor maior que zero.');
      return;
    }

    if (items.some(i => i.discount >= i.value)) {
      setModalError('O desconto não pode ser igual ou superior ao valor do item.');
      return;
    }

    if (isLimitExceeded) {
      setModalError(`Limite do vale excedido. Disponível: R$ ${currentAvailable.toFixed(2)}.`);
      return;
    }

    setIsSubmitting(true);
    setModalError(null);
    try {
      await voucherService.create({
        employeeId: createEmployeeId,
        notes: createNotes.trim() || undefined,
        items
      });
      setIsCreateOpen(false);
      setSuccessMessage('Vale lançado com sucesso!');
      loadVouchers();
      setTimeout(() => setSuccessMessage(null), 4000);
    } catch (err) {
      setModalError(getErrorMessage(err));
    } finally {
      setIsSubmitting(false);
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

  return (
    <div>
      {/* Header */}
      <div style={{ display: 'flex', alignItems: 'center', justifyContent: 'space-between', marginBottom: '24px', flexWrap: 'wrap', gap: '16px' }}>
        <div>
          <h2>Lançamentos de Vale</h2>
          <p style={{ color: 'var(--text-muted)', fontSize: '0.875rem' }}>
            Registro e acompanhamento de consumo com limite mensal de até R$ 500,00 por funcionário
          </p>
        </div>
        {hasPermission('voucher.create') && (
          <button onClick={handleOpenCreate} className="btn btn-primary">
            <Plus size={18} />
            <span>Emitir Novo Vale</span>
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

      {/* Filters */}
      <div className="card" style={{ marginBottom: '20px', padding: '16px 20px' }}>
        <div style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fit, minmax(220px, 1fr))', gap: '16px', alignItems: 'flex-end' }}>
          <div>
            <label className="form-label" style={{ fontSize: '0.75rem' }}>Filtrar por Funcionário</label>
            <select
              className="form-select"
              value={selectedEmployeeFilter}
              onChange={(e) => { setSelectedEmployeeFilter(e.target.value); setPage(1); }}
            >
              <option value="">Todos os Funcionários</option>
              {employees.map((emp) => (
                <option key={emp.id} value={emp.id}>{emp.name} ({emp.position})</option>
              ))}
            </select>
          </div>

          <div>
            <label className="form-label" style={{ fontSize: '0.75rem' }}>Status de Fechamento</label>
            <select
              className="form-select"
              value={isClosedFilter === undefined ? '' : isClosedFilter ? 'true' : 'false'}
              onChange={(e) => {
                const val = e.target.value;
                setIsClosedFilter(val === '' ? undefined : val === 'true');
                setPage(1);
              }}
            >
              <option value="">Todos os Status</option>
              <option value="false">Em Aberto (Período Vigente)</option>
              <option value="true">Fechados</option>
            </select>
          </div>
        </div>
      </div>

      {/* Table */}
      <div className="card" style={{ padding: '0', overflow: 'hidden' }}>
        {isLoading ? (
          <div style={{ display: 'flex', justifyContent: 'center', padding: '48px' }}>
            <div className="spinner spinner-dark"></div>
          </div>
        ) : vouchers.length === 0 ? (
          <div className="empty-state">
            <Receipt className="empty-state-icon" />
            <p>Nenhum lançamento de vale encontrado.</p>
          </div>
        ) : (
          <div className="table-container" style={{ border: 'none', borderRadius: '0' }}>
            <table className="table">
              <thead>
                <tr>
                  <th>Data / Hora</th>
                  <th>Funcionário</th>
                  <th>Cargo</th>
                  <th>Itens Consumidos</th>
                  <th>Total Bruto</th>
                  <th>Desconto</th>
                  <th>Valor Líquido</th>
                  <th>Observações</th>
                  <th>Status</th>
                </tr>
              </thead>
              <tbody>
                {vouchers.map((v) => (
                  <tr key={v.id}>
                    <td style={{ fontSize: '0.825rem', color: 'var(--text-muted)' }}>
                      {formatDate(v.issueDate)}
                    </td>
                    <td>
                      <strong>{v.employeeName}</strong>
                    </td>
                    <td>
                      <span className="badge badge-info">{v.employeePosition}</span>
                    </td>
                    <td>
                      <div style={{ display: 'flex', flexDirection: 'column', gap: '2px' }}>
                        {v.items.map((it, idx) => (
                          <div key={idx} style={{ fontSize: '0.825rem' }}>
                            • <strong>{it.itemName}</strong> {it.discount > 0 && <span style={{ color: 'var(--success-text)', fontSize: '0.75rem' }}>(-{formatCurrency(it.discount)})</span>}: <span className="currency">{formatCurrency(it.netValue)}</span>
                          </div>
                        ))}
                      </div>
                    </td>
                    <td className="currency">{formatCurrency(v.totalValue)}</td>
                    <td className="currency" style={{ color: 'var(--success-text)' }}>
                      {v.totalDiscount > 0 ? `- ${formatCurrency(v.totalDiscount)}` : 'R$ 0,00'}
                    </td>
                    <td>
                      <strong className="currency" style={{ fontSize: '0.95rem', color: 'var(--text-primary)' }}>
                        {formatCurrency(v.netTotal)}
                      </strong>
                    </td>
                    <td style={{ fontSize: '0.8rem', color: 'var(--text-muted)' }}>
                      {v.notes || '—'}
                    </td>
                    <td>
                      {v.isClosed ? (
                        <span className="badge badge-warning">Fechado</span>
                      ) : (
                        <span className="badge badge-success">Aberto</span>
                      )}
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        )}
      </div>

      {/* Create Voucher Modal */}
      {isCreateOpen && (
        <div className="modal-backdrop">
          <div className="modal-content" style={{ maxWidth: '680px' }}>
            <div className="modal-header">
              <div style={{ display: 'flex', alignItems: 'center', gap: '8px' }}>
                <Receipt size={20} color="var(--accent)" />
                <h3>Novo Lançamento de Vale</h3>
              </div>
              <button onClick={() => setIsCreateOpen(false)} className="btn btn-outline btn-sm" style={{ border: 'none' }}>
                <X size={18} />
              </button>
            </div>

            <form className="modal-form" onSubmit={handleCreateSubmit}>
              <div className="modal-body">
                {modalError && (
                  <div className="alert alert-danger">
                    <AlertCircle size={18} style={{ flexShrink: 0 }} />
                    <span>{modalError}</span>
                  </div>
                )}

                {/* Employee Selection */}
                <div className="form-group">
                  <label className="form-label" htmlFor="voucher-employee">Funcionário Beneficiário *</label>
                  <select
                    id="voucher-employee"
                    className="form-select"
                    value={createEmployeeId}
                    onChange={(e) => handleEmployeeChange(e.target.value)}
                    required
                  >
                    <option value="">Selecione um funcionário...</option>
                    {employees.map((emp) => (
                      <option key={emp.id} value={emp.id}>{emp.name} — {emp.position}</option>
                    ))}
                  </select>
                </div>

                {/* Live Limit Box */}
                {selectedEmployeeBalance && (
                  <div style={{
                    backgroundColor: isLimitExceeded ? 'var(--danger-light)' : 'var(--bg-muted)',
                    border: `1px solid ${isLimitExceeded ? 'var(--danger-border)' : 'var(--border-default)'}`,
                    borderRadius: 'var(--radius-md)',
                    padding: '14px 16px',
                    marginBottom: '20px',
                    transition: 'all var(--transition-fast)'
                  }}>
                    <div style={{ display: 'flex', alignItems: 'center', justifyContent: 'space-between', marginBottom: '8px' }}>
                      <span style={{ fontSize: '0.8rem', fontWeight: 700, textTransform: 'uppercase', color: isLimitExceeded ? 'var(--danger-text)' : 'var(--text-secondary)' }}>
                        Status do Limite Mensal ({selectedEmployeeBalance.employeeName})
                      </span>
                      {isLimitExceeded && (
                        <span className="badge badge-danger" style={{ display: 'flex', alignItems: 'center', gap: '4px' }}>
                          <AlertTriangle size={12} /> Limite Insuficiente
                        </span>
                      )}
                    </div>

                    <div style={{ display: 'grid', gridTemplateColumns: 'repeat(3, 1fr)', gap: '12px', fontSize: '0.85rem' }}>
                      <div>
                        <span style={{ color: 'var(--text-muted)', display: 'block', fontSize: '0.75rem' }}>Limite Máximo:</span>
                        <strong className="currency">R$ 500,00</strong>
                      </div>
                      <div>
                        <span style={{ color: 'var(--text-muted)', display: 'block', fontSize: '0.75rem' }}>Utilizado no Mês:</span>
                        <strong className="currency" style={{ color: 'var(--accent)' }}>
                          {formatCurrency(selectedEmployeeBalance.totalSpent)}
                        </strong>
                      </div>
                      <div>
                        <span style={{ color: 'var(--text-muted)', display: 'block', fontSize: '0.75rem' }}>Saldo Disponível:</span>
                        <strong className="currency" style={{ color: selectedEmployeeBalance.availableBalance < 50 ? 'var(--danger)' : 'var(--success)' }}>
                          {formatCurrency(selectedEmployeeBalance.availableBalance)}
                        </strong>
                      </div>
                    </div>

                    {isLimitExceeded && (
                      <p style={{ fontSize: '0.8rem', color: 'var(--danger-text)', marginTop: '8px', fontWeight: 600 }}>
                        Atenção: O valor líquido deste lançamento ({formatCurrency(totalNet)}) ultrapassa o saldo disponível ({formatCurrency(selectedEmployeeBalance.availableBalance)}).
                      </p>
                    )}
                  </div>
                )}

                {/* Items List */}
                <div style={{ marginBottom: '16px' }}>
                  <div style={{ display: 'flex', alignItems: 'center', justifyContent: 'space-between', marginBottom: '10px' }}>
                    <span style={{ fontSize: '0.85rem', fontWeight: 700, color: 'var(--text-secondary)' }}>
                      Itens do Vale
                    </span>
                    <button
                      type="button"
                      onClick={handleAddItem}
                      className="btn btn-outline btn-sm"
                    >
                      <Plus size={14} />
                      <span>Adicionar Item</span>
                    </button>
                  </div>

                  {items.map((item, idx) => (
                    <div
                      key={idx}
                      style={{
                        padding: '12px',
                        border: '1px solid var(--border-default)',
                        borderRadius: 'var(--radius-md)',
                        marginBottom: '10px',
                        backgroundColor: 'var(--bg-subtle)'
                      }}
                    >
                      <div style={{ display: 'grid', gridTemplateColumns: '2fr 1fr 1fr auto', gap: '10px', alignItems: 'center' }}>
                        <div>
                          <label className="form-label" style={{ fontSize: '0.75rem' }}>Nome do Item *</label>
                          <input
                            type="text"
                            className="form-input"
                            placeholder="Ex: Pastel de carne"
                            value={item.itemName}
                            onChange={(e) => handleItemChange(idx, 'itemName', e.target.value)}
                            required
                          />
                        </div>
                        <div>
                          <label className="form-label" style={{ fontSize: '0.75rem' }}>Valor (R$) *</label>
                          <input
                            type="number"
                            step="0.01"
                            min="0.01"
                            className="form-input currency"
                            placeholder="0,00"
                            value={item.value || ''}
                            onChange={(e) => handleItemChange(idx, 'value', e.target.value)}
                            required
                          />
                        </div>
                        <div>
                          <label className="form-label" style={{ fontSize: '0.75rem' }}>Desconto (R$)</label>
                          <input
                            type="number"
                            step="0.01"
                            min="0"
                            className="form-input currency"
                            placeholder="0,00"
                            value={item.discount || ''}
                            onChange={(e) => handleItemChange(idx, 'discount', e.target.value)}
                          />
                        </div>
                        <div style={{ paddingTop: '20px' }}>
                          <button
                            type="button"
                            onClick={() => handleRemoveItem(idx)}
                            disabled={items.length <= 1}
                            className="btn btn-outline btn-sm"
                            style={{ color: 'var(--danger)', borderColor: 'var(--danger-border)' }}
                            title="Remover item"
                          >
                            <Trash2 size={14} />
                          </button>
                        </div>
                      </div>

                      <div style={{ marginTop: '8px' }}>
                        <input
                          type="text"
                          className="form-input"
                          placeholder="Descrição opcional (Ex: Com refrigerante lata)"
                          value={item.description}
                          onChange={(e) => handleItemChange(idx, 'description', e.target.value)}
                          style={{ fontSize: '0.8rem', padding: '6px 10px' }}
                        />
                      </div>
                    </div>
                  ))}
                </div>

                {/* Notes */}
                <div className="form-group">
                  <label className="form-label" htmlFor="voucher-notes">Observações do Lançamento</label>
                  <input
                    id="voucher-notes"
                    type="text"
                    className="form-input"
                    placeholder="Ex: Turno da manhã, autorização gerencial..."
                    value={createNotes}
                    onChange={(e) => setCreateNotes(e.target.value)}
                  />
                </div>

                {/* Real-time Total Summary Box */}
                <div style={{
                  backgroundColor: 'var(--bg-muted)',
                  border: '1px solid var(--border-default)',
                  borderRadius: 'var(--radius-md)',
                  padding: '14px 18px',
                  display: 'flex',
                  justifyContent: 'space-between',
                  alignItems: 'center'
                }}>
                  <div>
                    <span style={{ fontSize: '0.75rem', color: 'var(--text-muted)', display: 'block' }}>
                      Bruto: {formatCurrency(totalGross)} | Descontos: {formatCurrency(totalDiscount)}
                    </span>
                    <span style={{ fontSize: '0.85rem', color: 'var(--text-secondary)' }}>
                      Saldo restante previsto: <strong className="currency">{formatCurrency(remainingAfterPurchase)}</strong>
                    </span>
                  </div>
                  <div style={{ textAlign: 'right' }}>
                    <span style={{ fontSize: '0.75rem', color: 'var(--text-muted)', display: 'block' }}>TOTAL LÍQUIDO</span>
                    <span className="currency" style={{ fontSize: '1.4rem', fontWeight: 800, color: isLimitExceeded ? 'var(--danger)' : 'var(--text-primary)' }}>
                      {formatCurrency(totalNet)}
                    </span>
                  </div>
                </div>
              </div>

              <div className="modal-footer">
                <button type="button" onClick={() => setIsCreateOpen(false)} className="btn btn-outline">
                  Cancelar
                </button>
                <button
                  type="submit"
                  className="btn btn-primary"
                  disabled={isSubmitting || isLimitExceeded || totalNet <= 0}
                >
                  {isSubmitting ? 'Registrando...' : 'Confirmar Lançamento de Vale'}
                </button>
              </div>
            </form>
          </div>
        </div>
      )}
    </div>
  );
};
