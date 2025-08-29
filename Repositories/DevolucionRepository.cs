using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class DevolucionRepository : GenericRepository<Devolucion>, IDevolucionRepository
    {
        public DevolucionRepository(BdContext db) : base(db) { }

        public async Task<IReadOnlyList<Devolucion>> ListByVentaAsync(int ventaId, CancellationToken ct = default)
            => await _set.AsNoTracking()
                .Include(d => d.Producto)
                .Where(d => d.VentaId == ventaId)
                .OrderByDescending(d => d.Fecha)
                .ToListAsync(ct);
    }
}
