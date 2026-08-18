import React, { useState, useEffect } from 'react';
import { reservationService } from '../../services/reservationService';
import {
  CreateReservationRequest,
  DayReservationsSummary,
  RestaurantTable,
  TableAvailability,
  TableReservation,
  UpdateReservationRequest
} from '../../types';
import { getErrorMessage } from '../../services/api';
import { RestaurantFloorPlan } from './RestaurantFloorPlan';
import { InteractiveMonthCalendar } from './InteractiveMonthCalendar';
import { ReservationList } from './ReservationList';
import { ReservationModal } from './ReservationModal';
import {
  Plus,
  RefreshCw,
  Layers,
  ListFilter,
  Users,
  CheckCircle2,
  CalendarCheck,
  Clock,
  Sparkles,
  AlertCircle
} from 'lucide-react';

export const ReservationsPage: React.FC = () => {
  const getTodayString = () => {
    const d = new Date();
    const year = d.getFullYear();
    const month = String(d.getMonth() + 1).padStart(2, '0');
    const day = String(d.getDate()).padStart(2, '0');
    return `${year}-${month}-${day}`;
  };

  const [selectedDate, setSelectedDate] = useState<string>(getTodayString());
  const [selectedTime, setSelectedTime] = useState<string>('19:30');
  const [viewMode, setViewMode] = useState<'floorplan' | 'list'>('floorplan');
  const [zoneFilter, setZoneFilter] = useState<string>('all');

  const [reservations, setReservations] = useState<TableReservation[]>([]);
  const [tables, setTables] = useState<RestaurantTable[]>([]);
  const [tablesAvailability, setTablesAvailability] = useState<TableAvailability[]>([]);
  const [summary, setSummary] = useState<DayReservationsSummary | null>(null);

  const [isLoading, setIsLoading] = useState<boolean>(true);
  const [isSubmitting, setIsSubmitting] = useState<boolean>(false);
  const [error, setError] = useState<string | null>(null);
  const [modalError, setModalError] = useState<string | null>(null);
  const [successMessage, setSuccessMessage] = useState<string | null>(null);

  // Modal states
  const [isModalOpen, setIsModalOpen] = useState<boolean>(false);
  const [editingReservation, setEditingReservation] = useState<TableReservation | null>(null);
  const [selectedTableForModal, setSelectedTableForModal] = useState<TableAvailability | null>(null);
  const [selectedZoneForModal, setSelectedZoneForModal] = useState<string | null>(null);

  useEffect(() => {
    loadData();
  }, [selectedDate, selectedTime]);

  const loadData = async () => {
    setIsLoading(true);
    setError(null);
    try {
      const [resList, summaryData, tablesList, availList] = await Promise.all([
        reservationService.getReservations({ date: selectedDate }),
        reservationService.getSummary(selectedDate),
        reservationService.getTables(true),
        reservationService.getTablesAvailability(selectedDate, selectedTime)
      ]);

      setReservations(resList);
      setSummary(summaryData);
      setTables(tablesList);
      setTablesAvailability(availList);
    } catch (err) {
      setError(getErrorMessage(err));
    } finally {
      setIsLoading(false);
    }
  };

  const handleOpenCreateModal = (table?: TableAvailability, zoneName?: string) => {
    setEditingReservation(null);
    setSelectedTableForModal(table || null);
    setSelectedZoneForModal(zoneName || null);
    setModalError(null);
    setIsModalOpen(true);
  };

  const handleOpenEditModal = (reservation: TableReservation) => {
    setEditingReservation(reservation);
    setSelectedTableForModal(null);
    setSelectedZoneForModal(null);
    setModalError(null);
    setIsModalOpen(true);
  };

  const handleOpenReservationById = (reservationId: string) => {
    const res = reservations.find(r => r.id === reservationId);
    if (res) {
      handleOpenEditModal(res);
    }
  };

  const handleModalSubmit = async (
    data: CreateReservationRequest | UpdateReservationRequest,
    id?: string
  ) => {
    setIsSubmitting(true);
    setModalError(null);
    try {
      if (id) {
        await reservationService.update(id, data as UpdateReservationRequest);
        setSuccessMessage('Reserva atualizada com sucesso!');
      } else {
        await reservationService.create(data as CreateReservationRequest);
        setSuccessMessage('Reserva cadastrada e alocada com sucesso!');
      }
      setIsModalOpen(false);
      await loadData();
      setTimeout(() => setSuccessMessage(null), 5000);
    } catch (err) {
      setModalError(getErrorMessage(err));
    } finally {
      setIsSubmitting(false);
    }
  };

  const handleUpdateStatus = async (id: string, newStatus: string) => {
    try {
      await reservationService.updateStatus(id, { status: newStatus });
      setSuccessMessage(`Status da reserva alterado para ${newStatus}.`);
      await loadData();
      setTimeout(() => setSuccessMessage(null), 4000);
    } catch (err) {
      setError(getErrorMessage(err));
    }
  };

  const handleDelete = async (id: string) => {
    try {
      await reservationService.delete(id);
      setSuccessMessage('Reserva cancelada/excluída com sucesso.');
      await loadData();
      setTimeout(() => setSuccessMessage(null), 4000);
    } catch (err) {
      setError(getErrorMessage(err));
    }
  };

  return (
    <div className="reservations-page">
      {/* Page Header */}
      <div className="page-header" style={{ marginBottom: '20px', display: 'flex', justifyContent: 'space-between', alignItems: 'flex-start', flexWrap: 'wrap', gap: '16px' }}>
        <div>
          <div style={{ display: 'flex', alignItems: 'center', gap: '8px', marginBottom: '4px' }}>
            <span className="badge badge-info" style={{ gap: '4px' }}>
              <CalendarCheck size={13} />
              <span>Alocação & Mapa de Mesas</span>
            </span>
          </div>
          <h1 style={{ fontSize: '1.75rem', fontWeight: 800 }}>Reservas de Mesas</h1>
          <p style={{ color: 'var(--text-muted)', fontSize: '0.9rem' }}>
            Controle visual do restaurante, alocação de mesas e confirmações automáticas via WhatsApp.
          </p>
        </div>

        <div style={{ display: 'flex', alignItems: 'center', gap: '10px' }}>
          <button
            type="button"
            className="btn btn-outline"
            onClick={loadData}
            disabled={isLoading}
            title="Atualizar dados"
          >
            <RefreshCw size={16} className={isLoading ? 'spinner-rotate' : ''} />
            <span>Atualizar</span>
          </button>

          <button
            type="button"
            className="btn btn-primary"
            onClick={() => handleOpenCreateModal()}
          >
            <Plus size={18} />
            <span>Nova Reserva</span>
          </button>
        </div>
      </div>

      {/* Notifications */}
      {successMessage && (
        <div className="alert alert-success" style={{ animation: 'fadeIn 200ms ease' }}>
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

      {/* KPI Cards Row */}
      <div className="kpi-grid">
        <div className="kpi-card">
          <div className="kpi-info">
            <h4>Total de Reservas</h4>
            <div className="kpi-value">{summary?.totalReservations ?? 0}</div>
            <p className="kpi-subtext">No dia {selectedDate}</p>
          </div>
          <div className="kpi-icon primary">
            <CalendarCheck size={22} />
          </div>
        </div>

        <div className="kpi-card">
          <div className="kpi-info">
            <h4>Confirmadas</h4>
            <div className="kpi-value" style={{ color: 'var(--success)' }}>
              {summary?.confirmedCount ?? 0}
            </div>
            <p className="kpi-subtext">Prontas para recepção</p>
          </div>
          <div className="kpi-icon success">
            <CheckCircle2 size={22} />
          </div>
        </div>

        <div className="kpi-card">
          <div className="kpi-info">
            <h4>Em Atendimento</h4>
            <div className="kpi-value" style={{ color: 'var(--accent)' }}>
              {summary?.seatedCount ?? 0}
            </div>
            <p className="kpi-subtext">Clientes acomodados</p>
          </div>
          <div className="kpi-icon accent">
            <Users size={22} />
          </div>
        </div>

        <div className="kpi-card">
          <div className="kpi-info">
            <h4>Vagas Disponíveis</h4>
            <div className="kpi-value" style={{ color: 'var(--warning)' }}>
              {summary?.availableTablesCount ?? 0}
            </div>
            <p className="kpi-subtext">Mesas livres no mapa</p>
          </div>
          <div className="kpi-icon warning">
            <Sparkles size={22} />
          </div>
        </div>
      </div>

      {/* Interactive Large Month Calendar */}
      <InteractiveMonthCalendar
        selectedDate={selectedDate}
        onDateChange={setSelectedDate}
        summary={summary}
        isLoading={isLoading}
      />

      {/* View Mode Switcher Tabs */}
      <div className="view-mode-tabs-wrapper" style={{ marginTop: '20px', marginBottom: '16px', display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
        <div className="view-mode-buttons">
          <button
            type="button"
            className={`view-tab-btn ${viewMode === 'floorplan' ? 'active' : ''}`}
            onClick={() => setViewMode('floorplan')}
          >
            <Layers size={16} />
            <span>Planta Baixa Interativa (Top-Down)</span>
          </button>
          <button
            type="button"
            className={`view-tab-btn ${viewMode === 'list' ? 'active' : ''}`}
            onClick={() => setViewMode('list')}
          >
            <ListFilter size={16} />
            <span>Lista de Reservas do Dia ({reservations.length})</span>
          </button>
        </div>

        <span style={{ fontSize: '0.8rem', color: 'var(--text-muted)' }}>
          Horário de referência: <strong>{selectedTime}</strong>
        </span>
      </div>

      {/* Active Tab View */}
      {viewMode === 'floorplan' ? (
        <RestaurantFloorPlan
          tables={tablesAvailability}
          selectedDate={selectedDate}
          selectedTime={selectedTime}
          onTimeChange={setSelectedTime}
          onSelectTable={(tbl) => handleOpenCreateModal(tbl)}
          onSelectZone={(zn) => handleOpenCreateModal(undefined, zn)}
          onOpenReservationDetails={handleOpenReservationById}
          zoneSummaries={summary?.zones || []}
          selectedZoneFilter={zoneFilter}
          onZoneFilterChange={setZoneFilter}
        />
      ) : (
        <ReservationList
          reservations={reservations}
          selectedDate={selectedDate}
          onEdit={handleOpenEditModal}
          onUpdateStatus={handleUpdateStatus}
          onDelete={handleDelete}
          isLoading={isLoading}
        />
      )}

      {/* Create / Edit Modal */}
      <ReservationModal
        isOpen={isModalOpen}
        onClose={() => setIsModalOpen(false)}
        onSubmit={handleModalSubmit}
        initialData={editingReservation}
        initialTable={selectedTableForModal}
        initialZone={selectedZoneForModal}
        selectedDate={selectedDate}
        tables={tables}
        isSubmitting={isSubmitting}
        error={modalError}
      />
    </div>
  );
};
