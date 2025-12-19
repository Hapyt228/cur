using Kursah.Data;
using Kursah.Data.Repositories;
using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;


namespace Курсач.Services
{
    public class WorkHoursService
    {
        private readonly RentalDbContext _context;

        public WorkHoursService(RentalDbContext context)
        {
            _context = context;
        }

        public async Task RecalculateMonthlyHoursAsync(int year, int month)
        {
            var start = new DateTime(year, month, 1);
            var end = start.AddMonths(1);

            // все трамваи и смены за месяц подгружаем одним разом
            var trams = await _context.Trams.ToListAsync();
            var schedules = await _context.TramSchedules
                .Where(s => s.StartTime >= start && s.StartTime < end)
                .ToListAsync();

            var tenants = await _context.Tenants.ToListAsync();

            foreach (var tenant in tenants)
            {
                // трамваи этого машиниста
                var tenantTrams = trams.Where(t => t.TenantId == tenant.Id).Select(t => t.Id).ToList();

                if (!tenantTrams.Any())
                {
                    tenant.MonthlyWorkHours = 0;
                    continue;
                }

                // смены за месяц по его трамваям
                var tenantSchedules = schedules
                    .Where(s => tenantTrams.Contains(s.TramId))
                    .ToList();

                var hours = tenantSchedules
                    .Sum(s => (s.EndTime - s.StartTime).TotalHours);

                tenant.MonthlyWorkHours = Math.Round(hours, 2);
            }

            await _context.SaveChangesAsync();
        }


    }
}
