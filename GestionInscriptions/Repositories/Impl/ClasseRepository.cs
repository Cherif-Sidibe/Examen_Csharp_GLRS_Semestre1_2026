using Data;
using Microsoft.EntityFrameworkCore;
using Models;

namespace Repositories
{
    public class ClasseRepository : IClasseRepository
    {
        private readonly GesInsDbContext _context;

        public ClasseRepository(GesInsDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Classe>> FindAllAsync()
        {
            return await _context.Classes.OrderBy(c => c.Libelle).ToListAsync();
        }
    }
}
