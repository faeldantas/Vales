export interface User {
  id: string;
  username: string;
  email: string;
  fullName: string;
  employeeId?: string | null;
  employeeName?: string | null;
  active: boolean;
  roles: string[];
  permissions: string[];
}

export interface LoginRequest {
  username: string;
  password: string;
}

export interface AuthResponse {
  token: string;
  expiresAt: string;
  user: User;
}

export type LoginResponse = AuthResponse;
export type VoucherSummary = Voucher;

export interface Employee {
  id: string;
  name: string;
  position: string;
  phone: string;
  baseSalary: number;
  fortnightAdvance: number; // Dia 20 (50% do salário = 810,00)
  active: boolean;
  currentMonthSpent: number;
  availableBalance: number;
  createdAt: string;
  updatedAt: string;
}

export interface CreateEmployeeRequest {
  name: string;
  position: string;
  phone: string;
  baseSalary?: number;
}

export interface UpdateEmployeeRequest {
  name: string;
  position: string;
  phone: string;
  baseSalary?: number;
}

export interface EmployeeBalance {
  employeeId: string;
  employeeName: string;
  baseSalary: number;
  fortnightAdvance: number;
  maxMonthlyLimit: number;
  totalSpent: number;
  availableBalance: number;
}

export interface VoucherItem {
  id: string;
  itemName: string;
  description?: string;
  value: number;
  discount: number;
  netValue: number;
}

export interface VoucherItemRequest {
  itemName: string;
  description?: string;
  value: number;
  discount: number;
}

export interface Voucher {
  id: string;
  employeeId: string;
  employeeName: string;
  employeePosition: string;
  issueDate: string;
  notes?: string;
  isClosed: boolean;
  closingId?: string | null;
  totalValue: number;
  totalDiscount: number;
  netTotal: number;
  items: VoucherItem[];
}

export interface CreateVoucherRequest {
  employeeId: string;
  notes?: string;
  items: VoucherItemRequest[];
}

export interface ClosingEmployeePreview {
  employeeId: string;
  employeeName: string;
  employeePosition: string;
  employeePhone: string;
  baseSalary: number;
  advanceAmount: number; // Pago na quinzena (dia 20 - 50%)
  totalAmountToDeduct: number; // Total consumido em vales
  finalPaymentAmount: number; // Pago no dia 05 (advanceAmount - totalAmountToDeduct)
  totalNetSalary: number; // Total líquido recebido no mês (advanceAmount + finalPaymentAmount)
  vouchersCount: number;
}

export interface ClosingPreview {
  year: number;
  month: number;
  totalBaseSalary: number; // Total da folha bruta
  totalAdvanceAmount: number; // Total pago na quinzena (dia 20)
  totalAmountToDeduct: number; // Total de vales descontados
  totalFinalPaymentAmount: number; // Total a pagar no dia 05
  totalNetPayroll: number; // Total líquido geral da folha
  totalEmployeesCount: number; // Total de funcionários
  totalEmployeesWithDeductionsCount: number; // Funcionários com desconto
  totalVouchersCount: number; // Total de vales
  employees: ClosingEmployeePreview[];
}

export interface ClosingItem {
  id: string;
  employeeId: string;
  employeeName: string;
  employeePosition: string;
  employeePhone?: string;
  baseSalary: number;
  advanceAmount: number;
  totalAmount: number;
  finalPaymentAmount: number;
  totalNetSalary?: number;
  vouchersCount: number;
}

export interface Closing {
  id: string;
  year: number;
  month: number;
  closingDate: string;
  closedByUserId: string;
  closedByUserName: string;
  totalBaseSalary?: number;
  totalAdvanceAmount: number;
  totalAmountDeducted: number;
  totalFinalPaymentAmount: number;
  totalNetPayroll?: number;
  totalEmployeesCount: number;
  totalEmployeesWithDeductionsCount?: number;
  notes?: string;
  items?: ClosingItem[];
}

export interface ExecuteClosingRequest {
  year: number;
  month: number;
  notes?: string;
}

