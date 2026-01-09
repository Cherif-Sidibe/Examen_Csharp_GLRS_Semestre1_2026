using Data;
using Microsoft.EntityFrameworkCore;
using Models;

namespace Repositories
{

    public class AnneScolaireRepository : IAnneScolaireRepository
    {
        private readonly GesInsDbContext _context;

        public AnneScolaireRepository(GesInsDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<AnneScolaire>> FindAllAsync()
        {
            return await _context.AnneScolaires.OrderByDescending(a => a.Code).ToListAsync();
        }
    }
}
