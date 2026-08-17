import { api } from './api';
import { Closing, ClosingPreview, ExecuteClosingRequest, PagedResult } from '../types';

export const closingService = {
  async getCurrentPreview(): Promise<ClosingPreview> {
    const response = await api.get<ClosingPreview>('/closings/current-preview');
    return response.data;
  },

  async executeClosing(data: ExecuteClosingRequest): Promise<Closing> {
    const response = await api.post<Closing>('/closings/execute', data);
    return response.data;
  },

  async getPaged(page = 1, pageSize = 10): Promise<PagedResult<Closing>> {
    const response = await api.get<PagedResult<Closing>>('/closings', {
      params: { page, pageSize }
    });
    return response.data;
  },

  async getById(id: string): Promise<Closing> {
    const response = await api.get<Closing>(`/closings/${id}`);
    return response.data;
  }
};