export interface DashboardMetrics {
  totalEmployees: number;
  activeEmployees: number;
  inactiveEmployees: number;
  currentPeriodTotalConsumed: number;
  currentPeriodTotalVouchers: number;
  projectedPayrollDeduction: number;
  averageVoucherValue: number;
  employeesWithVouchersThisPeriod: number;
  recentVouchers: Voucher[];
}

export interface PagedResult<T> {
  items: T[];
  totalCount: number;
  page: number;
  pageSize: number;
  totalPages: number;
  hasPreviousPage: boolean;
  hasNextPage: boolean;
}

export interface ApiError {
  type?: string;
  title?: string;
  status?: number;
  detail?: string;
  instance?: string;
  errors?: Record<string, string[]>;
}

// ─── Table Reservations ─────────────────────────────────────────────────────

export type ReservationStatus = 'Pending' | 'Confirmed' | 'Seated' | 'Completed' | 'Cancelled' | 'NoShow';

export interface RestaurantTable {
  id: string;
  tableNumber: number;
  code: string;
  label: string;
  zone: string;
  isExclusiveZone: boolean;
  capacity: number;
  positionX: number;
  positionY: number;
  shape: 'square' | 'round' | 'rectangle' | 'booth' | string;
  isActive: boolean;
}

export interface TableReservation {
  id: string;
  customerName: string;
  customerPhone: string;
  reservationDate: string; // "yyyy-MM-dd"
  reservationTime: string; // "HH:mm"
  partySize: number;
  zone: string;
  restaurantTableId?: string | null;
  tableNumber?: number | null;
  tableCode?: string | null;
  tableLabel?: string | null;
  status: ReservationStatus | string;
  specialRequests?: string | null;
  createdByUserId?: string | null;
  createdAt: string;
  updatedAt?: string | null;
}

export interface CreateReservationRequest {
  customerName: string;
  customerPhone: string;
  reservationDate: string;
  reservationTime: string;
  partySize: number;
  zone: string;
  restaurantTableId?: string | null;
  specialRequests?: string | null;
  status?: string;
}

export interface UpdateReservationRequest {
  customerName: string;
  customerPhone: string;
  reservationDate: string;
  reservationTime: string;
  partySize: number;
  zone: string;
  restaurantTableId?: string | null;
  specialRequests?: string | null;
  status?: string;
}

export interface UpdateReservationStatusRequest {
  status: string;
  reason?: string;
}

export interface TableAvailability {
  tableId: string;
  tableNumber: number;
  code: string;
  label: string;
  zone: string;
  isExclusiveZone: boolean;
  capacity: number;
  positionX: number;
  positionY: number;
  shape: string;
  isActive: boolean;
  status: 'Available' | 'Reserved' | 'Seated' | 'Unavailable' | string;
  activeReservationId?: string | null;
  reservedCustomerName?: string | null;
  reservedCustomerPhone?: string | null;
  reservationTime?: string | null;
  reservedPartySize?: number | null;
  specialRequests?: string | null;
}

export interface ZoneAvailability {
  zone: string;
  isExclusiveZone: boolean;
  status: 'Available' | 'Reserved' | 'Seated' | string;
  totalTablesCount: number;
  availableTablesCount: number;
  reservedTablesCount: number;
  exclusiveReservationId?: string | null;
  exclusiveCustomerName?: string | null;
  exclusiveCustomerPhone?: string | null;
  exclusiveReservationTime?: string | null;
  exclusivePartySize?: number | null;
}

export interface DayReservationsSummary {
  date: string;
  totalReservations: number;
  confirmedCount: number;
  seatedCount: number;
  pendingCount: number;
  completedCount: number;
  cancelledCount: number;
  totalGuestsExpected: number;
  availableTablesCount: number;
  zones: ZoneAvailability[];
}

export interface ReservationFilterParams {
  date?: string;
  status?: string;
  zone?: string;
  tableId?: string;
  search?: string;
}
