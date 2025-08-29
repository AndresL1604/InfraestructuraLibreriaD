using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class VentaRepository : GenericRepository<Venta>, IVentaRepository
    {
        public VentaRepository(BdContext db) : base(db) { }

        public async Task<Venta?> GetWithDetailsAsync(int id, CancellationToken ct = default)
            => await _set.AsNoTracking()
                .Include(v => v.Cliente)
                .Include(v => v.Detalles)
                    .ThenInclude(d => d.Producto)
                .FirstOrDefaultAsync(v => v.Id == id, ct);

        public async Task<decimal> GetTotalDiaAsync(DateTime fecha, CancellationToken ct = default)
        {
            var inicio = fecha.Date;
            var finExcl = inicio.AddDays(1);

            return await _set.AsNoTracking()
                .Where(v => v.Fecha >= inicio && v.Fecha < finExcl)
                .SumAsync(v => (decimal?)v.Total ?? 0m, ct);
        }

        public async Task<IReadOnlyList<Venta>> ListByClienteAsync(int clienteId, CancellationToken ct = default)
            => await _set.AsNoTracking()
                .Where(v => v.ClienteId == clienteId)
                .OrderByDescending(v => v.Fecha)
                .ToListAsync(ct);
    }
}
