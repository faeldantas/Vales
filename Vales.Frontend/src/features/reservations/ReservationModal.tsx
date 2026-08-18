import React, { useState, useEffect } from 'react';
import {
  CreateReservationRequest,
  RestaurantTable,
  TableAvailability,
  TableReservation,
  UpdateReservationRequest
} from '../../types';
import {
  X,
  Calendar,
  Clock,
  Users,
  Phone,
  Sparkles,
  Layers,
  FileText,
  AlertTriangle,
  CheckCircle2,
  Info
} from 'lucide-react';

interface ReservationModalProps {
  isOpen: boolean;
  onClose: () => void;
  onSubmit: (data: CreateReservationRequest | UpdateReservationRequest, id?: string) => Promise<void>;
  initialData?: TableReservation | null;
  initialTable?: TableAvailability | null;
  initialZone?: string | null;
  selectedDate: string;
  tables: RestaurantTable[];
  isSubmitting: boolean;
  error: string | null;
}

export const ReservationModal: React.FC<ReservationModalProps> = ({
  isOpen,
  onClose,
  onSubmit,
  initialData,
  initialTable,
  initialZone,
  selectedDate,
  tables,
  isSubmitting,
  error
}) => {
  const [customerName, setCustomerName] = useState('');
  const [customerPhone, setCustomerPhone] = useState('');
  const [date, setDate] = useState(selectedDate);
  const [time, setTime] = useState('19:30');
  const [partySize, setPartySize] = useState(4);
  const [zone, setZone] = useState('Salão');
  const [selectedTableId, setSelectedTableId] = useState<string>('');
  const [specialRequests, setSpecialRequests] = useState('');
  const [status, setStatus] = useState('Confirmed');
  const [clientError, setClientError] = useState<string | null>(null);

  const quickTimes = ['18:00', '18:30', '19:00', '19:30', '20:00', '20:30', '21:00', '21:30', '22:00'];

  const zonesConfig = [
    {
      name: 'Salão',
      label: 'Salão Principal',
      desc: 'Mesas 01 a 19 • Múltiplas Reservas',
      icon: '🛋️',
      badge: 'Mesas Individuais'
    },
    {
      name: 'L Lado',
      label: 'Lateral Lado (L Lado)',
      desc: 'Mesas 20 a 25 • Deck Lateral',
      icon: '🌿',
      badge: 'Reserva Exclusiva'
    },
    {
      name: 'L Frente',
      label: 'Lateral Frente (L Frente)',
      desc: 'Mesas 26 a 28 • Deck Frontal',
      icon: '☀️',
      badge: 'Reserva Exclusiva'
    },
    {
      name: 'Letreiro Arriegua',
      label: 'Letreiro Arriegua',
      desc: 'Mesas 29 a 31 • Área Nobre',
      icon: '⭐',
      badge: 'Reserva Exclusiva'
    }
  ];

  useEffect(() => {
    if (isOpen) {
      setClientError(null);
      if (initialData) {
        // Edit mode
        setCustomerName(initialData.customerName);
        setCustomerPhone(initialData.customerPhone);
        setDate(initialData.reservationDate);
        setTime(initialData.reservationTime);
        setPartySize(initialData.partySize);
        setZone(initialData.zone || 'Salão');
        setSelectedTableId(initialData.restaurantTableId || '');
        setSpecialRequests(initialData.specialRequests || '');
        setStatus(initialData.status || 'Confirmed');
      } else {
        // Create mode
        setCustomerName('');
        setCustomerPhone('');
        setDate(selectedDate);
        setTime('19:30');
        setPartySize(4);
        setSpecialRequests('');
        setStatus('Confirmed');

        if (initialTable) {
          setZone(initialTable.zone);
          setSelectedTableId(initialTable.tableId);
        } else if (initialZone) {
          setZone(initialZone);
          setSelectedTableId('');
        } else {
          setZone('Salão');
          setSelectedTableId('');
        }
      }
    }
  }, [isOpen, initialData, initialTable, initialZone, selectedDate]);

  if (!isOpen) return null;

  const handleZoneChange = (newZone: string) => {
    setZone(newZone);
    // If switching to an exclusive zone, reset table id or pick first
    if (newZone !== 'Salão') {
      setSelectedTableId('');
    }
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setClientError(null);

    if (!customerName.trim()) {
      setClientError('Por favor, informe o nome do cliente.');
      return;
    }

    if (!customerPhone.trim()) {
      setClientError('Por favor, informe o telefone/WhatsApp do cliente.');
      return;
    }

    if (partySize <= 0) {
      setClientError('A quantidade de pessoas deve ser no mínimo 1.');
      return;
    }

    const payload: CreateReservationRequest = {
      customerName: customerName.trim(),
      customerPhone: customerPhone.trim(),
      reservationDate: date,
      reservationTime: time,
      partySize: Number(partySize),
      zone: zone,
      restaurantTableId: selectedTableId ? selectedTableId : null,
      specialRequests: specialRequests.trim() || null,
      status: status
    };

    await onSubmit(payload, initialData?.id);
  };

  const tablesInSelectedZone = tables.filter(
    t => t.zone.toLowerCase() === zone.toLowerCase() && t.isActive
  );

  return (
    <div className="modal-backdrop" onClick={onClose}>
      <div
        className="modal-content reservation-modal-content"
        onClick={(e) => e.stopPropagation()}
        style={{ maxWidth: '640px' }}
      >
        <div className="modal-header">
          <div style={{ display: 'flex', alignItems: 'center', gap: '10px' }}>
            <div className="logo-badge" style={{ width: '32px', height: '32px', fontSize: '0.9rem' }}>
              <Calendar size={18} />
            </div>
            <div>
              <h3 style={{ fontSize: '1.15rem' }}>
                {initialData ? 'Editar Reserva de Mesa' : 'Nova Reserva de Mesa'}
              </h3>
              <p style={{ fontSize: '0.775rem', color: 'var(--text-muted)' }}>
                {initialData ? `Reserva #${initialData.id.slice(0, 8)}` : 'Cadastre e aloque a mesa ou área do restaurante'}
              </p>
            </div>
          </div>
          <button type="button" className="btn btn-outline btn-sm" onClick={onClose} style={{ padding: '6px' }}>
            <X size={18} />
          </button>
        </div>

        <form onSubmit={handleSubmit} className="modal-form" style={{ display: 'flex', flexDirection: 'column', flex: 1, minHeight: 0, overflow: 'hidden' }}>
          <div
            className="modal-body"
            style={{
              display: 'flex',
              flexDirection: 'column',
              gap: '16px',
              overflowY: 'auto',
              minHeight: 0,
              flex: '1 1 auto',
              maxHeight: 'calc(85vh - 130px)'
            }}
          >
            {(error || clientError) && (
              <div className="alert alert-danger" style={{ margin: 0 }}>
                <AlertTriangle size={18} />
                <span style={{ fontSize: '0.85rem' }}>{clientError || error}</span>
              </div>
            )}

            {/* Customer info row */}
            <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: '12px' }}>
              <div className="form-group" style={{ margin: 0 }}>
                <label className="form-label">
                  Nome do Cliente <span style={{ color: 'var(--danger)' }}>*</span>
                </label>
                <input
                  type="text"
                  className="form-input"
                  placeholder="Ex: Camila Rodrigues"
                  value={customerName}
                  onChange={(e) => setCustomerName(e.target.value)}
                  autoFocus
                  required
                />
              </div>

              <div className="form-group" style={{ margin: 0 }}>
                <label className="form-label">
                  WhatsApp / Telefone <span style={{ color: 'var(--danger)' }}>*</span>
                </label>
                <div style={{ position: 'relative' }}>
                  <input
                    type="text"
                    className="form-input"
                    placeholder="(88) 99876-5432"
                    value={customerPhone}
                    onChange={(e) => setCustomerPhone(e.target.value)}
                    required
                  />
                </div>
              </div>
            </div>

            {/* Date, Time & Party Size row */}
            <div style={{ display: 'grid', gridTemplateColumns: '1.2fr 1fr 1fr', gap: '12px' }}>
              <div className="form-group" style={{ margin: 0 }}>
                <label className="form-label">
                  <Calendar size={14} style={{ display: 'inline', marginRight: '4px' }} />
                  Data da Reserva
                </label>
                <input
                  type="date"
                  className="form-input"
                  value={date}
                  onChange={(e) => setDate(e.target.value)}
                  required
                />
              </div>

              <div className="form-group" style={{ margin: 0 }}>
                <label className="form-label">
                  <Clock size={14} style={{ display: 'inline', marginRight: '4px' }} />
                  Horário
                </label>
                <input
                  type="time"
                  className="form-input"
                  value={time}
                  onChange={(e) => setTime(e.target.value)}
                  required
                />
              </div>

              <div className="form-group" style={{ margin: 0 }}>
                <label className="form-label">
                  <Users size={14} style={{ display: 'inline', marginRight: '4px' }} />
                  Pessoas (Pax)
                </label>
                <input
                  type="number"
                  min="1"
                  max="100"
                  className="form-input"
                  value={partySize}
                  onChange={(e) => setPartySize(Number(e.target.value))}
                  required
                />
              </div>
            </div>

            {/* Quick time slots buttons */}
            <div style={{ display: 'flex', alignItems: 'center', gap: '6px', flexWrap: 'wrap' }}>
              <span style={{ fontSize: '0.75rem', color: 'var(--text-muted)', fontWeight: 600 }}>
                Horários Rápidos:
              </span>
              {quickTimes.map(qt => (
                <button
                  key={qt}
                  type="button"
                  onClick={() => setTime(qt)}
                  className={`btn btn-sm ${time === qt ? 'btn-primary' : 'btn-outline'}`}
                  style={{ padding: '3px 8px', fontSize: '0.75rem', borderRadius: 'var(--radius-full)' }}
                >
                  {qt}
                </button>
              ))}
            </div>

            {/* Zone Selection Cards */}
            <div className="form-group" style={{ margin: 0 }}>
              <label className="form-label">
                <Layers size={14} style={{ display: 'inline', marginRight: '4px' }} />
                Escolha o Local / Zona do Restaurante
              </label>
              <div className="modal-zones-grid">
                {zonesConfig.map(z => (
                  <div
                    key={z.name}
                    className={`modal-zone-card ${zone === z.name ? 'active' : ''}`}
                    onClick={() => handleZoneChange(z.name)}
                  >
                    <div className="modal-zone-header">
                      <span className="modal-zone-icon">{z.icon}</span>
                      <span className="modal-zone-title">{z.label}</span>
                    </div>
                    <p className="modal-zone-desc">{z.desc}</p>
                    <span className={`modal-zone-badge ${z.name === 'Salão' ? 'multiple' : 'exclusive'}`}>
                      {z.badge}
                    </span>
                  </div>
                ))}
              </div>
            </div>

            {/* Table Selection for Salão (Optional / Specific Table) */}
            {zone === 'Salão' && (
              <div className="form-group" style={{ margin: 0 }}>
                <label className="form-label">
                  Mesa do Salão (Mesas 01 a 19)
                </label>
                <select
                  className="form-select"
                  value={selectedTableId}
                  onChange={(e) => setSelectedTableId(e.target.value)}
                >
                  <option value="">Alocação Livre no Salão (ou definir na hora)</option>
                  {tablesInSelectedZone.map(t => (
                    <option key={t.id} value={t.id}>
                      {t.label} (Capacidade sugerida: {t.capacity} pessoas)
                    </option>
                  ))}
                </select>
              </div>
            )}

            {/* Status Selector (If editing) */}
            {initialData && (
              <div className="form-group" style={{ margin: 0 }}>
                <label className="form-label">Status da Reserva</label>
                <select
                  className="form-select"
                  value={status}
                  onChange={(e) => setStatus(e.target.value)}
                >
                  <option value="Confirmed">Confirmada</option>
                  <option value="Seated">Em Atendimento (Cliente no local)</option>
                  <option value="Pending">Pendente</option>
                  <option value="Completed">Concluída (Desocupada)</option>
                  <option value="Cancelled">Cancelada</option>
                </select>
              </div>
            )}

            {/* Special Requests / Notes */}
            <div className="form-group" style={{ margin: 0 }}>
              <label className="form-label">
                <FileText size={14} style={{ display: 'inline', marginRight: '4px' }} />
                Observações & Pedidos Especiais
              </label>
              <textarea
                className="form-textarea"
                rows={2}
                placeholder="Ex: Aniversário, trazer vela; prefere mesa perto do letreiro; precisa de cadeira infantil..."
                value={specialRequests}
                onChange={(e) => setSpecialRequests(e.target.value)}
              />
            </div>
          </div>

          <div className="modal-footer">
            <button
              type="button"
              className="btn btn-outline"
              onClick={onClose}
              disabled={isSubmitting}
            >
              Cancelar
            </button>
            <button
              type="submit"
              className="btn btn-primary"
              disabled={isSubmitting}
            >
              {isSubmitting ? (
                <>
                  <div className="spinner"></div>
                  <span>Salvando...</span>
                </>
              ) : (
                <>
                  <CheckCircle2 size={16} />
                  <span>{initialData ? 'Salvar Alterações' : 'Confirmar e Alocar Reserva'}</span>
                </>
              )}
            </button>
          </div>
        </form>
      </div>
    </div>
  );
};
