using Kursah.Data.Interfaces;
using Kursah.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace Kursah.Data.Repositories
{
    public class TenantRepository : BaseRepository<Tenant>
    {
        public TenantRepository(RentalDbContext context) : base(context)
        {
        }

        // Пример специфической логики: поиск по полному имени
        public async Task<Tenant> GetByFullNameAsync(string fullName)
        {
            return await _dbSet.FirstOrDefaultAsync(t => t.TenantName == fullName);
        }
    }
}