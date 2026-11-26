using Microsoft.EntityFrameworkCore;
using RepairShop.Domain.Entities;
namespace RepairShop.Application.Common.Interfaces;
public interface IAppDbContext
{
    DbSet<Admin> Admins { get; }
    DbSet<Customer> Customers { get; }
    DbSet<Repair> Repairs { get; }
    DbSet<RepairPart> RepairParts { get; }
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}