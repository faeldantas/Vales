import React, { useState } from 'react';
import { TableReservation } from '../../types';
import {
  Search,
  Users,
  Clock,
  Phone,
  MessageCircle,
  CheckCircle2,
  XCircle,
  UserCheck,
  Edit2,
  Trash2,
  Filter,
  Sparkles,
  AlertCircle
} from 'lucide-react';

interface ReservationListProps {
  reservations: TableReservation[];
  selectedDate: string;
  onEdit: (reservation: TableReservation) => void;
  onUpdateStatus: (id: string, newStatus: string) => Promise<void>;
  onDelete: (id: string) => Promise<void>;
  isLoading: boolean;
}

export const ReservationList: React.FC<ReservationListProps> = ({
  reservations,
  selectedDate,
  onEdit,
  onUpdateStatus,
  onDelete,
  isLoading
}) => {
  const [searchTerm, setSearchTerm] = useState('');
  const [statusFilter, setStatusFilter] = useState('all');
  const [zoneFilter, setZoneFilter] = useState('all');
  const [processingId, setProcessingId] = useState<string | null>(null);

  const getStatusBadge = (status: string) => {
    switch (status.toLowerCase()) {
      case 'confirmed':
        return <span className="badge badge-success">Confirmada</span>;
      case 'seated':
        return <span className="badge badge-info">Em Atendimento</span>;
      case 'pending':
        return <span className="badge badge-warning">Pendente</span>;
      case 'completed':
        return <span className="badge" style={{ backgroundColor: '#f1f5f9', color: '#475569' }}>Concluída</span>;
      case 'cancelled':
        return <span className="badge badge-danger">Cancelada</span>;
      case 'noshow':
        return <span className="badge badge-danger">Não Compareceu</span>;
      default:
        return <span className="badge">{status}</span>;
    }
  };

  const generateWhatsAppLink = (res: TableReservation) => {
    const cleanPhone = res.customerPhone.replace(/\D/g, '');
    const fullPhone = cleanPhone.length <= 11 ? `55${cleanPhone}` : cleanPhone;
    const tableInfo = res.tableLabel ? `(${res.tableLabel} - ${res.zone})` : `(Área: ${res.zone})`;
    const [year, month, day] = res.reservationDate.split('-');
    const formattedDate = `${day}/${month}/${year}`;

    const message = encodeURIComponent(
      `Olá ${res.customerName}! Confirmamos sua reserva no Restaurante para ${res.partySize} pessoas no dia ${formattedDate} às ${res.reservationTime} ${tableInfo}. Aguardamos você!`
    );

    return `https://wa.me/${fullPhone}?text=${message}`;
  };

  const handleStatusChange = async (id: string, newStatus: string) => {
    setProcessingId(id);
    try {
      await onUpdateStatus(id, newStatus);
    } finally {
      setProcessingId(null);
    }
  };

  const filteredReservations = reservations.filter(res => {
    const matchesSearch =
      res.customerName.toLowerCase().includes(searchTerm.toLowerCase()) ||
      res.customerPhone.includes(searchTerm) ||
      (res.specialRequests && res.specialRequests.toLowerCase().includes(searchTerm.toLowerCase())) ||
      (res.tableLabel && res.tableLabel.toLowerCase().includes(searchTerm.toLowerCase()));

    const matchesStatus = statusFilter === 'all' || res.status.toLowerCase() === statusFilter.toLowerCase();
    const matchesZone = zoneFilter === 'all' || res.zone.toLowerCase() === zoneFilter.toLowerCase();

    return matchesSearch && matchesStatus && matchesZone;
  });

  return (
    <div className="reservation-list-container card">
      {/* Search and Filters Header */}
      <div className="list-controls-bar">
        <div className="search-input-wrapper">
          <Search size={16} className="search-icon" />
          <input
            type="text"
            className="form-input search-input"
            placeholder="Buscar por nome do cliente, WhatsApp, mesa ou observação..."
            value={searchTerm}
            onChange={(e) => setSearchTerm(e.target.value)}
          />
          {searchTerm && (
            <button
              type="button"
              className="search-clear-btn"
              onClick={() => setSearchTerm('')}
            >
              ✕
            </button>
          )}
        </div>

        <div className="filters-group">
          {/* Status Filter */}
          <select
            className="form-select filter-select"
            value={statusFilter}
            onChange={(e) => setStatusFilter(e.target.value)}
          >
            <option value="all">Todos os Status</option>
            <option value="Confirmed">Confirmadas</option>
            <option value="Seated">Em Atendimento</option>
            <option value="Pending">Pendentes</option>
            <option value="Completed">Concluídas</option>
            <option value="Cancelled">Canceladas</option>
          </select>

          {/* Zone Filter */}
          <select
            className="form-select filter-select"
            value={zoneFilter}
            onChange={(e) => setZoneFilter(e.target.value)}
          >
            <option value="all">Todas as Zonas</option>
            <option value="Salão">Salão (Mesas 01 a 19)</option>
            <option value="L Lado">Lateral Lado (Mesas 20 a 25)</option>
            <option value="L Frente">Lateral Frente (Mesas 26 a 28)</option>
            <option value="Letreiro Arriegua">Letreiro Arriegua (Mesas 29 a 31)</option>
          </select>
        </div>
      </div>

      {/* Table Content */}
      <div className="table-container" style={{ border: 'none', borderRadius: 0 }}>
        <table className="table">
          <thead>
            <tr>
              <th>Horário</th>
              <th>Cliente & Contato</th>
              <th>Zona & Mesa</th>
              <th>Pessoas</th>
              <th>Status</th>
              <th>Observações</th>
              <th style={{ textAlign: 'right' }}>Ações</th>
            </tr>
          </thead>
          <tbody>
            {isLoading ? (
              <tr>
                <td colSpan={7} style={{ textAlign: 'center', padding: '40px' }}>
                  <div className="spinner spinner-dark" style={{ margin: '0 auto 12px' }}></div>
                  <span className="text-muted">Carregando reservas...</span>
                </td>
              </tr>
            ) : filteredReservations.length === 0 ? (
              <tr>
                <td colSpan={7}>
                  <div className="empty-state">
                    <AlertCircle className="empty-state-icon" />
                    <h4>Nenhuma reserva encontrada</h4>
                    <p style={{ fontSize: '0.85rem' }}>
                      {searchTerm || statusFilter !== 'all' || zoneFilter !== 'all'
                        ? 'Nenhuma reserva corresponde aos filtros aplicados.'
                        : `Não há reservas cadastradas para o dia ${selectedDate}.`}
                    </p>
                  </div>
                </td>
              </tr>
            ) : (
              filteredReservations.map((res) => (
                <tr key={res.id} className={res.status === 'Cancelled' ? 'row-cancelled' : ''}>
                  {/* Horário */}
                  <td>
                    <div style={{ display: 'flex', alignItems: 'center', gap: '6px', fontWeight: 700, color: 'var(--primary)' }}>
                      <Clock size={15} color="var(--accent)" />
                      <span>{res.reservationTime}</span>
                    </div>
                  </td>

                  {/* Cliente */}
                  <td>
                    <div style={{ display: 'flex', flexDirection: 'column' }}>
                      <strong style={{ fontSize: '0.925rem' }}>{res.customerName}</strong>
                      <div style={{ display: 'flex', alignItems: 'center', gap: '6px', fontSize: '0.8rem', color: 'var(--text-muted)' }}>
                        <Phone size={12} />
                        <span>{res.customerPhone}</span>
                      </div>
                    </div>
                  </td>

                  {/* Zona & Mesa */}
                  <td>
                    <div style={{ display: 'flex', flexDirection: 'column', gap: '2px' }}>
                      <span className="zone-name-tag">
                        {res.zone === 'Letreiro Arriegua' && '⭐ '}
                        {res.zone}
                      </span>
                      <span style={{ fontSize: '0.8rem', color: 'var(--text-secondary)' }}>
                        {res.tableLabel ? (
                          <strong>{res.tableLabel}</strong>
                        ) : (
                          <span style={{ fontStyle: 'italic', color: 'var(--text-muted)' }}>Área Exclusiva</span>
                        )}
                      </span>
                    </div>
                  </td>

                  {/* Pessoas */}
                  <td>
                    <div style={{ display: 'flex', alignItems: 'center', gap: '5px' }}>
                      <Users size={15} color="var(--text-muted)" />
                      <strong style={{ fontSize: '0.95rem' }}>{res.partySize}</strong>
                      <span style={{ fontSize: '0.75rem', color: 'var(--text-subtle)' }}>pax</span>
                    </div>
                  </td>

                  {/* Status */}
                  <td>
                    {getStatusBadge(res.status)}
                  </td>

                  {/* Observações */}
                  <td>
                    <span
                      style={{
                        fontSize: '0.8rem',
                        color: 'var(--text-secondary)',
                        maxWidth: '200px',
                        display: 'block',
                        whiteSpace: 'nowrap',
                        overflow: 'hidden',
                        textOverflow: 'ellipsis'
                      }}
                      title={res.specialRequests || 'Sem observações'}
                    >
                      {res.specialRequests || '—'}
                    </span>
                  </td>

                  {/* Ações */}
                  <td style={{ textAlign: 'right' }}>
                    <div className="table-row-actions">
                      {/* Direct WhatsApp Action */}
                      <a
                        href={generateWhatsAppLink(res)}
                        target="_blank"
                        rel="noopener noreferrer"
                        className="btn btn-sm btn-whatsapp-direct"
                        title="Enviar confirmação no WhatsApp"
                      >
                        <MessageCircle size={15} />
                        <span>WhatsApp</span>
                      </a>

                      {/* Quick Status Buttons */}
                      {res.status === 'Pending' && (
                        <button
                          type="button"
                          className="btn btn-sm btn-outline btn-action-icon success"
                          title="Confirmar Reserva"
                          disabled={processingId === res.id}
                          onClick={() => handleStatusChange(res.id, 'Confirmed')}
                        >
                          <CheckCircle2 size={15} />
                        </button>
                      )}

                      {res.status === 'Confirmed' && (
                        <button
                          type="button"
                          className="btn btn-sm btn-outline btn-action-icon info"
                          title="Ocupar / Em Atendimento (Cliente chegou)"
                          disabled={processingId === res.id}
                          onClick={() => handleStatusChange(res.id, 'Seated')}
                        >
                          <UserCheck size={15} />
                        </button>
                      )}

                      {res.status === 'Seated' && (
                        <button
                          type="button"
                          className="btn btn-sm btn-outline btn-action-icon muted"
                          title="Finalizar / Desocupar Mesa"
                          disabled={processingId === res.id}
                          onClick={() => handleStatusChange(res.id, 'Completed')}
                        >
                          <CheckCircle2 size={15} />
                        </button>
                      )}

                      {/* Edit Button */}
                      <button
                        type="button"
                        className="btn btn-sm btn-outline btn-action-icon"
                        title="Editar Reserva"
                        onClick={() => onEdit(res)}
                      >
                        <Edit2 size={15} />
                      </button>

                      {/* Cancel / Delete Button */}
                      {res.status !== 'Cancelled' && (
                        <button
                          type="button"
                          className="btn btn-sm btn-outline btn-action-icon danger"
                          title="Cancelar Reserva"
                          disabled={processingId === res.id}
                          onClick={() => {
                            if (window.confirm(`Deseja cancelar a reserva de ${res.customerName}?`)) {
                              handleStatusChange(res.id, 'Cancelled');
                            }
                          }}
                        >
                          <XCircle size={15} />
                        </button>
                      )}
                    </div>
                  </td>
                </tr>
              ))
            )}
          </tbody>
        </table>
      </div>
    </div>
  );
};
