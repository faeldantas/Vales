import { api } from './api';
import {
  CreateReservationRequest,
  DayReservationsSummary,
  ReservationFilterParams,
  RestaurantTable,
  TableAvailability,
  TableReservation,
  UpdateReservationRequest,
  UpdateReservationStatusRequest
} from '../types';

export const reservationService = {
  async getReservations(params?: ReservationFilterParams): Promise<TableReservation[]> {
    const response = await api.get<TableReservation[]>('/reservations', { params });
    return response.data;
  },

  async getSummary(date?: string): Promise<DayReservationsSummary> {
    const response = await api.get<DayReservationsSummary>('/reservations/summary', {
      params: date ? { date } : undefined
    });
    return response.data;
  },

  async getById(id: string): Promise<TableReservation> {
    const response = await api.get<TableReservation>(`/reservations/${id}`);
    return response.data;
  },

  async create(data: CreateReservationRequest): Promise<TableReservation> {
    const response = await api.post<TableReservation>('/reservations', data);
    return response.data;
  },

  async update(id: string, data: UpdateReservationRequest): Promise<TableReservation> {
    const response = await api.put<TableReservation>(`/reservations/${id}`, data);
    return response.data;
  },

  async updateStatus(id: string, data: UpdateReservationStatusRequest): Promise<TableReservation> {
    const response = await api.patch<TableReservation>(`/reservations/${id}/status`, data);
    return response.data;
  },

  async delete(id: string): Promise<void> {
    await api.delete(`/reservations/${id}`);
  },

  async getTables(activeOnly: boolean = true): Promise<RestaurantTable[]> {
    const response = await api.get<RestaurantTable[]>('/tables', {
      params: { activeOnly }
    });
    return response.data;
  },

  async getTablesAvailability(date?: string, time?: string): Promise<TableAvailability[]> {
    const response = await api.get<TableAvailability[]>('/tables/availability', {
      params: { date, time }
    });
    return response.data;
  }
};
