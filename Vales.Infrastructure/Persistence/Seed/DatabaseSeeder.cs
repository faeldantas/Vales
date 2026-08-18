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
            (Permissions.UserManage, "Gerenciar usuários do sistema"),
            (Permissions.ReservationRead, "Visualizar reservas e mapa de mesas"),
            (Permissions.ReservationCreate, "Cadastrar novas reservas de mesa"),
            (Permissions.ReservationUpdate, "Editar e gerenciar status de reservas"),
            (Permissions.ReservationDelete, "Cancelar e excluir reservas de mesa")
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
            (Roles.Manager, "Gestão de funcionários, emissão, consulta, fechamento de vales e reservas", new[]
            {
                Permissions.EmployeeRead,
                Permissions.EmployeeCreate,
                Permissions.EmployeeUpdate,
                Permissions.EmployeeDeactivate,
                Permissions.VoucherRead,
                Permissions.VoucherCreate,
                Permissions.VoucherClose,
                Permissions.DashboardRead,
                Permissions.ReservationRead,
                Permissions.ReservationCreate,
                Permissions.ReservationUpdate,
                Permissions.ReservationDelete
            }),
            (Roles.Employee, "Acesso padrão para consulta e lançamento de próprios vales e reservas", new[]
            {
                Permissions.VoucherCreate,
                Permissions.VoucherReadOwn,
                Permissions.ReservationRead,
                Permissions.ReservationCreate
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

        // 6. Seed Restaurant Tables if empty
        if (!await context.RestaurantTables.AnyAsync())
        {
            var tables = new List<RestaurantTable>
            {
                // Salão (Mesas 01 a 19)
                new(1, "M01", "Mesa 01", "Salão", isExclusiveZone: false, capacity: 4, positionX: 32, positionY: 30, shape: "square"),
                new(2, "M02", "Mesa 02", "Salão", isExclusiveZone: false, capacity: 4, positionX: 44, positionY: 30, shape: "square"),
                new(3, "M03", "Mesa 03", "Salão", isExclusiveZone: false, capacity: 4, positionX: 56, positionY: 30, shape: "square"),
                new(4, "M04", "Mesa 04", "Salão", isExclusiveZone: false, capacity: 4, positionX: 68, positionY: 30, shape: "square"),
                new(5, "M05", "Mesa 05", "Salão", isExclusiveZone: false, capacity: 4, positionX: 32, positionY: 45, shape: "square"),
                new(6, "M06", "Mesa 06", "Salão", isExclusiveZone: false, capacity: 4, positionX: 44, positionY: 45, shape: "square"),
                new(7, "M07", "Mesa 07", "Salão", isExclusiveZone: false, capacity: 4, positionX: 56, positionY: 45, shape: "square"),
                new(8, "M08", "Mesa 08", "Salão", isExclusiveZone: false, capacity: 4, positionX: 68, positionY: 45, shape: "square"),
                new(9, "M09", "Mesa 09", "Salão", isExclusiveZone: false, capacity: 4, positionX: 32, positionY: 60, shape: "square"),
                new(10, "M10", "Mesa 10", "Salão", isExclusiveZone: false, capacity: 4, positionX: 44, positionY: 60, shape: "square"),
                new(11, "M11", "Mesa 11", "Salão", isExclusiveZone: false, capacity: 4, positionX: 56, positionY: 60, shape: "square"),
                new(12, "M12", "Mesa 12", "Salão", isExclusiveZone: false, capacity: 4, positionX: 68, positionY: 60, shape: "square"),
                new(13, "M13", "Mesa 13", "Salão", isExclusiveZone: false, capacity: 4, positionX: 32, positionY: 75, shape: "square"),
                new(14, "M14", "Mesa 14", "Salão", isExclusiveZone: false, capacity: 4, positionX: 44, positionY: 75, shape: "square"),
                new(15, "M15", "Mesa 15", "Salão", isExclusiveZone: false, capacity: 4, positionX: 56, positionY: 75, shape: "square"),
                new(16, "M16", "Mesa 16", "Salão", isExclusiveZone: false, capacity: 4, positionX: 68, positionY: 75, shape: "square"),
                new(17, "M17", "Mesa 17", "Salão", isExclusiveZone: false, capacity: 6, positionX: 38, positionY: 88, shape: "rectangle"),
                new(18, "M18", "Mesa 18", "Salão", isExclusiveZone: false, capacity: 6, positionX: 50, positionY: 88, shape: "rectangle"),
                new(19, "M19", "Mesa 19", "Salão", isExclusiveZone: false, capacity: 6, positionX: 62, positionY: 88, shape: "rectangle"),

                // Lateral Lado (Mesas 20 a 25) - Área Exclusiva
                new(20, "M20", "Mesa 20", "L Lado", isExclusiveZone: true, capacity: 4, positionX: 83, positionY: 25, shape: "round"),
                new(21, "M21", "Mesa 21", "L Lado", isExclusiveZone: true, capacity: 4, positionX: 83, positionY: 38, shape: "round"),
                new(22, "M22", "Mesa 22", "L Lado", isExclusiveZone: true, capacity: 4, positionX: 83, positionY: 51, shape: "round"),
                new(23, "M23", "Mesa 23", "L Lado", isExclusiveZone: true, capacity: 4, positionX: 83, positionY: 64, shape: "round"),
                new(24, "M24", "Mesa 24", "L Lado", isExclusiveZone: true, capacity: 4, positionX: 83, positionY: 77, shape: "round"),
                new(25, "M25", "Mesa 25", "L Lado", isExclusiveZone: true, capacity: 4, positionX: 83, positionY: 90, shape: "round"),

                // Lateral Frente (Mesas 26 a 28) - Área Exclusiva
                new(26, "M26", "Mesa 26", "L Frente", isExclusiveZone: true, capacity: 4, positionX: 55, positionY: 10, shape: "round"),
                new(27, "M27", "Mesa 27", "L Frente", isExclusiveZone: true, capacity: 4, positionX: 68, positionY: 10, shape: "round"),
                new(28, "M28", "Mesa 28", "L Frente", isExclusiveZone: true, capacity: 4, positionX: 80, positionY: 10, shape: "round"),

                // Letreiro Arriegua (Mesas 29 a 31) - Área Exclusiva
                new(29, "M29", "Mesa 29", "Letreiro Arriegua", isExclusiveZone: true, capacity: 4, positionX: 12, positionY: 10, shape: "booth"),
                new(30, "M30", "Mesa 30", "Letreiro Arriegua", isExclusiveZone: true, capacity: 4, positionX: 22, positionY: 10, shape: "booth"),
                new(31, "M31", "Mesa 31", "Letreiro Arriegua", isExclusiveZone: true, capacity: 4, positionX: 32, positionY: 10, shape: "booth")
            };

            await context.RestaurantTables.AddRangeAsync(tables);
            await context.SaveChangesAsync();
        }

        // 7. Seed Initial Sample Reservations if empty
        if (!await context.Reservations.AnyAsync())
        {
            var today = DateOnly.FromDateTime(DateTime.Today);
            var m02 = await context.RestaurantTables.FirstOrDefaultAsync(t => t.TableNumber == 2);
            var m06 = await context.RestaurantTables.FirstOrDefaultAsync(t => t.TableNumber == 6);
            var m17 = await context.RestaurantTables.FirstOrDefaultAsync(t => t.TableNumber == 17);

            var res1 = new TableReservation(
                customerName: "Camila Rodrigues",
                customerPhone: "(88) 99765-4321",
                reservationDate: today,
                reservationTime: new TimeSpan(19, 30, 0),
                partySize: 4,
                zone: "Salão",
                restaurantTableId: m02?.Id,
                specialRequests: "Aniversário de casamento - se possível vela/sobremesa",
                status: ReservationStatuses.Confirmed);

            var res2 = new TableReservation(
                customerName: "Lucas Mendonça",
                customerPhone: "(88) 98877-6655",
                reservationDate: today,
                reservationTime: new TimeSpan(20, 0, 0),
                partySize: 6,
                zone: "Salão",
                restaurantTableId: m17?.Id,
                specialRequests: "Cadeira para criança / bebê",
                status: ReservationStatuses.Seated);

            var res3 = new TableReservation(
                customerName: "Mariana Alencar",
                customerPhone: "(88) 99122-3344",
                reservationDate: today,
                reservationTime: new TimeSpan(19, 0, 0),
                partySize: 12,
                zone: "L Lado",
                restaurantTableId: null,
                specialRequests: "Confraternização de equipe do escritório",
                status: ReservationStatuses.Confirmed);

            var res4 = new TableReservation(
                customerName: "Rafael Vasconcelos",
                customerPhone: "(88) 98133-7788",
                reservationDate: today,
                reservationTime: new TimeSpan(20, 30, 0),
                partySize: 4,
                zone: "Letreiro Arriegua",
                restaurantTableId: null,
                specialRequests: "Preferência junto ao letreiro para fotos",
                status: ReservationStatuses.Confirmed);

            await context.Reservations.AddRangeAsync(res1, res2, res3, res4);
            await context.SaveChangesAsync();
        }
    }
}
