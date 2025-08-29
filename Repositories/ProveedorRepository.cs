using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class ProveedorRepository : GenericRepository<Proveedor>, IProveedorRepository
    {
        public ProveedorRepository(BdContext db) : base(db) { }

        public async Task<Proveedor?> GetByDocumentoAsync(string documento, CancellationToken ct = default)
            => await _set.AsNoTracking().FirstOrDefaultAsync(p => p.Documento == documento, ct);
    }
}
