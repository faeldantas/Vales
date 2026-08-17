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

export interface LoginResponse {
  token: string;
  expiresAt: string;
  user: User;
}

export interface Employee {
  id: string;
  name: string;
  position: string;
  phone: string;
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
}

export interface UpdateEmployeeRequest {
  name: string;
  position: string;
  phone: string;
}

export interface EmployeeBalance {
  employeeId: string;
  employeeName: string;
  position: string;
  maxLimit: number;
  totalSpent: number;
  availableBalance: number;
  openVouchersCount: number;
}

export interface VoucherItem {
  id?: string;
  itemName: string;
  description: string;
  value: number;
  discount: number;
  netValue: number;
}

export interface Voucher {
  id: string;
  employeeId: string;
  employeeName: string;
  employeePosition: string;
  issueDate: string;
  notes?: string | null;
  isClosed: boolean;
  closingId?: string | null;
  totalValue: number;
  totalDiscount: number;
  netTotal: number;
  items: VoucherItem[];
}

export interface VoucherItemRequest {
  itemName: string;
  description: string;
  value: number;
  discount: number;
}

export interface CreateVoucherRequest {
  employeeId: string;
  notes?: string;
  items: VoucherItemRequest[];
}

export interface VoucherSummary {
  totalVouchers: number;
  totalGrossAmount: number;
  totalDiscounts: number;
  totalNetAmount: number;
  openVouchersCount: number;
  openVouchersAmount: number;
}

export interface ClosingEmployeePreview {
  employeeId: string;
  employeeName: string;
  employeePosition: string;
  totalAmountToDeduct: number;
  vouchersCount: number;
}

export interface ClosingPreview {
  year: number;
  month: number;
  totalAmountToDeduct: number;
  totalEmployeesCount: number;
  totalVouchersCount: number;
  employees: ClosingEmployeePreview[];
}

export interface ClosingItem {
  id: string;
  employeeId: string;
  employeeName: string;
  employeePosition: string;
  totalAmount: number;
  vouchersCount: number;
}

export interface Closing {
  id: string;
  year: number;
  month: number;
  closingDate: string;
  closedByUserId: string;
  closedByUserName: string;
  totalAmountDeducted: number;
  totalEmployeesCount: number;
  notes?: string | null;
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
}

export interface ApiError {
  status: number;
  title: string;
  detail: string;
  instance?: string;
}
