using Kursah.Data;
using Kursah.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Kursah.Data.Repositories
{
    public class TramScheduleRepository : BaseRepository<TramSchedule>
    {
        public TramScheduleRepository(RentalDbContext context) : base(context)
        {
        }

        public async Task<List<TramSchedule>> GetAllIncludingAsync(
            params Expression<Func<TramSchedule, object>>[] includeProperties)
        {
            IQueryable<TramSchedule> query = _context.Set<TramSchedule>()
                .AsNoTracking();

            foreach (var includeProperty in includeProperties)
                query = query.Include(includeProperty);

            return await query.ToListAsync();
        }

        public async Task<List<TramSchedule>> GetByTramsAndMonthAsync(
            IEnumerable<int> tramIds, int year, int month)
        {
            var start = new DateTime(year, month, 1);
            var end = start.AddMonths(1);

            return await _context.TramSchedules
                .Where(s => tramIds.Contains(s.TramId)
                            && s.StartTime >= start
                            && s.StartTime < end)
                .ToListAsync();
        }
    }
}
