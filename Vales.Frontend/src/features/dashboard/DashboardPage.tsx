import React, { useEffect, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { dashboardService } from '../../services/dashboardService';
import { DashboardMetrics } from '../../types';
import { getErrorMessage } from '../../services/api';
import { useAuth } from '../../contexts/AuthContext';
import {
  Users,
  Receipt,
  DollarSign,
  TrendingUp,
  PlusCircle,
  CalendarCheck,
  AlertCircle
} from 'lucide-react';

export const DashboardPage: React.FC = () => {
  const [metrics, setMetrics] = useState<DashboardMetrics | null>(null);
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  const { hasPermission } = useAuth();
  const navigate = useNavigate();

  useEffect(() => {
    loadMetrics();
  }, []);

  const loadMetrics = async () => {
    setIsLoading(true);
    setError(null);
    try {
      const data = await dashboardService.getMetrics();
      setMetrics(data);
    } catch (err) {
      setError(getErrorMessage(err));
    } finally {
      setIsLoading(false);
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

  if (isLoading) {
    return (
      <div style={{ display: 'flex', justifyContent: 'center', padding: '60px' }}>
        <div className="spinner spinner-dark" style={{ width: '36px', height: '36px' }}></div>
      </div>
    );
  }

  return (
    <div>
      {/* Page Header */}
      <div style={{ display: 'flex', alignItems: 'center', justifyContent: 'space-between', marginBottom: '28px', flexWrap: 'wrap', gap: '16px' }}>
        <div>
          <h2>Painel Geral de Vales</h2>
          <p style={{ color: 'var(--text-muted)', fontSize: '0.875rem' }}>
            Visão consolidada do consumo corporativo de vales e funcionários
          </p>
        </div>
        <div style={{ display: 'flex', gap: '10px' }}>
          {hasPermission('voucher.create') && (
            <button
              onClick={() => navigate('/vouchers')}
              className="btn btn-accent"
            >
              <PlusCircle size={18} />
              <span>Novo Vale</span>
            </button>
          )}
          {hasPermission('voucher.close') && (
            <button
              onClick={() => navigate('/closing')}
              className="btn btn-primary"
            >
              <CalendarCheck size={18} />
              <span>Fechamento Mensal</span>
            </button>
          )}
        </div>
      </div>

      {error && (
        <div className="alert alert-danger">
          <AlertCircle size={18} />
          <span>{error}</span>
        </div>
      )}

      {/* KPI Cards Grid */}
      {metrics && (
        <>
          <div className="kpi-grid">
            <div className="kpi-card">
              <div className="kpi-info">
                <h4>Consumo no Período</h4>
                <div className="kpi-value currency" style={{ color: 'var(--accent)' }}>
                  {formatCurrency(metrics.currentPeriodTotalConsumed)}
                </div>
                <p className="kpi-subtext">Acumulado desde o último fechamento</p>
              </div>
              <div className="kpi-icon accent">
                <DollarSign size={22} />
              </div>
            </div>

            <div className="kpi-card">
              <div className="kpi-info">
                <h4>Previsão de Desconto</h4>
                <div className="kpi-value currency" style={{ color: 'var(--danger)' }}>
                  {formatCurrency(metrics.projectedPayrollDeduction)}
                </div>
                <p className="kpi-subtext">A descontar na folha do dia 5</p>
              </div>
              <div className="kpi-icon warning">
                <TrendingUp size={22} />
              </div>
            </div>

            <div className="kpi-card">
              <div className="kpi-info">
                <h4>Vales Emitidos</h4>
                <div className="kpi-value">
                  {metrics.currentPeriodTotalVouchers}
                </div>
                <p className="kpi-subtext">Média de {formatCurrency(metrics.averageVoucherValue)} por vale</p>
              </div>
              <div className="kpi-icon primary">
                <Receipt size={22} />
              </div>
            </div>

            <div className="kpi-card">
              <div className="kpi-info">
                <h4>Funcionários Ativos</h4>
                <div className="kpi-value" style={{ color: 'var(--success)' }}>
                  {metrics.activeEmployees} <span style={{ fontSize: '1rem', color: 'var(--text-muted)', fontWeight: 500 }}>/ {metrics.totalEmployees}</span>
                </div>
                <p className="kpi-subtext">{metrics.employeesWithVouchersThisPeriod} com consumo no período</p>
              </div>
              <div className="kpi-icon success">
                <Users size={22} />
              </div>
            </div>
          </div>

          {/* Recent Vouchers Section */}
          <div className="card">
            <div style={{ display: 'flex', alignItems: 'center', justifyContent: 'space-between', marginBottom: '18px' }}>
              <div>
                <h3>Últimos Vales Emitidos</h3>
                <p style={{ color: 'var(--text-muted)', fontSize: '0.8rem' }}>Histórico recente de transações de consumo</p>
              </div>
              <button
                onClick={() => navigate('/vouchers')}
                className="btn btn-outline btn-sm"
              >
                Ver Todos os Vales
              </button>
            </div>

            {metrics.recentVouchers.length === 0 ? (
              <div className="empty-state">
                <Receipt className="empty-state-icon" />
                <p>Nenhum vale emitido no período atual.</p>
              </div>
            ) : (
              <div className="table-container">
                <table className="table">
                  <thead>
                    <tr>
                      <th>Funcionário</th>
                      <th>Cargo</th>
                      <th>Data de Emissão</th>
                      <th>Itens</th>
                      <th>Desconto</th>
                      <th>Valor Líquido</th>
                      <th>Status</th>
                    </tr>
                  </thead>
                  <tbody>
                    {metrics.recentVouchers.map((v) => (
                      <tr key={v.id}>
                        <td>
                          <strong>{v.employeeName}</strong>
                        </td>
                        <td>
                          <span className="badge badge-info">{v.employeePosition}</span>
                        </td>
                        <td style={{ fontSize: '0.825rem', color: 'var(--text-muted)' }}>
                          {formatDate(v.issueDate)}
                        </td>
                        <td>
                          {v.items.length} {v.items.length === 1 ? 'item' : 'itens'}
                          <span style={{ display: 'block', fontSize: '0.75rem', color: 'var(--text-muted)' }}>
                            {v.items.map(i => i.itemName).join(', ')}
                          </span>
                        </td>
                        <td className="currency" style={{ color: 'var(--success-text)' }}>
                          {v.totalDiscount > 0 ? `- ${formatCurrency(v.totalDiscount)}` : 'R$ 0,00'}
                        </td>
                        <td className="currency" style={{ fontWeight: 700 }}>
                          {formatCurrency(v.netTotal)}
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
        </>
      )}
    </div>
  );
};
