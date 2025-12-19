using Kursah.Data.Interfaces;
using Kursah.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace Kursah.Data.Repositories
{
    public class RouteRepository : BaseRepository<RouteModel>
    {
        public RouteRepository(RentalDbContext context) : base(context)
        {
        }
    }
}