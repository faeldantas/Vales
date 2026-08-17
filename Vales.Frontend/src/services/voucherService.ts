import { api } from './api';
import { CreateVoucherRequest, PagedResult, Voucher, VoucherSummary } from '../types';

export interface VoucherFilterParams {
  employeeId?: string;
  isClosed?: boolean;
  startDate?: string;
  endDate?: string;
  page?: number;
  pageSize?: number;
}

export const voucherService = {
  async getPaged(params?: VoucherFilterParams): Promise<PagedResult<Voucher>> {
    const response = await api.get<PagedResult<Voucher>>('/vouchers', { params });
    return response.data;
  },

  async getById(id: string): Promise<Voucher> {
    const response = await api.get<Voucher>(`/vouchers/${id}`);
    return response.data;
  },

  async getByEmployee(employeeId: string): Promise<Voucher[]> {
    const response = await api.get<Voucher[]>(`/vouchers/employee/${employeeId}`);
    return response.data;
  },

  async getSummary(): Promise<VoucherSummary> {
    const response = await api.get<VoucherSummary>('/vouchers/summary');
    return response.data;
  },

  async create(data: CreateVoucherRequest): Promise<Voucher> {
    const response = await api.post<Voucher>('/vouchers', data);
    return response.data;
  }
};
