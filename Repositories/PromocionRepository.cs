using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class PromocionRepository : GenericRepository<Promocion>, IPromocionRepository
    {
        public PromocionRepository(BdContext db) : base(db) { }

        public async Task<IReadOnlyList<Promocion>> GetVigentesAsync(DateTime fecha, CancellationToken ct = default)
            => await _set.AsNoTracking()
                .Include(p => p.Producto)
                .Where(p => p.FechaInicio <= fecha && p.FechaFin >= fecha)
                .OrderByDescending(p => p.FechaInicio)
                .ToListAsync(ct);

        public async Task<IReadOnlyList<Promocion>> GetByProductoAsync(int productoId, CancellationToken ct = default)
            => await _set.AsNoTracking()
                .Include(p => p.Producto)
                .Where(p => p.ProductoId == productoId)
                .OrderByDescending(p => p.FechaInicio)
                .ToListAsync(ct);
    }
}
