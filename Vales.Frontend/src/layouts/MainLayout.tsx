import React from 'react';
import { NavLink, Outlet, useNavigate } from 'react-router-dom';
import { useAuth } from '../contexts/AuthContext';
import {
  LayoutDashboard,
  Users,
  Receipt,
  CalendarCheck,
  LogOut,
  UtensilsCrossed,
  UserCheck
} from 'lucide-react';

export const MainLayout: React.FC = () => {
  const { user, logout, hasPermission } = useAuth();
  const navigate = useNavigate();

  const handleLogout = () => {
    logout();
    navigate('/login');
  };

  return (
    <div className="app-container">
      {/* Sidebar Navigation */}
      <aside className="sidebar">
        <div className="sidebar-header">
          <div className="arriegua-logo-container">
            <img
              src="/arriegua_logo.png"
              alt="Arriégua Pastelaria"
              className="arriegua-sidebar-logo"
            />
          </div>
          <div className="logo-text">
            <h1 className="arriegua-brand-title">Arriégua</h1>
            <p className="arriegua-brand-sub">Pastelaria & Reservas</p>
          </div>
        </div>

        <div className="arriegua-sidebar-contact">
          <span className="arriegua-contact-item">📞 (88) 99447-9843</span>
          <span className="arriegua-contact-item">📸 @arrieguapastelaria</span>
        </div>

        <nav className="nav-links">
          {hasPermission('dashboard.read') && (
            <NavLink
              to="/dashboard"
              className={({ isActive }) => `nav-item ${isActive ? 'active' : ''}`}
            >
              <LayoutDashboard size={18} />
              <span>Painel Geral</span>
            </NavLink>
          )}

          {hasPermission('employee.read') && (
            <NavLink
              to="/employees"
              className={({ isActive }) => `nav-item ${isActive ? 'active' : ''}`}
            >
              <Users size={18} />
              <span>Funcionários</span>
            </NavLink>
          )}

          <NavLink
            to="/vouchers"
            className={({ isActive }) => `nav-item ${isActive ? 'active' : ''}`}
          >
            <Receipt size={18} />
            <span>Lançamentos de Vale</span>
          </NavLink>

          <NavLink
            to="/reservations"
            className={({ isActive }) => `nav-item ${isActive ? 'active' : ''}`}
          >
            <CalendarCheck size={18} />
            <span>Reservas de Mesa</span>
          </NavLink>

          {hasPermission('voucher.close') && (
            <NavLink
              to="/closing"
              className={({ isActive }) => `nav-item ${isActive ? 'active' : ''}`}
            >
              <CalendarCheck size={18} />
              <span>Fechamento Mensal</span>
            </NavLink>
          )}
        </nav>

        <div className="sidebar-footer">
          <div className="user-profile">
            <div className="user-avatar">
              {user?.fullName.charAt(0) || 'U'}
            </div>
            <div className="user-info">
              <span className="user-name" title={user?.fullName}>{user?.fullName}</span>
              <span className="user-role-badge">{user?.roles[0] || 'Usuário'}</span>
            </div>
          </div>
          <button
            onClick={handleLogout}
            className="btn btn-outline btn-sm"
            title="Sair do sistema"
            style={{ color: '#ef4444', borderColor: 'rgba(239, 68, 68, 0.3)', padding: '6px 8px' }}
          >
            <LogOut size={16} />
          </button>
        </div>
      </aside>

      {/* Main Content Area */}
      <main className="main-content">
        <header className="top-bar">
          <div style={{ display: 'flex', alignItems: 'center', gap: '8px' }}>
            <span style={{ fontSize: '0.85rem', color: 'var(--text-muted)' }}>
              Competência Vigente: <strong>{new Date().toLocaleDateString('pt-BR', { month: 'long', year: 'numeric' })}</strong>
            </span>
          </div>
          <div style={{ display: 'flex', alignItems: 'center', gap: '16px' }}>
            <div style={{ display: 'flex', alignItems: 'center', gap: '6px', fontSize: '0.825rem', color: 'var(--text-secondary)' }}>
              <UserCheck size={16} color="var(--success)" />
              <span>Conectado como <strong>{user?.username}</strong></span>
            </div>
          </div>
        </header>

        <div className="page-wrapper">
          <Outlet />
        </div>
      </main>
    </div>
  );
};
