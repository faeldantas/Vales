using Microsoft.EntityFrameworkCore;
using Vales.Application.Interfaces.Security;
using Vales.Domain.Constants;
using Vales.Domain.Entities;
using Vales.Infrastructure.Persistence.Context;

namespace Vales.Infrastructure.Persistence.Seed;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(ValesDbContext context, IPasswordHasher passwordHasher)
    {
        // 1. Seed Permissions
        var permissionDefinitions = new (string Name, string Description)[]
        {
            (Permissions.EmployeeRead, "Visualizar dados e listagem de funcionários"),
            (Permissions.EmployeeCreate, "Cadastrar novos funcionários"),
            (Permissions.EmployeeUpdate, "Atualizar dados de funcionários"),
            (Permissions.EmployeeDeactivate, "Desativar e ativar funcionários"),
            (Permissions.VoucherRead, "Visualizar todos os vales emitidos"),
            (Permissions.VoucherReadOwn, "Visualizar próprios vales"),
            (Permissions.VoucherCreate, "Emitir lançamentos de vale"),
            (Permissions.VoucherClose, "Executar fechamento mensal de folha"),
            (Permissions.DashboardRead, "Visualizar métricas e painel gerencial"),
            (Permissions.UserManage, "Gerenciar usuários do sistema")
        };

        var existingPermissions = await context.Permissions.ToDictionaryAsync(p => p.Name);

        foreach (var (name, description) in permissionDefinitions)
        {
            if (!existingPermissions.ContainsKey(name))
            {
                var perm = new Permission(name, description);
                await context.Permissions.AddAsync(perm);
                existingPermissions[name] = perm;
            }
        }
        await context.SaveChangesAsync();

        // 2. Seed Roles
        var roleDefinitions = new (string Name, string Description, string[] Permissions)[]
        {
            (Roles.Administrator, "Acesso total a todas as funcionalidades do sistema", Permissions.All.ToArray()),
            (Roles.Manager, "Gestão de funcionários, emissão, consulta e fechamento de vales", new[]
            {
                Permissions.EmployeeRead,
                Permissions.EmployeeCreate,
                Permissions.EmployeeUpdate,
                Permissions.EmployeeDeactivate,
                Permissions.VoucherRead,
                Permissions.VoucherCreate,
                Permissions.VoucherClose,
                Permissions.DashboardRead
            }),
            (Roles.Employee, "Acesso padrão para consulta e lançamento de próprios vales", new[]
            {
                Permissions.VoucherCreate,
                Permissions.VoucherReadOwn
            })
        };

        var existingRoles = await context.Roles
            .Include(r => r.RolePermissions)
            .ToDictionaryAsync(r => r.Name);

        foreach (var (name, description, rolePermNames) in roleDefinitions)
        {
            if (!existingRoles.TryGetValue(name, out var role))
            {
                role = new Role(name, description);
                await context.Roles.AddAsync(role);
                existingRoles[name] = role;
            }

            foreach (var permName in rolePermNames)
            {
                if (existingPermissions.TryGetValue(permName, out var perm))
                {
                    var hasLink = role.RolePermissions.Any(rp => rp.PermissionId == perm.Id);
                    if (!hasLink)
                    {
                        role.RolePermissions.Add(new RolePermission(role.Id, perm.Id));
                    }
                }
            }
        }
        await context.SaveChangesAsync();

        // 3. Seed Sample Employees if empty
        if (!await context.Employees.AnyAsync())
        {
            var emp1 = new Employee("João Silva", "Atendente", "(88) 99876-5432");
            var emp2 = new Employee("Maria Santos", "Cozinheira", "(88) 98765-4321");
            var emp3 = new Employee("Carlos Oliveira", "Gerente Operacional", "(88) 99123-4567");
            var emp4 = new Employee("Ana Paula Souza", "Auxiliar de Cozinha", "(88) 98111-2233");

            await context.Employees.AddRangeAsync(emp1, emp2, emp3, emp4);
            await context.SaveChangesAsync();
        }

        // 4. Seed Default Users if no users exist
        if (!await context.Users.AnyAsync())
        {
            var adminRole = existingRoles[Roles.Administrator];
            var managerRole = existingRoles[Roles.Manager];
            var employeeRole = existingRoles[Roles.Employee];

            var managerEmployee = await context.Employees.FirstOrDefaultAsync(e => e.Name == "Carlos Oliveira");
            var joaoEmployee = await context.Employees.FirstOrDefaultAsync(e => e.Name == "João Silva");

            // Admin user
            var adminUser = new User(
                "admin",
                "admin@vales.local",
                passwordHasher.HashPassword("Admin@Vales2026!"),
                "Administrador Geral");
            adminUser.UserRoles.Add(new UserRole(adminUser.Id, adminRole.Id));

            // Manager user
            var managerUser = new User(
                "gerente",
                "gerente@vales.local",
                passwordHasher.HashPassword("Gerente@Vales2026!"),
                "Carlos Oliveira",
                managerEmployee?.Id);
            managerUser.UserRoles.Add(new UserRole(managerUser.Id, managerRole.Id));

            // Employee user
            var empUser = new User(
                "joao.silva",
                "joao.silva@vales.local",
                passwordHasher.HashPassword("Joao@Vales2026!"),
                "João Silva",
                joaoEmployee?.Id);
            empUser.UserRoles.Add(new UserRole(empUser.Id, employeeRole.Id));

            await context.Users.AddRangeAsync(adminUser, managerUser, empUser);
            await context.SaveChangesAsync();

            // 5. Seed initial sample vouchers for demonstration
            if (joaoEmployee != null)
            {
                var sampleVoucher1 = new Voucher(joaoEmployee.Id, "Almoço e lanche turno da manhã");
                sampleVoucher1.AddItem("Combo Pastel + Refri", "Pastel de carne com refrigerante 350ml", 22.00m, 2.00m);
                sampleVoucher1.AddItem("Café Expresso", "Café expresso especial", 6.00m, 0.00m);

                var sampleVoucher2 = new Voucher(joaoEmployee.Id, "Lanche da tarde");
                sampleVoucher2.AddItem("Misto Quente Especial", "Pão artesanal na chapa com queijo e presunto", 15.00m, 1.00m);

                await context.Vouchers.AddRangeAsync(sampleVoucher1, sampleVoucher2);
                await context.SaveChangesAsync();
            }
        }
    }
}
