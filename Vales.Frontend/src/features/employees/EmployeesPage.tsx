import React, { useEffect, useState } from 'react';
import { employeeService, EmployeeFilterParams } from '../../services/employeeService';
import { Employee, CreateEmployeeRequest, UpdateEmployeeRequest } from '../../types';
import { getErrorMessage } from '../../services/api';
import { useAuth } from '../../contexts/AuthContext';
import {
  Users,
  Search,
  Plus,
  Edit2,
  UserX,
  UserCheck,
  X,
  AlertCircle,
  CheckCircle2,
  Briefcase,
  Phone,
  User as UserIcon,
  DollarSign
} from 'lucide-react';

export const EmployeesPage: React.FC = () => {
  const [employees, setEmployees] = useState<Employee[]>([]);
  const [positions, setPositions] = useState<string[]>([]);
  const [totalCount, setTotalCount] = useState(0);
  const [page, setPage] = useState(1);
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [successMessage, setSuccessMessage] = useState<string | null>(null);

  // Filters
  const [search, setSearch] = useState('');
  const [selectedPosition, setSelectedPosition] = useState('');
  const [activeOnly, setActiveOnly] = useState<boolean | undefined>(true);

  // Modals state
  const [isCreateOpen, setIsCreateOpen] = useState(false);
  const [isEditOpen, setIsEditOpen] = useState(false);
  const [selectedEmployee, setSelectedEmployee] = useState<Employee | null>(null);
  const [isSubmitting, setIsSubmitting] = useState(false);

  // Form State
  const [formData, setFormData] = useState<CreateEmployeeRequest>({
    name: '',
    position: '',
    phone: '',
    baseSalary: 1620.00
  });
  const [formError, setFormError] = useState<string | null>(null);

  const { hasPermission } = useAuth();

  useEffect(() => {
    loadPositions();
  }, []);

  useEffect(() => {
    loadEmployees();
  }, [page, search, selectedPosition, activeOnly]);

  const loadPositions = async () => {
    try {
      const data = await employeeService.getPositions();
      setPositions(data);
    } catch (err) {
      console.error(err);
    }
  };

  const loadEmployees = async () => {
    setIsLoading(true);
    setError(null);
    try {
      const params: EmployeeFilterParams = {
        page,
        pageSize: 10,
        search: search.trim() || undefined,
        position: selectedPosition || undefined,
        activeOnly: activeOnly
      };
      const result = await employeeService.getPaged(params);
      setEmployees(result.items);
      setTotalCount(result.totalCount);
    } catch (err) {
      setError(getErrorMessage(err));
    } finally {
      setIsLoading(false);
    }
  };

  const handleOpenCreate = () => {
    setFormData({ name: '', position: '', phone: '', baseSalary: 1620.00 });
    setFormError(null);
    setIsCreateOpen(true);
  };

  const handleOpenEdit = (emp: Employee) => {
    setSelectedEmployee(emp);
    setFormData({
      name: emp.name,
      position: emp.position,
      phone: emp.phone,
      baseSalary: emp.baseSalary || 1620.00
    });
    setFormError(null);
    setIsEditOpen(true);
  };

  const handleCreateSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!formData.name.trim() || !formData.position.trim() || !formData.phone.trim()) {
      setFormError('Por favor, preencha todos os campos obrigatórios.');
      return;
    }

    setIsSubmitting(true);
    setFormError(null);
    try {
      await employeeService.create(formData);
      setIsCreateOpen(false);
      setSuccessMessage('Funcionário cadastrado com sucesso!');
      loadPositions();
      loadEmployees();
      setTimeout(() => setSuccessMessage(null), 4000);
    } catch (err) {
      setFormError(getErrorMessage(err));
    } finally {
      setIsSubmitting(false);
    }
  };

  const handleEditSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedEmployee) return;

    if (!formData.name.trim() || !formData.position.trim() || !formData.phone.trim()) {
      setFormError('Por favor, preencha todos os campos obrigatórios.');
      return;
    }

    setIsSubmitting(true);
    setFormError(null);
    try {
      await employeeService.update(selectedEmployee.id, formData as UpdateEmployeeRequest);
      setIsEditOpen(false);
      setSuccessMessage('Dados do funcionário atualizados com sucesso!');
      loadPositions();
      loadEmployees();
      setTimeout(() => setSuccessMessage(null), 4000);
    } catch (err) {
      setFormError(getErrorMessage(err));
    } finally {
      setIsSubmitting(false);
    }
  };

  const handleToggleActive = async (emp: Employee) => {
    const action = emp.active ? 'desativar' : 'reativar';
    if (!window.confirm(`Tem certeza que deseja ${action} o funcionário ${emp.name}?`)) {
      return;
    }

    try {
      if (emp.active) {
        await employeeService.deactivate(emp.id);
        setSuccessMessage(`Funcionário ${emp.name} desativado com sucesso.`);
      } else {
        await employeeService.activate(emp.id);
        setSuccessMessage(`Funcionário ${emp.name} reativado com sucesso.`);
      }
      loadEmployees();
      setTimeout(() => setSuccessMessage(null), 4000);
    } catch (err) {
      setError(getErrorMessage(err));
    }
  };

  const formatCurrency = (val: number) => {
    return new Intl.NumberFormat('pt-BR', { style: 'currency', currency: 'BRL' }).format(val);
  };

  const getLimitPercentage = (spent: number) => {
    const pct = (spent / 500) * 100;
    return Math.min(100, Math.max(0, pct));
  };

  return (
    <div>
      {/* Header */}
      <div style={{ display: 'flex', alignItems: 'center', justifyContent: 'space-between', marginBottom: '24px', flexWrap: 'wrap', gap: '16px' }}>
        <div>
          <h2>Gestão de Funcionários</h2>
          <p style={{ color: 'var(--text-muted)', fontSize: '0.875rem' }}>
            Controle cadastral, salários, adiantamento de quinzena e saldo individual de vales
          </p>
        </div>
        {hasPermission('employee.create') && (
          <button onClick={handleOpenCreate} className="btn btn-primary">
            <Plus size={18} />
            <span>Cadastrar Funcionário</span>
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

      {/* Filters Bar */}
      <div className="card" style={{ marginBottom: '20px', padding: '16px 20px' }}>
        <div style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fit, minmax(200px, 1fr))', gap: '16px', alignItems: 'flex-end' }}>
          <div>
            <label className="form-label" style={{ fontSize: '0.75rem' }}>Buscar por Nome ou Telefone</label>
            <div style={{ position: 'relative' }}>
              <input
                type="text"
                className="form-input"
                placeholder="Ex: João ou 9999..."
                value={search}
                onChange={(e) => { setSearch(e.target.value); setPage(1); }}
                style={{ paddingLeft: '34px' }}
              />
              <Search size={16} color="var(--text-subtle)" style={{ position: 'absolute', left: '10px', top: '50%', transform: 'translateY(-50%)' }} />
            </div>
          </div>

          <div>
            <label className="form-label" style={{ fontSize: '0.75rem' }}>Filtrar por Cargo (Position)</label>
            <select
              className="form-select"
              value={selectedPosition}
              onChange={(e) => { setSelectedPosition(e.target.value); setPage(1); }}
            >
              <option value="">Todos os Cargos</option>
              {positions.map((p) => (
                <option key={p} value={p}>{p}</option>
              ))}
            </select>
          </div>

          <div>
            <label className="form-label" style={{ fontSize: '0.75rem' }}>Status do Cadastro</label>
            <select
              className="form-select"
              value={activeOnly === undefined ? '' : activeOnly ? 'true' : 'false'}
              onChange={(e) => {
                const val = e.target.value;
                setActiveOnly(val === '' ? undefined : val === 'true');
                setPage(1);
              }}
            >
              <option value="true">Apenas Ativos</option>
              <option value="false">Apenas Inativos</option>
              <option value="">Todos</option>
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
        ) : employees.length === 0 ? (
          <div className="empty-state">
            <Users className="empty-state-icon" />
            <p>Nenhum funcionário encontrado para os filtros selecionados.</p>
          </div>
        ) : (
          <div className="table-container" style={{ border: 'none', borderRadius: '0' }}>
            <table className="table">
              <thead>
                <tr>
                  <th>Nome do Funcionário</th>
                  <th>Cargo</th>
                  <th>Telefone</th>
                  <th>Salário Base</th>
                  <th>Quinzena (Dia 20)</th>
                  <th>Status</th>
                  <th style={{ width: '220px' }}>Consumo / Limite Vales</th>
                  <th>Saldo Disponível</th>
                  <th style={{ textAlign: 'right' }}>Ações</th>
                </tr>
              </thead>
              <tbody>
                {employees.map((emp) => {
                  const pct = getLimitPercentage(emp.currentMonthSpent);
                  const barClass = pct > 80 ? 'danger' : pct > 50 ? 'warning' : 'safe';

                  return (
                    <tr key={emp.id}>
                      <td>
                        <strong>{emp.name}</strong>
                      </td>
                      <td>
                        <span className="badge badge-info">{emp.position}</span>
                      </td>
                      <td style={{ color: 'var(--text-secondary)' }}>
                        {emp.phone}
                      </td>
                      <td className="currency" style={{ fontWeight: 600 }}>
                        {formatCurrency(emp.baseSalary || 1620.00)}
                      </td>
                      <td className="currency" style={{ color: 'var(--accent)', fontWeight: 600 }}>
                        {formatCurrency(emp.fortnightAdvance || 810.00)}
                      </td>
                      <td>
                        {emp.active ? (
                          <span className="badge badge-success">Ativo</span>
                        ) : (
                          <span className="badge badge-danger">Inativo</span>
                        )}
                      </td>
                      <td>
                        <div className="limit-bar-container">
                          <div style={{ display: 'flex', justifyContent: 'space-between', fontSize: '0.75rem' }}>
                            <span className="currency" style={{ fontWeight: 600 }}>{formatCurrency(emp.currentMonthSpent)}</span>
                            <span style={{ color: 'var(--text-muted)' }}>de R$ 500,00</span>
                          </div>
                          <div className="limit-bar-track">
                            <div
                              className={`limit-bar-fill ${barClass}`}
                              style={{ width: `${pct}%` }}
                            />
                          </div>
                        </div>
                      </td>
                      <td>
                        <strong className="currency" style={{ color: emp.availableBalance < 100 ? 'var(--warning-text)' : 'var(--success-text)' }}>
                          {formatCurrency(emp.availableBalance)}
                        </strong>
                      </td>
                      <td style={{ textAlign: 'right' }}>
                        <div style={{ display: 'flex', justifyContent: 'flex-end', gap: '6px' }}>
                          {hasPermission('employee.update') && (
                            <button
                              onClick={() => handleOpenEdit(emp)}
                              className="btn btn-outline btn-sm"
                              title="Editar dados"
                            >
                              <Edit2 size={14} />
                            </button>
                          )}
                          {hasPermission('employee.deactivate') && (
                            <button
                              onClick={() => handleToggleActive(emp)}
                              className={`btn btn-sm ${emp.active ? 'btn-outline' : 'btn-accent'}`}
                              style={{ color: emp.active ? 'var(--danger)' : undefined }}
                              title={emp.active ? 'Desativar funcionário' : 'Reativar funcionário'}
                            >
                              {emp.active ? <UserX size={14} /> : <UserCheck size={14} />}
                            </button>
                          )}
                        </div>
                      </td>
                    </tr>
                  );
                })}
              </tbody>
            </table>
          </div>
        )}
      </div>

      {/* Create Employee Modal */}
      {isCreateOpen && (
        <div className="modal-backdrop">
          <div className="modal-content">
            <div className="modal-header">
              <h3>Cadastrar Novo Funcionário</h3>
              <button onClick={() => setIsCreateOpen(false)} className="btn btn-outline btn-sm" style={{ border: 'none' }}>
                <X size={18} />
              </button>
            </div>
            <form className="modal-form" onSubmit={handleCreateSubmit}>
              <div className="modal-body">
                {formError && (
                  <div className="alert alert-danger">
                    <AlertCircle size={16} />
                    <span>{formError}</span>
                  </div>
                )}
                <div className="form-group">
                  <label className="form-label" htmlFor="create-name">Nome Completo *</label>
                  <div style={{ position: 'relative' }}>
                    <input
                      id="create-name"
                      type="text"
                      className="form-input"
                      placeholder="Ex: João da Silva"
                      value={formData.name}
                      onChange={(e) => setFormData({ ...formData, name: e.target.value })}
                      style={{ paddingLeft: '34px' }}
                      required
                    />
                    <UserIcon size={16} color="var(--text-subtle)" style={{ position: 'absolute', left: '10px', top: '50%', transform: 'translateY(-50%)' }} />
                  </div>
                </div>

                <div className="form-group">
                  <label className="form-label" htmlFor="create-position">Cargo Profissional (Position) *</label>
                  <div style={{ position: 'relative' }}>
                    <input
                      id="create-position"
                      type="text"
                      className="form-input"
                      placeholder="Ex: Atendente, Cozinheiro, Gerente..."
                      value={formData.position}
                      onChange={(e) => setFormData({ ...formData, position: e.target.value })}
                      style={{ paddingLeft: '34px' }}
                      required
                    />
                    <Briefcase size={16} color="var(--text-subtle)" style={{ position: 'absolute', left: '10px', top: '50%', transform: 'translateY(-50%)' }} />
                  </div>
                </div>

                <div className="form-group">
                  <label className="form-label" htmlFor="create-phone">Telefone / WhatsApp *</label>
                  <div style={{ position: 'relative' }}>
                    <input
                      id="create-phone"
                      type="text"
                      className="form-input"
                      placeholder="Ex: (88) 99999-9999"
                      value={formData.phone}
                      onChange={(e) => setFormData({ ...formData, phone: e.target.value })}
                      style={{ paddingLeft: '34px' }}
                      required
                    />
                    <Phone size={16} color="var(--text-subtle)" style={{ position: 'absolute', left: '10px', top: '50%', transform: 'translateY(-50%)' }} />
                  </div>
                </div>

                <div className="form-group">
                  <label className="form-label" htmlFor="create-salary">Salário Base Mensal (R$)</label>
                  <div style={{ position: 'relative' }}>
                    <input
                      id="create-salary"
                      type="number"
                      step="0.01"
                      min="0"
                      className="form-input currency"
                      placeholder="1620.00"
                      value={formData.baseSalary ?? 1620.00}
                      onChange={(e) => setFormData({ ...formData, baseSalary: Number(e.target.value) || 0 })}
                      style={{ paddingLeft: '34px' }}
                    />
                    <DollarSign size={16} color="var(--text-subtle)" style={{ position: 'absolute', left: '10px', top: '50%', transform: 'translateY(-50%)' }} />
                  </div>
                  <span style={{ fontSize: '0.75rem', color: 'var(--text-muted)' }}>
                    Quinzena (Dia 20): <strong>{formatCurrency((formData.baseSalary || 1620) / 2)}</strong>
                  </span>
                </div>
              </div>
              <div className="modal-footer">
                <button type="button" onClick={() => setIsCreateOpen(false)} className="btn btn-outline">
                  Cancelar
                </button>
                <button type="submit" className="btn btn-primary" disabled={isSubmitting}>
                  {isSubmitting ? 'Salvando...' : 'Salvar Funcionário'}
                </button>
              </div>
            </form>
          </div>
        </div>
      )}

      {/* Edit Employee Modal */}
      {isEditOpen && selectedEmployee && (
        <div className="modal-backdrop">
          <div className="modal-content">
            <div className="modal-header">
              <h3>Editar Funcionário</h3>
              <button onClick={() => setIsEditOpen(false)} className="btn btn-outline btn-sm" style={{ border: 'none' }}>
                <X size={18} />
              </button>
            </div>
            <form className="modal-form" onSubmit={handleEditSubmit}>
              <div className="modal-body">
                {formError && (
                  <div className="alert alert-danger">
                    <AlertCircle size={16} />
                    <span>{formError}</span>
                  </div>
                )}
                <div className="form-group">
                  <label className="form-label" htmlFor="edit-name">Nome Completo *</label>
                  <input
                    id="edit-name"
                    type="text"
                    className="form-input"
                    value={formData.name}
                    onChange={(e) => setFormData({ ...formData, name: e.target.value })}
                    required
                  />
                </div>

                <div className="form-group">
                  <label className="form-label" htmlFor="edit-position">Cargo Profissional (Position) *</label>
                  <input
                    id="edit-position"
                    type="text"
                    className="form-input"
                    value={formData.position}
                    onChange={(e) => setFormData({ ...formData, position: e.target.value })}
                    required
                  />
                </div>

                <div className="form-group">
                  <label className="form-label" htmlFor="edit-phone">Telefone *</label>
                  <input
                    id="edit-phone"
                    type="text"
                    className="form-input"
                    value={formData.phone}
                    onChange={(e) => setFormData({ ...formData, phone: e.target.value })}
                    required
                  />
                </div>

                <div className="form-group">
                  <label className="form-label" htmlFor="edit-salary">Salário Base Mensal (R$)</label>
                  <input
                    id="edit-salary"
                    type="number"
                    step="0.01"
                    min="0"
                    className="form-input currency"
                    value={formData.baseSalary ?? 1620.00}
                    onChange={(e) => setFormData({ ...formData, baseSalary: Number(e.target.value) || 0 })}
                  />
                  <span style={{ fontSize: '0.75rem', color: 'var(--text-muted)' }}>
                    Quinzena (Dia 20): <strong>{formatCurrency((formData.baseSalary || 1620) / 2)}</strong>
                  </span>
                </div>
              </div>
              <div className="modal-footer">
                <button type="button" onClick={() => setIsEditOpen(false)} className="btn btn-outline">
                  Cancelar
                </button>
                <button type="submit" className="btn btn-primary" disabled={isSubmitting}>
                  {isSubmitting ? 'Atualizando...' : 'Salvar Alterações'}
                </button>
              </div>
            </form>
          </div>
        </div>
      )}
    </div>
  );
};
