import React from 'react';
import { Routes, Route, Navigate } from 'react-router-dom';
import { LoginPage } from '../features/auth/LoginPage';
import { DashboardPage } from '../features/dashboard/DashboardPage';
import { EmployeesPage } from '../features/employees/EmployeesPage';
import { VouchersPage } from '../features/vouchers/VouchersPage';
import { ClosingPage } from '../features/closing/ClosingPage';
import { ReservationsPage } from '../features/reservations/ReservationsPage';
import { MainLayout } from '../layouts/MainLayout';
import { ProtectedRoute } from './ProtectedRoute';

export const AppRoutes: React.FC = () => {
  return (
    <Routes>
      {/* Public Route */}
      <Route path="/login" element={<LoginPage />} />

      {/* Protected Routes inside MainLayout */}
      <Route element={<ProtectedRoute />}>
        <Route element={<MainLayout />}>
          <Route path="/" element={<Navigate to="/dashboard" replace />} />
          <Route path="/dashboard" element={<DashboardPage />} />
          <Route path="/vouchers" element={<VouchersPage />} />
          <Route path="/reservations" element={<ReservationsPage />} />

          {/* Policy-Restricted Routes */}
          <Route element={<ProtectedRoute requiredPermission="employee.read" />}>
            <Route path="/employees" element={<EmployeesPage />} />
          </Route>

          <Route element={<ProtectedRoute requiredPermission="voucher.close" />}>
            <Route path="/closing" element={<ClosingPage />} />
          </Route>
        </Route>
      </Route>

      {/* Fallback */}
      <Route path="*" element={<Navigate to="/dashboard" replace />} />
    </Routes>
  );
};
