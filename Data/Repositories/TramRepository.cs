using Kursah.Data;
using Kursah.Data.Interfaces;
using Kursah.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Kursah.Data.Repositories
{
    // Наследуем от базового репозитория, работающего с Tram
    public class TramRepository : BaseRepository<Tram>
    {
        public TramRepository(RentalDbContext context) : base(context)
        {
        }

        // Получить все трамваи, включая связанную информацию о маршруте (Route)
        public override async Task<IEnumerable<Tram>> GetAllAsync()
        {
            return await _dbSet.Include(t => t.Route).ToListAsync();
        }

        // Обновление маршрута трамвая
        public async Task UpdateRouteAsync(string tramId, int? routeId)
        {
            var tram = await GetByIdAsync(tramId);
            if (tram != null)
            {
                tram.RouteId = routeId ?? 0; // 0 или null, в зависимости от того, как вы хотите обрабатывать "Без маршрута"
                Update(tram);
                await SaveChangesAsync();
            }
        }

        public async Task<List<Tram>> GetAllIncludingAsync(params Expression<Func<Tram, object>>[] includeProperties)
        {
            IQueryable<Tram> query = _context.Set<Tram>()
                .AsNoTracking();

            foreach (var includeProperty in includeProperties)
            {
                query = query.Include(includeProperty);
            }

            return await query.ToListAsync();
        }

        public IQueryable<Tram> GetQueryable()
        {
            // Возвращает IQueryable для дальнейшей настройки (Include, Where, AsNoTracking)
            return _context.Set<Tram>();
        }

        public async Task UpdateRouteAsync(int tramId, int newRouteId)
        {
            // Находим трамвай по ID
            var tram = await _context.Trams.FindAsync(tramId);

            if (tram != null)
            {
                // Обновляем только RouteId
                tram.RouteId = newRouteId;

                // Указываем EF Core отслеживать только изменение RouteId,
                // но проще просто вызвать SaveChangesAsync()

                // _context.Entry(tram).Property(t => t.RouteId).IsModified = true; // Более сложный, но чистый способ

                await _context.SaveChangesAsync();
            }
        }


    }
}