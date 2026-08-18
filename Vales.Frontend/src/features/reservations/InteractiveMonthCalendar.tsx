import React, { useState, useEffect } from 'react';
import {
  ChevronLeft,
  ChevronRight,
  Calendar as CalendarIcon,
  Sparkles,
  Users,
  CheckCircle2,
  Clock,
  Layers,
  Maximize2,
  Minimize2
} from 'lucide-react';
import { DayReservationsSummary } from '../../types';

interface InteractiveMonthCalendarProps {
  selectedDate: string; // "YYYY-MM-DD"
  onDateChange: (date: string) => void;
  summary: DayReservationsSummary | null;
  isLoading: boolean;
}

export const InteractiveMonthCalendar: React.FC<InteractiveMonthCalendarProps> = ({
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

  const initialDate = parseDate(selectedDate);
  const [viewYear, setViewYear] = useState<number>(initialDate.getFullYear());
  const [viewMonth, setViewMonth] = useState<number>(initialDate.getMonth()); // 0-indexed
  const [isExpanded, setIsExpanded] = useState<boolean>(true);

  // Sync view month when selectedDate changes externally
  useEffect(() => {
    const d = parseDate(selectedDate);
    setViewYear(d.getFullYear());
    setViewMonth(d.getMonth());
  }, [selectedDate]);

  const monthNames = [
    'Janeiro', 'Fevereiro', 'Março', 'Abril', 'Maio', 'Junho',
    'Julho', 'Agosto', 'Setembro', 'Outubro', 'Novembro', 'Dezembro'
  ];

  const weekDayNames = ['DOM', 'SEG', 'TER', 'QUA', 'QUI', 'SEX', 'SÁB'];

  const handlePrevMonth = () => {
    if (viewMonth === 0) {
      setViewMonth(11);
      setViewYear(prev => prev - 1);
    } else {
      setViewMonth(prev => prev - 1);
    }
  };

  const handleNextMonth = () => {
    if (viewMonth === 11) {
      setViewMonth(0);
      setViewYear(prev => prev + 1);
    } else {
      setViewMonth(prev => prev + 1);
    }
  };

  const handleGoToday = () => {
    const today = new Date();
    setViewYear(today.getFullYear());
    setViewMonth(today.getMonth());
    onDateChange(formatDateToString(today));
  };

  const handleGoTomorrow = () => {
    const tom = new Date();
    tom.setDate(tom.getDate() + 1);
    setViewYear(tom.getFullYear());
    setViewMonth(tom.getMonth());
    onDateChange(formatDateToString(tom));
  };

  // Generate days matrix for the viewMonth
  const generateCalendarDays = () => {
    const firstDayOfMonth = new Date(viewYear, viewMonth, 1);
    const startingDayOfWeek = firstDayOfMonth.getDay(); // 0 = Sunday
    const daysInMonth = new Date(viewYear, viewMonth + 1, 0).getDate();
    const daysInPrevMonth = new Date(viewYear, viewMonth, 0).getDate();

    const days = [];

    // Previous month padding days
    for (let i = startingDayOfWeek - 1; i >= 0; i--) {
      const prevDate = new Date(viewYear, viewMonth - 1, daysInPrevMonth - i);
      days.push({
        date: prevDate,
        dateString: formatDateToString(prevDate),
        dayNumber: daysInPrevMonth - i,
        isCurrentMonth: false
      });
    }

    // Current month days
    for (let day = 1; day <= daysInMonth; day++) {
      const currDate = new Date(viewYear, viewMonth, day);
      days.push({
        date: currDate,
        dateString: formatDateToString(currDate),
        dayNumber: day,
        isCurrentMonth: true
      });
    }

    // Next month padding days to complete 35 or 42 grid cells
    const remainingCells = (7 - (days.length % 7)) % 7;
    for (let day = 1; day <= remainingCells; day++) {
      const nextDate = new Date(viewYear, viewMonth + 1, day);
      days.push({
        date: nextDate,
        dateString: formatDateToString(nextDate),
        dayNumber: day,
        isCurrentMonth: false
      });
    }

    return days;
  };

  const calendarDays = generateCalendarDays();
  const todayString = formatDateToString(new Date());

  const selectedDateObj = parseDate(selectedDate);
  const selectedDateFormatted = selectedDateObj.toLocaleDateString('pt-BR', {
    weekday: 'long',
    day: 'numeric',
    month: 'long',
    year: 'numeric'
  });

  return (
    <div className="large-calendar-container card">
      {/* Top Header Controls */}
      <div className="large-calendar-header">
        <div className="large-calendar-title-group">
          <div className="calendar-badge-icon">
            <CalendarIcon size={20} />
          </div>
          <div>
            <h3 className="calendar-month-title">
              {monthNames[viewMonth]} {viewYear}
            </h3>
            <p className="calendar-subtitle">
              Selecione qualquer dia no calendário para gerenciar as reservas
            </p>
          </div>
        </div>

        <div className="large-calendar-actions">
          <button
            type="button"
            className={`btn btn-sm ${selectedDate === todayString ? 'btn-primary' : 'btn-outline'}`}
            onClick={handleGoToday}
          >
            Hoje
          </button>
          <button
            type="button"
            className="btn btn-sm btn-outline"
            onClick={handleGoTomorrow}
          >
            Amanhã
          </button>

          <div className="calendar-month-stepper">
            <button
              type="button"
              className="btn btn-outline btn-sm stepper-btn"
              onClick={handlePrevMonth}
              title="Mês Anterior"
            >
              <ChevronLeft size={18} />
            </button>
            <span className="stepper-label">
              {monthNames[viewMonth].slice(0, 3)} / {viewYear}
            </span>
            <button
              type="button"
              className="btn btn-outline btn-sm stepper-btn"
              onClick={handleNextMonth}
              title="Próximo Mês"
            >
              <ChevronRight size={18} />
            </button>
          </div>

          <button
            type="button"
            className="btn btn-outline btn-sm toggle-expand-btn"
            onClick={() => setIsExpanded(!isExpanded)}
            title={isExpanded ? 'Recolher Calendário' : 'Expandir Calendário'}
          >
            {isExpanded ? <Minimize2 size={16} /> : <Maximize2 size={16} />}
            <span>{isExpanded ? 'Recolher' : 'Expandir Grade'}</span>
          </button>
        </div>
      </div>

      {/* Expanded Interactive Calendar Grid */}
      {isExpanded && (
        <div className="large-calendar-grid-wrapper">
          {/* Weekday headers */}
          <div className="calendar-weekdays-row">
            {weekDayNames.map((wd, index) => (
              <div
                key={wd}
                className={`calendar-weekday-cell ${index === 0 || index === 6 ? 'weekend' : ''}`}
              >
                {wd}
              </div>
            ))}
          </div>

          {/* Days Grid */}
          <div className="calendar-days-grid">
            {calendarDays.map((item) => {
              const isSelected = item.dateString === selectedDate;
              const isToday = item.dateString === todayString;
              const isWeekend = item.date.getDay() === 0 || item.date.getDay() === 6;

              return (
                <div
                  key={item.dateString}
                  className={`calendar-day-tile ${
                    !item.isCurrentMonth ? 'other-month' : ''
                  } ${isSelected ? 'selected-day' : ''} ${
                    isToday ? 'today-day' : ''
                  } ${isWeekend ? 'weekend-day' : ''}`}
                  onClick={() => onDateChange(item.dateString)}
                >
                  <div className="day-tile-top">
                    <span className="day-tile-number">{item.dayNumber}</span>
                    {isToday && <span className="today-chip">Hoje</span>}
                  </div>

                  {/* Visual day indicator */}
                  {isSelected && (
                    <div className="day-tile-active-indicator">
                      <span className="active-dot"></span>
                      <span className="active-text">Visualizando</span>
                    </div>
                  )}
                </div>
              );
            })}
          </div>
        </div>
      )}

      {/* Selected Day Info Bar & Summary Metrics */}
      <div className="selected-day-banner">
        <div className="selected-day-info">
          <span className="selected-day-label">Data Selecionada:</span>
          <span className="selected-day-title">
            {selectedDateFormatted.charAt(0).toUpperCase() + selectedDateFormatted.slice(1)}
          </span>
          {selectedDate === todayString && (
            <span className="badge badge-success" style={{ marginLeft: '8px' }}>Hoje</span>
          )}
        </div>

        <div className="calendar-metrics-chips">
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
    </div>
  );
};
