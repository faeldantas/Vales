import React, { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { useAuth } from '../../contexts/AuthContext';
import { getErrorMessage } from '../../services/api';
import { LogIn, AlertCircle, Eye, EyeOff, Info, ShieldAlert } from 'lucide-react';

type ErrorType = 'invalid_credentials' | 'account_inactive' | 'missing_credentials' | 'network' | 'unknown';

interface AuthErrorState {
  type: ErrorType;
  message: string;
  hint?: string;
}

const ERROR_MESSAGES: Record<string, AuthErrorState> = {
  missing_credentials: {
    type: 'missing_credentials',
    message: 'Usuário e senha são obrigatórios.',
    hint: 'Preencha todos os campos antes de tentar entrar.'
  },
  user_not_found: {
    type: 'invalid_credentials',
    message: 'Usuário ou senha incorretos.',
    hint: 'Verifique os dados digitados. O sistema diferencia maiúsculas de minúsculas.'
  },
  invalid_password: {
    type: 'invalid_credentials',
    message: 'Usuário ou senha incorretos.',
    hint: 'Verifique os dados digitados. O sistema diferencia maiúsculas de minúsculas.'
  },
  account_inactive: {
    type: 'account_inactive',
    message: 'Sua conta está desativada.',
    hint: 'Entre em contato com o administrador do sistema para reativar o acesso.'
  },
};

export const LoginPage: React.FC = () => {
  const [username, setUsername] = useState('');
  const [password, setPassword] = useState('');
  const [showPassword, setShowPassword] = useState(false);
  const [authError, setAuthError] = useState<AuthErrorState | null>(null);
  const [isLoading, setIsLoading] = useState(false);
  const [attempts, setAttempts] = useState(0);

  const { login } = useAuth();
  const navigate = useNavigate();

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setAuthError(null);
    setIsLoading(true);

    try {
      await login({ username: username.trim(), password });
      navigate('/');
    } catch (err: unknown) {
      setAttempts(prev => prev + 1);

      // Tenta extrair o code semântico do ProblemDetails da API
      let errorState: AuthErrorState | null = null;

      if (err && typeof err === 'object' && 'response' in err) {
        const axiosErr = err as { response?: { data?: { code?: string; detail?: string } } };
        const code = axiosErr.response?.data?.code;

        if (code && ERROR_MESSAGES[code]) {
          errorState = ERROR_MESSAGES[code];
        } else {
          // Fallback: tenta extrair a mensagem diretamente
          const detail = axiosErr.response?.data?.detail;
          if (detail?.toLowerCase().includes('inativa')) {
            errorState = ERROR_MESSAGES.account_inactive;
          } else {
            errorState = ERROR_MESSAGES.invalid_password;
          }
        }
      } else {
        const msg = getErrorMessage(err);
        if (msg.toLowerCase().includes('network') || msg.toLowerCase().includes('failed to fetch')) {
          errorState = {
            type: 'network',
            message: 'Não foi possível conectar ao servidor.',
            hint: 'Verifique sua conexão com a internet e tente novamente.'
          };
        } else {
          errorState = {
            type: 'unknown',
            message: msg || 'Ocorreu um erro inesperado.',
            hint: 'Tente novamente. Se o problema persistir, contacte o suporte.'
          };
        }
      }

      setAuthError(errorState);
    } finally {
      setIsLoading(false);
    }
  };

  const fillQuickAccess = (user: string, pass: string) => {
    setUsername(user);
    setPassword(pass);
    setAuthError(null);
  };

  const errorIconMap: Record<ErrorType, React.ReactNode> = {
    invalid_credentials: <AlertCircle size={18} />,
    account_inactive: <ShieldAlert size={18} />,
    missing_credentials: <Info size={18} />,
    network: <AlertCircle size={18} />,
    unknown: <AlertCircle size={18} />
  };

  return (
    <div style={{
      minHeight: '100vh',
      display: 'flex',
      alignItems: 'center',
      justifyContent: 'center',
      background: 'var(--bg-primary)',
      padding: '24px'
    }}>
      <div style={{ width: '100%', maxWidth: '420px' }}>
        {/* Logo / Header */}
        <div style={{ textAlign: 'center', marginBottom: '24px' }}>
          <div style={{
            width: '180px',
            height: '95px',
            margin: '0 auto 16px',
            borderRadius: '14px',
            overflow: 'hidden',
            boxShadow: 'var(--shadow-md)',
            border: '1px solid var(--border-default)',
            background: '#ffffff',
            display: 'flex',
            alignItems: 'center',
            justifyContent: 'center'
          }}>
            <img
              src="/arriegua_logo.png"
              alt="Arriégua Pastelaria"
              style={{ width: '100%', height: '100%', objectFit: 'contain' }}
            />
          </div>
          <h1 style={{ fontSize: '1.65rem', fontWeight: 800, color: 'var(--text-primary)', letterSpacing: '-0.02em', marginBottom: '4px' }}>
            Arriégua Pastelaria
          </h1>
          <p style={{ color: 'var(--text-muted)', fontSize: '0.875rem' }}>
            Plataforma de Gestão, Vales & Reservas
          </p>
          <div style={{ display: 'flex', justifyContent: 'center', gap: '12px', marginTop: '8px', fontSize: '0.775rem', color: 'var(--primary)', fontWeight: 600 }}>
            <span>📞 (88) 99447-9843</span>
            <span>•</span>
            <span>📸 @arrieguapastelaria</span>
          </div>
        </div>

        <div className="card" style={{ padding: '28px' }}>
          <form onSubmit={handleSubmit}>
            {/* Error Display */}
            {authError && (
              <div
                className={`alert ${authError.type === 'account_inactive' ? 'alert-warning' : 'alert-danger'}`}
                style={{ marginBottom: '20px', flexDirection: 'column', alignItems: 'flex-start', gap: '6px' }}
              >
                <div style={{ display: 'flex', alignItems: 'center', gap: '8px', fontWeight: 600 }}>
                  {errorIconMap[authError.type]}
                  <span>{authError.message}</span>
                </div>
                {authError.hint && (
                  <p style={{ fontSize: '0.8rem', margin: 0, paddingLeft: '26px', opacity: 0.85 }}>
                    {authError.hint}
                  </p>
                )}
                {attempts >= 3 && authError.type === 'invalid_credentials' && (
                  <p style={{ fontSize: '0.8rem', margin: 0, paddingLeft: '26px', opacity: 0.85, fontStyle: 'italic' }}>
                    Muitas tentativas sem sucesso. Certifique-se de estar usando as credenciais corretas ou contate o administrador.
                  </p>
                )}
              </div>
            )}

            <div className="form-group">
              <label className="form-label" htmlFor="login-username">Usuário</label>
              <input
                id="login-username"
                type="text"
                className={`form-input ${authError?.type === 'invalid_credentials' ? 'input-error' : ''}`}
                placeholder="Digite seu usuário"
                value={username}
                onChange={(e) => { setUsername(e.target.value); setAuthError(null); }}
                autoComplete="username"
                autoFocus
              />
            </div>

            <div className="form-group">
              <label className="form-label" htmlFor="login-password">Senha</label>
              <div style={{ position: 'relative' }}>
                <input
                  id="login-password"
                  type={showPassword ? 'text' : 'password'}
                  className={`form-input ${authError?.type === 'invalid_credentials' ? 'input-error' : ''}`}
                  placeholder="Digite sua senha"
                  value={password}
                  onChange={(e) => { setPassword(e.target.value); setAuthError(null); }}
                  autoComplete="current-password"
                  style={{ paddingRight: '44px' }}
                />
                <button
                  type="button"
                  onClick={() => setShowPassword(v => !v)}
                  style={{
                    position: 'absolute', right: '12px', top: '50%', transform: 'translateY(-50%)',
                    background: 'none', border: 'none', cursor: 'pointer', color: 'var(--text-muted)',
                    display: 'flex', alignItems: 'center', padding: '4px'
                  }}
                  tabIndex={-1}
                  title={showPassword ? 'Ocultar senha' : 'Mostrar senha'}
                >
                  {showPassword ? <EyeOff size={16} /> : <Eye size={16} />}
                </button>
              </div>
            </div>

            <button
              type="submit"
              className="btn btn-primary"
              style={{ width: '100%', marginTop: '8px', justifyContent: 'center', padding: '12px' }}
              disabled={isLoading}
            >
              {isLoading ? (
                <><div className="spinner" style={{ width: '16px', height: '16px', borderWidth: '2px' }}></div> Entrando...</>
              ) : (
                <><LogIn size={16} /> Entrar</>
              )}
            </button>
          </form>

          {/* Quick access buttons for dev/demo */}
          <div style={{ marginTop: '24px', paddingTop: '20px', borderTop: '1px solid var(--border-color)' }}>
            <p style={{ fontSize: '0.725rem', color: 'var(--text-muted)', textAlign: 'center', marginBottom: '10px', textTransform: 'uppercase', letterSpacing: '0.05em' }}>
              Acesso rápido (demonstração)
            </p>
            <div style={{ display: 'flex', gap: '6px', flexWrap: 'wrap' }}>
              {[
                { label: 'Admin', user: 'admin', pass: 'Admin@Vales2026!' },
                { label: 'Gerente', user: 'gerente', pass: 'Gerente@Vales2026!' },
                { label: 'Funcionário', user: 'joao.silva', pass: 'Joao@Vales2026!' },
              ].map(({ label, user, pass }) => (
                <button
                  key={label}
                  type="button"
                  onClick={() => fillQuickAccess(user, pass)}
                  className="btn btn-outline btn-sm"
                  style={{ flex: 1, justifyContent: 'center', fontSize: '0.75rem' }}
                >
                  {label}
                </button>
              ))}
            </div>
          </div>
        </div>

        <p style={{ textAlign: 'center', fontSize: '0.75rem', color: 'var(--text-subtle)', marginTop: '20px' }}>
          Sistema Vales © {new Date().getFullYear()}
        </p>
      </div>
    </div>
  );
};
