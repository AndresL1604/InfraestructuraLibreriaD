using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class ClienteRepository : GenericRepository<Cliente>, IClienteRepository
    {
        public ClienteRepository(BdContext db) : base(db) { }

        public async Task<Cliente?> GetByDocumentoAsync(string documento, CancellationToken ct = default)
            => await _set.AsNoTracking().FirstOrDefaultAsync(c => c.Documento == documento, ct);
    }
}
