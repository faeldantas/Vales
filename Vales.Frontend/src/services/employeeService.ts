import { api } from './api';
import { CreateEmployeeRequest, Employee, EmployeeBalance, PagedResult, UpdateEmployeeRequest } from '../types';

export interface EmployeeFilterParams {
  search?: string;
  position?: string;
  activeOnly?: boolean;
  page?: number;
  pageSize?: number;
}

export const employeeService = {
  async getPaged(params?: EmployeeFilterParams): Promise<PagedResult<Employee>> {
    const response = await api.get<PagedResult<Employee>>('/employees', { params });
    return response.data;
  },

  async getById(id: string): Promise<Employee> {
    const response = await api.get<Employee>(`/employees/${id}`);
    return response.data;
  },

  async getBalance(id: string): Promise<EmployeeBalance> {
    const response = await api.get<EmployeeBalance>(`/employees/${id}/balance`);
    return response.data;
  },

  async getPositions(): Promise<string[]> {
    const response = await api.get<string[]>('/employees/positions');
    return response.data;
  },

  async create(data: CreateEmployeeRequest): Promise<Employee> {
    const response = await api.post<Employee>('/employees', data);
    return response.data;
  },

  async update(id: string, data: UpdateEmployeeRequest): Promise<Employee> {
    const response = await api.put<Employee>(`/employees/${id}`, data);
    return response.data;
  },

  async deactivate(id: string): Promise<void> {
    await api.patch(`/employees/${id}/deactivate`);
  },

  async activate(id: string): Promise<void> {
    await api.patch(`/employees/${id}/activate`);
  }
};
