# 📖 Wiki do Desenvolvedor — Sistema Vales

> **Guia Técnico de Arquitetura, Banco de Dados, Regras de Negócio e Desenvolvimento.**  
> Este documento foi elaborado para facilitar o entendimento, a manutenção e a evolução da plataforma por qualquer desenvolvedor da equipe.

---

## 📑 Sumário

1. [Visão Geral e Propósito](#1-visão-geral-e-propósito)
2. [Regras de Negócio Fundamentais](#2-regras-de-negócio-fundamentais)
3. [Arquitetura de Software (Clean Architecture)](#3-arquitetura-de-software-clean-architecture)
4. [Modelagem e Estrutura do Banco de Dados](#4-modelagem-e-estrutura-do-banco-de-dados)
5. [Segurança e Controle de Acesso (RBAC & Policy-Based Auth)](#5-segurança-e-controle-de-acesso-rbac--policy-based-auth)
6. [Fluxos de Execução Principais](#6-fluxos-de-execução-principais)
7. [Estrutura do Frontend (React + TypeScript)](#7-estrutura-do-frontend-react--typescript)
8. [Guia de Desenvolvimento Local & Testes](#8-guia-de-desenvolvimento-local--testes)
9. [DevOps & Ambientes](#9-devops--ambientes)

---

## 1. Visão Geral e Propósito

O **Sistema Vales** é uma solução corporativa voltada para empresas (especialmente do ramo alimentício) para o gerenciamento centralizado de:
- Consumo interno de funcionários via emissão de vales com múltiplos itens e descontos;
- Controle de limite de crédito individual por competência mensal;
- Fechamento mensal de folha com adiantamento quinzenal (Dia 20) e quitação final com desconto de vales (Dia 05);
- Histórico auditável e exportação de demonstrativos financeiros em planilha (Excel / CSV).

---

## 2. Regras de Negócio Fundamentais

```mermaid
graph TD
    A[Salário Base Mensal Ex: R$ 1.620] --> B[Dia 20: Quinzena 50% = R$ 810]
    A --> C[Consumo em Vales no Mês: Limite R$ 500]
    B --> D[Dia 05: Fechamento da Folha]
    C --> D
    D --> E["Pagamento Final Dia 05 = (Salário / 2) - Total de Vales"]
    D --> F[Reset Obrigatório do Limite Operacional para R$ 0,00]
```

### 1. Limite Individual de Vales
- Cada funcionário ativo possui um limite máximo mensal de **R$ 500,00** para emissão de vales (`DomainConstants.MaxMonthlyVoucherLimit`).
- Qualquer lançamento que faça o acumulado do funcionário no período aberto ultrapassar R$ 500,00 é **imediatamente rejeitado pelo domínio** disparando `VoucherLimitExceededException` e retornando HTTP 400.

### 2. Composição de Itens do Vale
- O vale não depende de um catálogo estático pré-cadastrado no MVP; os itens são informados no lançamento com: `Nome`, `Descrição`, `Valor Bruto` e `Desconto`.
- O valor líquido de cada item é calculado como `Valor - Desconto`. O desconto não pode ser maior ou igual ao valor bruto.

### 3. Regra de Pagamento Salarial e Fechamento (Quinzena & Dia 05)
- **Salário Base Contratual**: Padrão de R$ 1.620,00 (customizável por funcionário).
- **Quinzena (Dia 20)**: O funcionário recebe 50% do salário (R$ 810,00) como adiantamento regular.
- **Fechamento e Pagamento Final (Dia 05)**:
  - Apura-se a segunda metade do salário (`Salário Base / 2 = R$ 810,00`).
  - Subtrai-se o valor total consumido em vales no período:
    $$\text{Pagamento Dia 05} = \text{Adiantamento Quinzena} - \text{Total Vales}$$
  - Todos os funcionários ativos entram na folha de fechamento (inclusive quem não teve vales).
  - O saldo operacional dos vales de todos os funcionários é **obrigatoriamente reinicializado para R$ 0,00** para o novo período contábil, restaurando os R$ 500,00 de crédito.

---

## 3. Arquitetura de Software (Clean Architecture)

A solução segue rigorosamente os princípios de **Clean Architecture**, **SOLID** e separação de responsabilidades:

```text
Vales.slnx
│
├── 1. Vales.Domain/            # Camada mais interna (Zero dependências externas)
│   ├── Entities/               # Entidades de Domínio ricas com validação
│   ├── Exceptions/             # Exceções de Domínio tipadas
│   └── Constants/              # Constantes de negócio, Roles e Permissões
│
├── 2. Vales.Application/       # Casos de Uso e Regras da Aplicação
│   ├── DTOs/                   # Request, Response e Paginação DTOs
│   ├── Interfaces/             # Contratos de Repositórios e Serviços
│   └── Services/               # Application Services (EmployeeService, VoucherService, ClosingService...)
│
├── 3. Vales.Infrastructure/    # Implementação de I/O, Persistência e Segurança
│   ├── Persistence/Context/    # ValesDbContext (EF Core com Npgsql PostgreSQL)
│   ├── Persistence/Configs/    # Mapeamentos Fluent API para tabelas
│   ├── Persistence/Repos/      # Repositórios concretos com queries otimizadas
│   ├── Persistence/Seed/       # DatabaseSeeder (Carga inicial de permissões, perfis e admin)
│   └── Security/               # PasswordHasher (PBKDF2 SHA256) e JwtTokenGenerator
│
├── 4. Vales.API/               # Camada de Apresentação HTTP REST
│   ├── Controllers/            # Controllers finos com injeção de dependência
│   ├── Authorization/          # Policy-Based Authorization dinâmica (PermissionAuthorizationHandler)
│   └── Middleware/             # GlobalExceptionHandlingMiddleware (RFC 7807 ProblemDetails)
│
├── 5. Vales.Test/              # Testes Automatizados (xUnit + Moq + EF Core InMemory)
│   ├── Domain/                 # Testes de regras de negócio puras
│   ├── Application/            # Testes de casos de uso e limites
│   └── Infrastructure/         # Testes de persistência de repositórios
│
└── 6. Vales.Frontend/          # Single Page Application (React 18 + TypeScript + Vite)
    ├── src/contexts/           # AuthContext para sessão e permissões
    ├── src/features/           # Módulos: auth, dashboard, employees, vouchers, closing
    ├── src/services/           # Cliente Axios configurado com interceptores JWT
    ├── src/utils/              # Utilitário de exportação de planilhas CSV/Excel
    └── src/index.css           # Design System Vanilla CSS fluido e responsivo
```

---

## 4. Modelagem e Estrutura do Banco de Dados

O banco de dados relacional utiliza **PostgreSQL 17** com mapeamento via **Entity Framework Core 10**.

### Diagrama Entidade-Relacionamento (ER)

```mermaid
erDiagram
    EMPLOYEES ||--o{ VOUCHERS : "emite"
    EMPLOYEES ||--o{ MONTHLY_CLOSING_ITEMS : "possui item no fechamento"
    VOUCHERS ||--|{ VOUCHER_ITEMS : "contem itens"
    MONTHLY_CLOSINGS ||--o{ VOUCHERS : "consolida vales"
    MONTHLY_CLOSINGS ||--|{ MONTHLY_CLOSING_ITEMS : "contem demonstrativo"
    USERS ||--o{ MONTHLY_CLOSINGS : "executa fechamento"
    USERS ||--o{ USER_ROLES : "possui"
    ROLES ||--o{ USER_ROLES : "pertence a"
    ROLES ||--o{ ROLE_PERMISSIONS : "possui"
    PERMISSIONS ||--o{ ROLE_PERMISSIONS : "atribuida a"

    EMPLOYEES {
        uuid Id PK
        varchar Name
        varchar Position
        varchar Phone
        numeric BaseSalary
        boolean Active
        timestamp CreatedAt
        timestamp UpdatedAt
    }

    VOUCHERS {
        uuid Id PK
        uuid EmployeeId FK
        timestamp IssueDate
        varchar Notes
        boolean IsClosed
        uuid ClosingId FK
        timestamp CreatedAt
    }

    VOUCHER_ITEMS {
        uuid Id PK
        uuid VoucherId FK
        varchar ItemName
        varchar Description
        numeric Value
        numeric Discount
        numeric NetValue
    }

    MONTHLY_CLOSINGS {
        uuid Id PK
        int Year
        int Month
        timestamp ClosingDate
        uuid ClosedByUserId FK
        numeric TotalBaseSalary
        numeric TotalAdvanceAmount
        numeric TotalAmountDeducted
        numeric TotalFinalPaymentAmount
        int TotalEmployeesCount
        int TotalEmployeesWithDeductionsCount
        varchar Notes
    }

    MONTHLY_CLOSING_ITEMS {
        uuid Id PK
        uuid MonthlyClosingId FK
        uuid EmployeeId FK
        varchar EmployeeName
        varchar EmployeePosition
        varchar EmployeePhone
        numeric BaseSalary
        numeric AdvanceAmount
        numeric TotalAmount
        numeric FinalPaymentAmount
        int VouchersCount
    }

    USERS {
        uuid Id PK
        varchar Username UK
        varchar Email UK
        varchar FullName
        varchar PasswordHash
        uuid EmployeeId FK
        boolean Active
    }

    ROLES {
        uuid Id PK
        varchar Name UK
        varchar Description
    }

    PERMISSIONS {
        uuid Id PK
        varchar Name UK
        varchar Description
    }
```

### Detalhes das Tabelas

| Tabela | Descrição | Índices Principais |
| :--- | :--- | :--- |
| `employees` | Cadastro de colaboradores, cargos, telefones e salário base. | `IX_employees_Position`, `IX_employees_Active` |
| `vouchers` | Cabeçalho do vale lançado, data, status de fechamento e vínculo com colaborador. | `IX_vouchers_EmployeeId`, `IX_vouchers_ClosingId`, `IX_vouchers_IssueDate` |
| `voucher_items` | Itens individuais consumidos no vale (preço bruto, desconto e líquido). | `IX_voucher_items_VoucherId` |
| `monthly_closings` | Fechamento mensal consolidado (auditoria, folha bruta, quinzena, descontos e pagamento final). | `UK_monthly_closings_Year_Month` |
| `monthly_closing_items` | Linhas da folha consolidada por funcionário naquele fechamento. | `IX_monthly_closing_items_MonthlyClosingId`, `IX_monthly_closing_items_EmployeeId` |
| `users` | Usuários do sistema para autenticação administrativa e operacional. | `UK_users_Username`, `UK_users_Email` |
| `roles` & `permissions` | Perfis de acesso e permissões granulares do sistema. | `UK_roles_Name`, `UK_permissions_Name` |

---

## 5. Segurança e Controle de Acesso (RBAC & Policy-Based Auth)

O sistema implementa **Policy-Based Authorization** no ASP.NET Core:

### Matriz de Perfis e Permissões

| Permissão | Identificador | Administrador | Gerente | Funcionário |
| :--- | :--- | :---: | :---: | :---: |
| Visualizar Dashboard | `dashboard.read` | ✅ | ✅ | ❌ |
| Visualizar Funcionários | `employee.read` | ✅ | ✅ | ❌ |
| Cadastrar Funcionário | `employee.create` | ✅ | ✅ | ❌ |
| Editar Funcionário | `employee.update` | ✅ | ✅ | ❌ |
| Desativar Funcionário | `employee.deactivate` | ✅ | ❌ | ❌ |
| Emitir Vales | `voucher.create` | ✅ | ✅ | ✅ |
| Consultar Todos os Vales | `voucher.read` | ✅ | ✅ | ❌ |
| Consultar Próprios Vales | `voucher.read.own` | ✅ | ✅ | ✅ |
| Executar Fechamento | `voucher.close` | ✅ | ✅ | ❌ |
| Gestão de Usuários | `user.manage` | ✅ | ❌ | ❌ |

### Autenticação JWT
- Tokens assinados com algoritmo **HMAC-SHA256**.
- Payload inclui `sub`, `unique_name`, `email`, `role` e um array de claims `permission`.
- O `PermissionAuthorizationHandler` valida dinamicamente se o usuário possui a claim da permissão solicitada ou se pertence à Role de `Administrador` (Superusuário).

---

## 6. Fluxos de Execução Principais

### Fluxo 1: Emissão de Vale com Validação de Teto

```mermaid
sequenceDiagram
    autonumber
    actor Usuario as Operador / Gerente
    participant Frontend as Frontend SPA (React)
    participant API as VouchersController
    participant Service as VoucherService
    participant Repo as VoucherRepository
    participant DB as PostgreSQL

    Usuario->>Frontend: Seleciona Funcionário e adiciona itens
    Frontend->>Frontend: Calcula Total Líquido e verifica saldo restante
    Usuario->>Frontend: Clica em "Confirmar Lançamento"
    Frontend->>API: POST /api/vouchers { employeeId, items, notes }
    API->>Service: CreateAsync(request)
    Service->>Repo: GetCurrentOpenPeriodSpentByEmployeeIdAsync(employeeId)
    Repo->>DB: Soma dos vales com IsClosed = false
    DB-->>Repo: R$ 40,00
    Service->>Service: Valida (R$ 40,00 + NovoTotal <= R$ 500,00)
    alt Se ultrapassar R$ 500,00
        Service-->>API: Lança VoucherLimitExceededException
        API-->>Frontend: HTTP 400 ProblemDetails ("Limite do vale excedido...")
    else Se estiver dentro do limite
        Service->>Repo: AddAsync(new Voucher)
        Repo->>DB: INSERT INTO vouchers & voucher_items
        Service-->>API: VoucherResponse
        API-->>Frontend: HTTP 201 Created
        Frontend-->>Usuario: Feedback de sucesso e atualiza tabela
    end
```

---

### Fluxo 2: Fechamento Mensal de Folha (Dia 05)

```mermaid
sequenceDiagram
    autonumber
    actor Gestor as Gestor / RH
    participant Frontend as Frontend SPA
    participant API as ClosingsController
    participant Service as ClosingService
    participant Repo as ClosingRepository
    participant VoucherRepo as VoucherRepository
    participant DB as PostgreSQL

    Gestor->>Frontend: Acessa /closing (Demonstrativo da Folha)
    Frontend->>API: GET /api/closings/current-preview
    API->>Service: GetCurrentPreviewAsync()
    Service->>DB: Busca todos os colaboradores ativos e vales em aberto
    Service->>Service: Calcula Quinzena (50%), Vales e Pagamento Dia 05 por funcionário
    Service-->>Frontend: Retorna ClosingPreviewResponse com todos os colaboradores
    Gestor->>Frontend: Opcional: Clica em "Exportar Planilha (Excel / CSV)"
    Frontend-->>Gestor: Download imediato do arquivo .csv formatado
    Gestor->>Frontend: Clica em "Executar Fechamento da Folha"
    Frontend->>API: POST /api/closings/execute { year, month, notes }
    API->>Service: ExecuteClosingAsync(request, userId)
    Service->>Repo: Cria MonthlyClosing e MonthlyClosingItem para cada colaborador
    Service->>VoucherRepo: Marca todos os vales em aberto com IsClosed = true
    Service->>DB: Salva alterações (COMMIT)
    Service-->>Frontend: Retorna ClosingResponse
    Frontend-->>Gestor: Mensagem de sucesso; saldos operacionais voltam a R$ 0,00
```

---

## 7. Estrutura do Frontend (React + TypeScript)

### Diretórios e Componentes

```text
Vales.Frontend/src/
├── contexts/
│   └── AuthContext.tsx         # Provedor global de estado de autenticação e permissions
├── features/
│   ├── auth/LoginPage.tsx      # Login com botões de acesso rápido
│   ├── dashboard/DashboardPage.tsx # Painel de KPIs e consumo consolidado
│   ├── employees/EmployeesPage.tsx # Gestão de funcionários, salários e barra de limites
│   ├── vouchers/VouchersPage.tsx   # Lançamento de vales com medidor em tempo real
│   └── closing/ClosingPage.tsx     # Folha de pagamento, histórico e exportação
├── layouts/
│   └── MainLayout.tsx          # Sidebar responsiva condicionada a permissões
├── routes/
│   ├── AppRoutes.tsx           # Configuração de rotas públicas e protegidas
│   └── ProtectedRoute.tsx      # Guardião de rota por permissão (Policy Guard)
├── services/
│   ├── api.ts                  # Instância Axios com interceptor Bearer e tratamento 401
│   ├── authService.ts          # Chamadas de autenticação
│   ├── employeeService.ts      # Endpoints de colaboradores e saldos
│   ├── voucherService.ts       # Endpoints de emissão e listagem de vales
│   ├── closingService.ts       # Endpoints de prévia e fechamento
│   └── dashboardService.ts     # Agregação de métricas
├── utils/
│   └── exportPayroll.ts        # Gerador de planilhas CSV/Excel com UTF-8 BOM e totais
└── index.css                   # Design System CSS com variáveis semânticas
```

---

## 8. Guia de Desenvolvimento Local & Testes

### Pré-requisitos
- **.NET 10 SDK**
- **Node.js LTS (v20+)**
- **PostgreSQL 17** (porta 5432, banco `vales`)

### Comandos de Inicialização

#### 1. Iniciar o Backend (.NET 10 API)
```powershell
cd C:\Users\Admin\source\repos\Vales\Vales.API
dotnet run --launch-profile http
```
- Swagger acessível em: `http://localhost:5246/swagger`

#### 2. Iniciar o Frontend (Vite)
```powershell
cd C:\Users\Admin\source\repos\Vales\Vales.Frontend
npm run dev
```
- Interface Web acessível em: `http://localhost:5173`

---

### Credenciais Padrão (Seed)

| Usuário | Senha | Perfil |
| :--- | :--- | :--- |
| `admin` | `Admin@Vales2026!` | Administrador Geral (Acesso irrestrito) |
| `gerente` | `Gerente@Vales2026!` | Gerente Operacional (Funcionários, Vales e Fechamento) |
| `joao.silva` | `Joao@Vales2026!` | Funcionário (Lançamentos próprios e consulta de saldo) |

---

### Execução dos Testes Automatizados

#### Testes do Backend (xUnit):
```powershell
cd C:\Users\Admin\source\repos\Vales
dotnet test
```
*Executa 31 testes unitários cobrindo Entidades, Casos de Uso, Limite de R$ 500,00, Fechamento de Folha e Repositórios.*

#### Testes do Frontend (Vitest):
```powershell
cd C:\Users\Admin\source\repos\Vales\Vales.Frontend
npm run test
```
*Executa testes de validação de regras de desconto, cálculo de saldo restante e fechamento.*

---

## 9. DevOps & Ambientes

### Executando com Docker Compose (Stack Completo)
Para subir o banco PostgreSQL, a API e o Frontend em containers:

```powershell
cd C:\Users\Admin\source\repos\Vales
docker compose up --build
```
- **Frontend**: `http://localhost:5173`
- **Backend Swagger**: `http://localhost:7123/swagger`
- **PostgreSQL**: `localhost:5432`

### Integração Contínua (CI)
O repositório possui o pipeline [`.github/workflows/ci.yml`](file:///C:/Users/Admin/source/repos/Vales/.github/workflows/ci.yml) que realiza o build e roda 100% dos testes do Backend e do Frontend a cada push ou pull request nas branches `main`, `master` e `develop`.
