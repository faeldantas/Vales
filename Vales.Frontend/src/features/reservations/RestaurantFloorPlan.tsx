import React, { useState } from 'react';
import { TableAvailability, TableReservation, ZoneAvailability } from '../../types';
import {
  Sparkles,
  Users,
  Clock,
  Phone,
  MessageCircle,
  CheckCircle2,
  Calendar,
  Layers,
  Info,
  Maximize2
} from 'lucide-react';

interface RestaurantFloorPlanProps {
  tables: TableAvailability[];
  selectedDate: string;
  selectedTime: string;
  onTimeChange: (time: string) => void;
  onSelectTable: (table: TableAvailability) => void;
  onSelectZone: (zoneName: string) => void;
  onOpenReservationDetails?: (reservationId: string) => void;
  zoneSummaries: ZoneAvailability[];
  selectedZoneFilter: string;
  onZoneFilterChange: (zone: string) => void;
}

export const RestaurantFloorPlan: React.FC<RestaurantFloorPlanProps> = ({
  tables,
  selectedDate,
  selectedTime,
  onTimeChange,
  onSelectTable,
  onSelectZone,
  onOpenReservationDetails,
  zoneSummaries,
  selectedZoneFilter,
  onZoneFilterChange
}) => {
  const [hoveredTable, setHoveredTable] = useState<TableAvailability | null>(null);

  // Horários Rápidos solicitados: das 18h às 22h intercalando a cada 30 minutos
  const timeSlots = ['18:00', '18:30', '19:00', '19:30', '20:00', '20:30', '21:00', '21:30', '22:00'];

  const getTableColorClass = (table: TableAvailability) => {
    switch (table.status) {
      case 'Seated':
        return 'table-seated table-locked';
      case 'Reserved':
        return 'table-reserved table-locked';
      case 'Unavailable':
        return 'table-unavailable table-locked';
      default:
        return 'table-available';
    }
  };

  const getZoneSummary = (zoneName: string) => {
    return zoneSummaries.find(z => z.zone.toLowerCase() === zoneName.toLowerCase());
  };

  const handleTableClick = (table: TableAvailability) => {
    if (table.status !== 'Available') {
      // Bloqueia nova reserva. Se houver reserva ativa, abre a visualização/edição
      if (table.activeReservationId && onOpenReservationDetails) {
        onOpenReservationDetails(table.activeReservationId);
      }
      return;
    }
    // Mesa livre: abre modal de criação pré-selecionando a mesa
    onSelectTable(table);
  };

  const handleZoneClick = (zoneName: string) => {
    const summary = getZoneSummary(zoneName);
    const isExclusiveZone = zoneName !== 'Salão';
    const isBooked = isExclusiveZone && (summary?.status === 'Reserved' || summary?.status === 'Seated');

    if (isBooked) {
      // Zona exclusiva já ocupada: abre a reserva existente
      if (summary?.exclusiveReservationId && onOpenReservationDetails) {
        onOpenReservationDetails(summary.exclusiveReservationId);
      }
      return;
    }
    onSelectZone(zoneName);
  };

  const generateWhatsAppLink = (phone?: string | null, name?: string | null, tableName?: string | null) => {
    if (!phone) return '#';
    const cleanPhone = phone.replace(/\D/g, '');
    const fullPhone = cleanPhone.length <= 11 ? `55${cleanPhone}` : cleanPhone;
    const msg = encodeURIComponent(
      `Olá ${name || 'Cliente'}, confirmamos sua reserva de mesa (${tableName || 'Restaurante'}) para o dia ${selectedDate} às ${selectedTime}. Aguardamos você!`
    );
    return `https://wa.me/${fullPhone}?text=${msg}`;
  };

  const filteredTables = selectedZoneFilter === 'all'
    ? tables
    : tables.filter(t => t.zone.toLowerCase() === selectedZoneFilter.toLowerCase());

  // Count availability
  const totalTables = tables.length;
  const availableCount = tables.filter(t => t.status === 'Available').length;
  const reservedCount = tables.filter(t => t.status === 'Reserved').length;
  const seatedCount = tables.filter(t => t.status === 'Seated').length;

  const latLadoSummary = getZoneSummary('L Lado');
  const latFrenteSummary = getZoneSummary('L Frente');
  const letreiroSummary = getZoneSummary('Letreiro Arriegua');

  return (
    <div className="floor-plan-wrapper card">
      {/* Top Toolbar */}
      <div className="floor-plan-toolbar">
        <div className="floor-plan-title-section">
          <div className="floor-plan-title-row">
            <div className="badge badge-info" style={{ gap: '4px' }}>
              <Layers size={14} />
              <span>Visão Superior (Top-Down)</span>
            </div>
            <h3>Planta Baixa do Restaurante</h3>
          </div>
          <p className="text-muted" style={{ fontSize: '0.825rem' }}>
            Selecione uma zona ou clique na mesa para alocar/visualizar reservas para <strong>{selectedDate}</strong>.
          </p>
        </div>

        {/* Time slot filter for live map state */}
        <div className="floor-plan-controls">
          <div className="time-scrubber">
            <span className="time-scrubber-label">
              <Clock size={14} /> Horário no Mapa:
            </span>
            <div className="time-chips">
              {timeSlots.map(time => (
                <button
                  key={time}
                  type="button"
                  onClick={() => onTimeChange(time)}
                  className={`time-chip ${selectedTime === time ? 'active' : ''}`}
                >
                  {time}
                </button>
              ))}
            </div>
          </div>

          {/* Zone filter */}
          <div className="zone-filter-chips">
            <button
              type="button"
              className={`btn btn-sm ${selectedZoneFilter === 'all' ? 'btn-primary' : 'btn-outline'}`}
              onClick={() => onZoneFilterChange('all')}
            >
              Todas as Zonas ({totalTables})
            </button>
            <button
              type="button"
              className={`btn btn-sm ${selectedZoneFilter === 'Salão' ? 'btn-primary' : 'btn-outline'}`}
              onClick={() => onZoneFilterChange('Salão')}
            >
              Salão (01 a 19)
            </button>
            <button
              type="button"
              className={`btn btn-sm ${selectedZoneFilter === 'L Lado' ? 'btn-primary' : 'btn-outline'}`}
              onClick={() => onZoneFilterChange('L Lado')}
            >
              Lateral Lado (20 a 25)
            </button>
            <button
              type="button"
              className={`btn btn-sm ${selectedZoneFilter === 'L Frente' ? 'btn-primary' : 'btn-outline'}`}
              onClick={() => onZoneFilterChange('L Frente')}
            >
              Lateral Frente (26 a 28)
            </button>
            <button
              type="button"
              className={`btn btn-sm ${selectedZoneFilter === 'Letreiro Arriegua' ? 'btn-primary' : 'btn-outline'}`}
              onClick={() => onZoneFilterChange('Letreiro Arriegua')}
            >
              ⭐ Letreiro (29 a 31)
            </button>
          </div>
        </div>
      </div>

      {/* Legend & Stats Strip */}
      <div className="floor-plan-legend-strip">
        <div className="legend-items">
          <div className="legend-item">
            <span className="legend-dot available"></span>
            <span>Livre ({availableCount})</span>
          </div>
          <div className="legend-item">
            <span className="legend-dot reserved"></span>
            <span>Reservada ({reservedCount})</span>
          </div>
          <div className="legend-item">
            <span className="legend-dot seated"></span>
            <span>Em Atendimento ({seatedCount})</span>
          </div>
          <div className="legend-item">
            <span className="legend-dot structural"></span>
            <span>Estrutural (Não Reservável)</span>
          </div>
        </div>

        <div className="zone-status-mini-pills">
          <div
            className={`zone-pill ${latFrenteSummary?.status === 'Reserved' || latFrenteSummary?.status === 'Seated' ? 'occupied' : 'free'}`}
            onClick={() => handleZoneClick('L Frente')}
            title={latFrenteSummary?.status === 'Available' ? 'Clique para reservar a área L Frente' : 'Área já reservada (clique para ver detalhes)'}
          >
            <strong>L Frente:</strong> {latFrenteSummary?.status === 'Available' ? '🟢 Disponível' : `🟡 ${latFrenteSummary?.exclusiveCustomerName || 'Ocupada'}`}
          </div>
          <div
            className={`zone-pill ${latLadoSummary?.status === 'Reserved' || latLadoSummary?.status === 'Seated' ? 'occupied' : 'free'}`}
            onClick={() => handleZoneClick('L Lado')}
            title={latLadoSummary?.status === 'Available' ? 'Clique para reservar a área L Lado' : 'Área já reservada (clique para ver detalhes)'}
          >
            <strong>L Lado:</strong> {latLadoSummary?.status === 'Available' ? '🟢 Disponível' : `🟡 ${latLadoSummary?.exclusiveCustomerName || 'Ocupada'}`}
          </div>
          <div
            className={`zone-pill ${letreiroSummary?.status === 'Reserved' || letreiroSummary?.status === 'Seated' ? 'occupied' : 'free'}`}
            onClick={() => handleZoneClick('Letreiro Arriegua')}
            title={letreiroSummary?.status === 'Available' ? 'Clique para reservar o Letreiro Arriegua' : 'Área já reservada (clique para ver detalhes)'}
          >
            <strong>⭐ Letreiro:</strong> {letreiroSummary?.status === 'Available' ? '🟢 Disponível' : `🟡 ${letreiroSummary?.exclusiveCustomerName || 'Ocupada'}`}
          </div>
        </div>
      </div>

      {/* Main Interactive Floor Canvas matching user diagram */}
      <div className="floor-canvas-container">
        <div className="floor-plan-blueprint">
          {/* Top Border with Portão Principal and Exterior L Frente */}
          <div className="blueprint-top-gate-area">
            <div className="gate-marker main-gate">
              <span className="gate-line"></span>
              <span className="gate-label">🚪 Portão Principal</span>
              <span className="gate-line"></span>
            </div>
          </div>

          {/* Exterior Zone: Top Corridor (Arriegua on left, L Frente on right) */}
          <div className="blueprint-top-corridor">
            {/* Letreiro Arriegua (Top Left) */}
            <div
              className={`zone-box zone-letreiro ${letreiroSummary?.status === 'Reserved' || letreiroSummary?.status === 'Seated' ? 'zone-booked' : ''}`}
              onClick={() => handleZoneClick('Letreiro Arriegua')}
            >
              <div className="zone-header">
                <div className="zone-title-badge arriegua-badge">
                  <Sparkles size={13} />
                  <span>LETREIRO ARRIEGUA</span>
                  {(letreiroSummary?.status === 'Reserved' || letreiroSummary?.status === 'Seated') && (
                    <span style={{ fontSize: '0.65rem', marginLeft: 'auto', background: 'rgba(217, 119, 6, 0.2)', color: '#b45309', padding: '2px 6px', borderRadius: '9999px' }}>
                      🔒 Ocupado
                    </span>
                  )}
                </div>
                <span className="zone-subtitle">Área Nobre (Mesas 29 a 31) • Reserva Exclusiva</span>
              </div>
              <div className="zone-tables-row">
                {tables
                  .filter(t => t.zone === 'Letreiro Arriegua')
                  .map(table => (
                    <button
                      key={table.tableId}
                      type="button"
                      className={`blueprint-table booth-table ${getTableColorClass(table)}`}
                      onClick={(e) => {
                        e.stopPropagation();
                        handleTableClick(table);
                      }}
                      onMouseEnter={() => setHoveredTable(table)}
                      onMouseLeave={() => setHoveredTable(null)}
                      title={`Mesa ${table.tableNumber} - ${table.status}`}
                    >
                      <span className="table-code">{table.tableNumber < 10 ? `0${table.tableNumber}` : table.tableNumber}</span>
                      <span className="table-status-indicator"></span>
                    </button>
                  ))}
              </div>
            </div>

            {/* L Frente (Top Right Corridor) */}
            <div
              className={`zone-box zone-l-frente ${latFrenteSummary?.status === 'Reserved' || latFrenteSummary?.status === 'Seated' ? 'zone-booked' : ''}`}
              onClick={() => handleZoneClick('L Frente')}
            >
              <div className="zone-header">
                <div className="zone-title-badge">
                  <span>L FRENTE</span>
                  {(latFrenteSummary?.status === 'Reserved' || latFrenteSummary?.status === 'Seated') && (
                    <span style={{ fontSize: '0.65rem', marginLeft: 'auto', background: 'rgba(217, 119, 6, 0.2)', color: '#b45309', padding: '2px 6px', borderRadius: '9999px' }}>
                      🔒 Ocupado
                    </span>
                  )}
                </div>
                <span className="zone-subtitle">Área Externa Frontal (Mesas 26 a 28) • Reserva Exclusiva</span>
              </div>
              <div className="zone-tables-row">
                {tables
                  .filter(t => t.zone === 'L Frente')
                  .map(table => (
                    <button
                      key={table.tableId}
                      type="button"
                      className={`blueprint-table round-table ${getTableColorClass(table)}`}
                      onClick={(e) => {
                        e.stopPropagation();
                        handleTableClick(table);
                      }}
                      onMouseEnter={() => setHoveredTable(table)}
                      onMouseLeave={() => setHoveredTable(null)}
                      title={`Mesa ${table.tableNumber} - ${table.status}`}
                    >
                      <span className="table-code">{table.tableNumber}</span>
                      <span className="table-status-indicator"></span>
                    </button>
                  ))}
              </div>
            </div>
          </div>

          {/* Main Middle Row: Left Column (Açaí, WCs, Brinquedoteca), Middle (Salão 01-19), Right (L Lado 20-25 + Portão Lateral) */}
          <div className="blueprint-main-row">
            {/* Left Structural Column */}
            <div className="blueprint-left-column">
              {/* Açaí Kiosk (Non-reservable structural) */}
              <div className="structural-box acai-box">
                <div className="structural-badge acai-tag">
                  <span>🍧 AÇAÍ</span>
                </div>
                <p className="structural-note">Balcão de Atendimento</p>
                <div className="structural-visual-bars">
                  <span></span><span></span><span></span>
                </div>
              </div>

              {/* Sanitários WC & WR */}
              <div className="structural-toilets-group">
                <div className="structural-box toilet-box">
                  <span className="toilet-title">WC</span>
                  <span className="toilet-sub">Sanitário</span>
                </div>
                <div className="structural-box toilet-box">
                  <span className="toilet-title">WR</span>
                  <span className="toilet-sub">Sanitário</span>
                </div>
              </div>

              {/* Brinquedoteca / Espaço Kids (Non-reservable structural) */}
              <div className="structural-box kids-box">
                <div className="structural-badge kids-tag">
                  <span>🧸 BRINQUEDOTECA</span>
                </div>
                <p className="structural-note">Espaço Kids Infantil</p>
                <div className="kids-icons-decor">
                  <span>🎈</span><span>🧩</span><span>🎨</span>
                </div>
              </div>
            </div>

            {/* Center Main Room: SALÃO PRINCIPAL (Mesas 01 a 19 - Multiple concurrent reservations) */}
            <div
              className="zone-box zone-salao-main"
              onClick={() => handleZoneClick('Salão')}
            >
              <div className="salao-ambient-badge">
                <div className="salao-title-tag">
                  <span>🛋️ SALÃO PRINCIPAL</span>
                </div>
                <span className="salao-desc">Ambiente Interno Climatizado (Mesas 01 a 19) • Múltiplas Reservas</span>
              </div>

              {/* Salão Tables Grid */}
              <div className="salao-tables-grid">
                {tables
                  .filter(t => t.zone === 'Salão')
                  .map(table => (
                    <button
                      key={table.tableId}
                      type="button"
                      className={`blueprint-table salao-table ${table.shape === 'rectangle' ? 'table-rect' : 'table-square'} ${getTableColorClass(table)}`}
                      onClick={(e) => {
                        e.stopPropagation();
                        handleTableClick(table);
                      }}
                      onMouseEnter={() => setHoveredTable(table)}
                      onMouseLeave={() => setHoveredTable(null)}
                      title={`Mesa ${table.tableNumber} (${table.capacity}p) - ${table.status}`}
                    >
                      <div className="table-inner">
                        <span className="table-number-label">
                          {table.tableNumber < 10 ? `0${table.tableNumber}` : table.tableNumber}
                        </span>
                        {table.status !== 'Available' && (
                          <span className="table-occupant-badge" title={table.reservedCustomerName || 'Ocupada'}>
                            🔒 {table.reservedCustomerName?.split(' ')[0] || 'Ocupada'}
                          </span>
                        )}
                      </div>
                      <span className="table-status-indicator"></span>
                    </button>
                  ))}
              </div>
            </div>

            {/* Right Column: L LADO (Mesas 20 a 25) + Portão Lateral */}
            <div
              className={`zone-box zone-l-lado ${latLadoSummary?.status === 'Reserved' || latLadoSummary?.status === 'Seated' ? 'zone-booked' : ''}`}
              onClick={() => handleZoneClick('L Lado')}
            >
              <div className="zone-header vertical-header">
                <div className="zone-title-badge">
                  <span>L LADO</span>
                  {(latLadoSummary?.status === 'Reserved' || latLadoSummary?.status === 'Seated') && (
                    <span style={{ fontSize: '0.65rem', display: 'block', background: 'rgba(217, 119, 6, 0.2)', color: '#b45309', padding: '2px 6px', borderRadius: '9999px', marginTop: '2px' }}>
                      🔒 Ocupado
                    </span>
                  )}
                </div>
                <span className="zone-subtitle">Deck Lateral (20 a 25) • Reserva Única</span>
              </div>

              <div className="l-lado-tables-column">
                {tables
                  .filter(t => t.zone === 'L Lado')
                  .map(table => (
                    <button
                      key={table.tableId}
                      type="button"
                      className={`blueprint-table round-table ${getTableColorClass(table)}`}
                      onClick={(e) => {
                        e.stopPropagation();
                        handleTableClick(table);
                      }}
                      onMouseEnter={() => setHoveredTable(table)}
                      onMouseLeave={() => setHoveredTable(null)}
                      title={`Mesa ${table.tableNumber} - ${table.status}`}
                    >
                      <span className="table-code">{table.tableNumber}</span>
                      <span className="table-status-indicator"></span>
                    </button>
                  ))}
              </div>

              {/* Portão Lateral (Bottom Right) */}
              <div className="gate-marker side-gate">
                <span className="gate-line vertical"></span>
                <span className="gate-label vertical">🚪 Portão Lateral</span>
                <span className="gate-line vertical"></span>
              </div>
            </div>
          </div>
        </div>

        {/* Floating Tooltip details when hovering a table */}
        {hoveredTable && (
          <div className="table-hover-tooltip">
            <div className="tooltip-header">
              <div style={{ display: 'flex', alignItems: 'center', gap: '8px' }}>
                <span className={`status-indicator ${hoveredTable.status.toLowerCase()}`}></span>
                <strong>{hoveredTable.label}</strong>
              </div>
              <span className="badge badge-info" style={{ fontSize: '0.7rem' }}>
                Zona: {hoveredTable.zone}
              </span>
            </div>

            <div className="tooltip-body">
              <div className="tooltip-row">
                <span className="tooltip-label"><Users size={13} /> Status:</span>
                <span className={`tooltip-value status-text-${hoveredTable.status.toLowerCase()}`}>
                  {hoveredTable.status === 'Available' && '🟢 Livre para Reservar'}
                  {hoveredTable.status === 'Reserved' && '🟡 Reservada'}
                  {hoveredTable.status === 'Seated' && '🔵 Em Atendimento (Ocupada)'}
                  {hoveredTable.status === 'Unavailable' && '⚪ Indisponível'}
                </span>
              </div>

              {hoveredTable.status !== 'Available' && (
                <>
                  <div className="tooltip-row">
                    <span className="tooltip-label"><Clock size={13} /> Horário:</span>
                    <span className="tooltip-value">{hoveredTable.reservationTime || selectedTime}</span>
                  </div>
                  <div className="tooltip-row">
                    <span className="tooltip-label"><Users size={13} /> Cliente:</span>
                    <span className="tooltip-value font-bold">{hoveredTable.reservedCustomerName || 'Não informado'}</span>
                  </div>
                  {hoveredTable.reservedPartySize && (
                    <div className="tooltip-row">
                      <span className="tooltip-label">Pessoas:</span>
                      <span className="tooltip-value">{hoveredTable.reservedPartySize} pessoas</span>
                    </div>
                  )}
                  {hoveredTable.specialRequests && (
                    <div className="tooltip-row">
                      <span className="tooltip-label"><Info size={13} /> Obs:</span>
                      <span className="tooltip-value text-muted">{hoveredTable.specialRequests}</span>
                    </div>
                  )}
                  {hoveredTable.reservedCustomerPhone && (
                    <div className="tooltip-actions">
                      <a
                        href={generateWhatsAppLink(hoveredTable.reservedCustomerPhone, hoveredTable.reservedCustomerName, hoveredTable.label)}
                        target="_blank"
                        rel="noopener noreferrer"
                        className="btn btn-sm btn-accent"
                        style={{ width: '100%', fontSize: '0.75rem', padding: '4px 8px', gap: '6px' }}
                        onClick={(e) => e.stopPropagation()}
                      >
                        <MessageCircle size={14} /> Conversar no WhatsApp
                      </a>
                    </div>
                  )}
                </>
              )}

              {hoveredTable.status === 'Available' && (
                <div className="tooltip-hint">
                  💡 Clique para cadastrar reserva nesta mesa
                </div>
              )}
            </div>
          </div>
        )}
      </div>
    </div>
  );
};
