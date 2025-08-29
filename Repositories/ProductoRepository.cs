using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class ProductoRepository : GenericRepository<Producto>, IProductoRepository
    {
        public ProductoRepository(BdContext db) : base(db) { }

        public async Task<IReadOnlyList<Producto>> GetLowStockAsync(CancellationToken ct = default)
            => await _set.AsNoTracking()
                .Where(p => p.Stock <= p.StockMinimo)
                .OrderBy(p => p.Nombre)
                .ToListAsync(ct);

        public async Task<IReadOnlyList<Producto>> SearchAsync(string texto, CancellationToken ct = default)
        {
            texto = (texto ?? string.Empty).ToLower();
            return await _set.AsNoTracking()
                .Where(p => p.Nombre.ToLower().Contains(texto) || p.Categoria.ToLower().Contains(texto))
                .OrderBy(p => p.Nombre)
                .ToListAsync(ct);
        }
    }
}
