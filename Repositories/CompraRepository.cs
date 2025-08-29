using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class CompraRepository : GenericRepository<Compra>, ICompraRepository
    {
        public CompraRepository(BdContext db) : base(db) { }

        public async Task<Compra?> GetWithDetailsAsync(int id, CancellationToken ct = default)
            => await _set.AsNoTracking()
                .Include(c => c.Proveedor)
                .Include(c => c.Detalles)
                    .ThenInclude(d => d.Producto)
                .FirstOrDefaultAsync(c => c.Id == id, ct);

        public async Task<IReadOnlyList<Compra>> ListByProveedorAsync(int proveedorId, CancellationToken ct = default)
            => await _set.AsNoTracking()
                .Where(c => c.ProveedorId == proveedorId)
                .OrderByDescending(c => c.Fecha)
                .ToListAsync(ct);
    }
}
