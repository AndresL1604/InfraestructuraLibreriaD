using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class AlertaStockRepository : GenericRepository<AlertaStock>, IAlertaStockRepository
    {
        public AlertaStockRepository(BdContext db) : base(db) { }

        public async Task<IReadOnlyList<AlertaStock>> ListByProductoAsync(int productoId, CancellationToken ct = default)
            => await _set.AsNoTracking()
                .Include(a => a.Producto)
                .Where(a => a.ProductoId == productoId)
                .OrderByDescending(a => a.Fecha)
                .ToListAsync(ct);

        // Opcional: incluir Producto en listado general
        public override async Task<IReadOnlyList<AlertaStock>> ListAsync(CancellationToken ct = default)
            => await _set.AsNoTracking()
                .Include(a => a.Producto)
                .OrderByDescending(a => a.Fecha)
                .ToListAsync(ct);
    }
}
