using Kursah.Data;
using Kursah.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using System;

namespace Kursah.Data.Repositories
{
    public class IncidentRepository : BaseRepository<Incident>
    {
        public IncidentRepository(RentalDbContext context) : base(context)
        {
        }

        public async Task<List<Incident>> GetAllIncludingAsync(params Expression<Func<Incident, object>>[] includeProperties)
        {
            IQueryable<Incident> query = _context.Set<Incident>()
                .AsNoTracking();

            foreach (var includeProperty in includeProperties)
            {
                query = query.Include(includeProperty);
            }

            return await query.ToListAsync();
        }

        public async Task<List<Incident>> GetAllWithTramAndDriverAsync()
        {
            return await _context.Set<Incident>()
                .Include(i => i.Tram)
                    .ThenInclude(t => t.Tenant)
                .AsNoTracking()
                .ToListAsync();
        }
    }
}