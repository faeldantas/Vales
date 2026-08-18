import React from 'react';
import {
  Calendar as CalendarIcon,
  ChevronLeft,
  ChevronRight,
  Clock,
  Users,
  CheckCircle2,
  AlertCircle,
  Sparkles
} from 'lucide-react';
import { DayReservationsSummary } from '../../types';

interface ReservationCalendarBarProps {
  selectedDate: string; // "yyyy-MM-dd"
  onDateChange: (newDate: string) => void;
  summary: DayReservationsSummary | null;
  isLoading: boolean;
}

export const ReservationCalendarBar: React.FC<ReservationCalendarBarProps> = ({
  selectedDate,
  onDateChange,
  summary,
  isLoading
}) => {
  const parseDate = (dStr: string) => {
    const [year, month, day] = dStr.split('-').map(Number);
    return new Date(year, month - 1, day);
  };

  const formatDateToString = (d: Date) => {
    const year = d.getFullYear();
    const month = String(d.getMonth() + 1).padStart(2, '0');
    const day = String(d.getDate()).padStart(2, '0');
    return `${year}-${month}-${day}`;
  };

  const currentDateObj = parseDate(selectedDate);

  const handlePrevDay = () => {
    const prev = new Date(currentDateObj);
    prev.setDate(prev.getDate() - 1);
    onDateChange(formatDateToString(prev));
  };

  const handleNextDay = () => {
    const next = new Date(currentDateObj);
    next.setDate(next.getDate() + 1);
    onDateChange(formatDateToString(next));
  };

  const handleSetToday = () => {
    onDateChange(formatDateToString(new Date()));
  };

  const handleSetTomorrow = () => {
    const tomorrow = new Date();
    tomorrow.setDate(tomorrow.getDate() + 1);
    onDateChange(formatDateToString(tomorrow));
  };

  const isToday = selectedDate === formatDateToString(new Date());
  const isTomorrow = (() => {
    const t = new Date();
    t.setDate(t.getDate() + 1);
    return selectedDate === formatDateToString(t);
  })();

  const formattedDayTitle = currentDateObj.toLocaleDateString('pt-BR', {
    weekday: 'long',
    day: 'numeric',
    month: 'long',
    year: 'numeric'
  });

  return (
    <div className="calendar-bar card">
      {/* Date Navigation Left Section */}
      <div className="calendar-nav-section">
        <div className="calendar-quick-buttons">
          <button
            type="button"
            className={`btn btn-sm ${isToday ? 'btn-primary' : 'btn-outline'}`}
            onClick={handleSetToday}
          >
            Hoje
          </button>
          <button
            type="button"
            className={`btn btn-sm ${isTomorrow ? 'btn-primary' : 'btn-outline'}`}
            onClick={handleSetTomorrow}
          >
            Amanhã
          </button>
        </div>

        <div className="calendar-controls">
          <button
            type="button"
            className="btn btn-outline btn-sm date-arrow-btn"
            onClick={handlePrevDay}
            title="Dia Anterior"
          >
            <ChevronLeft size={18} />
          </button>

          <div className="date-display-box">
            <CalendarIcon size={16} className="date-icon" />
            <span className="date-text-formatted">
              {formattedDayTitle.charAt(0).toUpperCase() + formattedDayTitle.slice(1)}
            </span>
            <input
              type="date"
              className="hidden-date-picker-input"
              value={selectedDate}
              onChange={(e) => e.target.value && onDateChange(e.target.value)}
              title="Clique para escolher data no calendário"
            />
          </div>

          <button
            type="button"
            className="btn btn-outline btn-sm date-arrow-btn"
            onClick={handleNextDay}
            title="Próximo Dia"
          >
            <ChevronRight size={18} />
          </button>
        </div>
      </div>

      {/* Summary Metrics Chips Right Section */}
      <div className="calendar-metrics-section">
        <div className="summary-stat-chip">
          <span className="stat-chip-label">Total Reservas:</span>
          <span className="stat-chip-value primary">{summary?.totalReservations ?? 0}</span>
        </div>

        <div className="summary-stat-chip">
          <span className="stat-chip-label">Confirmadas:</span>
          <span className="stat-chip-value success">{summary?.confirmedCount ?? 0}</span>
        </div>

        <div className="summary-stat-chip">
          <span className="stat-chip-label">Em Atendimento:</span>
          <span className="stat-chip-value info">{summary?.seatedCount ?? 0}</span>
        </div>

        <div className="summary-stat-chip">
          <span className="stat-chip-label">Pessoas Esperadas:</span>
          <span className="stat-chip-value accent">
            <Users size={13} style={{ display: 'inline', marginRight: '3px' }} />
            {summary?.totalGuestsExpected ?? 0}
          </span>
        </div>

        <div className="summary-stat-chip">
          <span className="stat-chip-label">Mesas Livres:</span>
          <span className="stat-chip-value warning">{summary?.availableTablesCount ?? 0}</span>
        </div>
      </div>
    </div>
  );
};
