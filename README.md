# Sistema Vales — Plataforma de Gestão de Vales Corporativos

Plataforma corporativa completa para controle e emissão de vales para consumo de funcionários de empresa do ramo alimentício, com limite mensal acumulado de até **R$ 500,00**, fechamento mensal no **dia 5** com reset obrigatório de saldo e histórico auditável, controle de acesso baseado em **Policy-Based Authorization** e autenticação **JWT**.

> 📚 **Documentação Técnica Completa**: Consulte o arquivo [WIKI.md](file:///C:/Users/Admin/source/repos/Vales/WIKI.md) para o guia arquitetural detalhado, diagramas de sequência, modelagem do banco de dados e regras de negócio.

---

## 🏗️ Arquitetura do Sistema

O projeto adota os princípios de **Clean Architecture**, **Clean Code** e **SOLID**, distribuído nas seguintes camadas:

```text
Vales/
├── Vales.Domain/            # Núcleo de Domínio (Entidades puras, regras de negócio, sem dependências externas)
├── Vales.Application/       # Casos de Uso (DTOs, Interfaces de repositórios e serviços, Application Services)
├── Vales.Infrastructure/    # Persistência (EF Core, PostgreSQL, Repositórios, JWT, Hasher PBKDF2, Seeder)
├── Vales.API/               # Exposição HTTP REST (Controllers, Middleware ProblemDetails, Policies, Swagger)
├── Vales.Test/              # Testes Automatizados Backend (Domínio, Casos de Uso, Limite R$ 500, Repositórios)
└── Vales.Frontend/          # Interface Web SPA (React 18 + TypeScript + Vite + Design System CSS)
```

---

## 📋 Regras de Negócio Fundamentais

1. **Limite Máximo Mensal**: Cada funcionário tem um teto de consumo de **R$ 500,00** por competência mensal.
2. **Validação Rígida de Limite**: Tentativas de emissão que ultrapassem o saldo disponível do funcionário são recusadas pelo domínio e retornam HTTP 400 com erro amigável.
3. **Itens com Desconto**: O vale registra os itens consumidos (Nome, Descrição, Valor, Desconto), sendo o valor líquido computado como `Valor - Desconto`.
4. **Fechamento Mensal (Dia 5)**:
   - Todo o saldo acumulado no período é consolidado e lançado para desconto em folha.
   - O saldo operacional do funcionário volta obrigatoriamente para **R$ 0,00** no novo ciclo.
   - Preserva-se o histórico e auditoria permanente do fechamento.
5. **Segurança & Permissões**:
   - Controle granular `User -> Role -> Permission`.
   - Autorização baseada em políticas no ASP.NET Core (`[Authorize(Policy = "voucher.close")]`).

---

## 🔑 Credenciais Padrão para Teste (Seed Inicial)

O sistema popula automaticamente os perfis e usuários abaixo na primeira inicialização:

| Perfil | Usuário (Login) | Senha | Nível de Acesso |
| :--- | :--- | :--- | :--- |
| **Administrador** | `admin` | `Admin@Vales2026!` | Acesso irrestrito a todas as funcionalidades |
| **Gerente** | `gerente` | `Gerente@Vales2026!` | Gestão de funcionários, emissão, consulta e fechamento de folha |
| **Funcionário** | `joao.silva` | `Joao@Vales2026!` | Consulta de saldo e emissão de vales próprios |

---

## 🚀 Como Executar o Projeto Localmente

### Pré-requisitos
- [.NET 10 SDK](https://dotnet.microsoft.com/)
- [Node.js LTS (v20+)](https://nodejs.org/)
- [PostgreSQL 17+](https://www.postgresql.org/) (ou Docker)

### 1. Executando o Backend (.NET 10 API)
```bash
# Navegar até a API
cd Vales.API

# Executar a API (as migrations e seeds rodam automaticamente no startup)
dotnet run
```
- **Swagger / OpenAPI**: Acesse `https://localhost:7123/swagger` (ou `http://localhost:5246/swagger`)
- **Documentação de Endpoints**:
  - `POST /api/auth/login` — Autenticação e retorno de Token JWT
  - `GET /api/auth/me` — Dados e permissões do usuário logado
  - `GET /api/employees` — Listagem com filtros por cargo, nome e paginação
  - `POST /api/employees` — Cadastro de novo funcionário
  - `GET /api/employees/{id}/balance` — Consulta de limite (R$ 500), gasto e saldo
  - `POST /api/vouchers` — Emissão de vale com itens e validação de limite
  - `GET /api/closings/current-preview` — Prévia do fechamento da competência atual
  - `POST /api/closings/execute` — Execução do fechamento e reset de saldo
  - `GET /api/dashboard/metrics` — KPIs consolidados do painel administrativo
  - `GET /api/reservations` — Listagem de reservas por dia com filtros e busca
  - `GET /api/reservations/summary` — Métricas e sumário diário de ocupação por zona
  - `POST /api/reservations` — Cadastro e alocação de reserva com validação de zonas
  - `PATCH /api/reservations/{id}/status` — Troca rápida de status (Confirmada, Ocupada, etc.)
  - `GET /api/tables` — Listagem das 31 mesas oficiais do restaurante
  - `GET /api/tables/availability` — Status de ocupação em tempo real para a planta baixa

### 2. Executando o Frontend (React + TypeScript + Vite)
```bash
# Em outro terminal, navegar até o Frontend
cd Vales.Frontend

# Instalar dependências (caso não tenha instalado)
npm install

# Iniciar servidor de desenvolvimento
npm run dev
```
- **URL da Aplicação**: Acesse `http://localhost:5173`

---

## 🐳 Executando com Docker Compose

Para subir toda a infraestrutura (PostgreSQL + API + Frontend) em containers:
```bash
docker compose up --build
```
- **Frontend**: `http://localhost:5173`
- **Backend API**: `http://localhost:7123/swagger`
- **PostgreSQL**: `localhost:5432`

---

## 🧪 Executando os Testes Automatizados

### Backend (xUnit)
```bash
dotnet test
```
*Executa testes unitários de Domínio, Casos de Uso, Serviços da Aplicação, Regra dos R$ 500,00, Reservas de Mesa e Repositórios com InMemory provider.*

### Frontend (Vitest)
```bash
cd Vales.Frontend
npm run test
```
*Executa testes de validação de regras de negócio de cálculo de vales, descontos, limites e alocação de reservas.*

---

## 📦 Épicos Entregues

- `[FOUND-01]` — Configuração da solução .NET 10, DI, Middleware RFC 7807 ProblemDetails e Tratamento Global de Erros.
- `[EMP-01]` — Módulo de Funcionários (Entidade, Repositório, Paginação, Filtro por Cargo, Atualização e Desativação).
- `[AUTH-01]` — Módulo de Identidade e Acesso (User, Role, Permission, Hasher PBKDF2, JWT Token, Policy-Based Authorization).
- `[VOU-01]` — Módulo de Vales (Emissão, Itens, Descontos, Regra de Limite R$ 500,00, Histórico).
- `[CLOSE-01]` — Módulo de Fechamento de Folha (Cálculo do período dia 5, Snapshot histórico, Reset de saldo para R$ 0,00).
- `[MGMT-01]` — Painel Gerencial & Dashboard (KPIs de consumo, previsão de desconto em folha e funcionários ativos).
- `[RES-01]` — Módulo de Reservas de Mesas & Planta Baixa Interativa (Calendário diário, Mapa Top-Down fiel ao croqui com 31 mesas, Zonas exclusivas e múltiplas, Ação rápida WhatsApp).
- `[FRONT-01]` — Interface Web Moderna (React + TypeScript + Vite, Design System CSS, Login, Dashboard, Gestão de Vales com Medidor em Tempo Real e Planta Baixa).
- `[TEST-01]` — Cobertura completa de testes automatizados unitários e de integração no Backend (50 testes) e Frontend (7 testes).
- `[DEVOPS-01]` — Dockerfiles multi-stage, Docker Compose e GitHub Actions CI Workflow.
