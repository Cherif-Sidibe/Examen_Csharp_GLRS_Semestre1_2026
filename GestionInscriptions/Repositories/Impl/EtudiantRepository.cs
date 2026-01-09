using Data;
using Microsoft.EntityFrameworkCore;
using Models;

namespace Repositories
{
    public class EtudiantRepository : IEtudiantRepository
    {
        private readonly GesInsDbContext _context;

        public EtudiantRepository(GesInsDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Etudiant>> FindAllAsync()
        {
            return await _context.Etudiants.OrderBy(e => e.Nom).ToListAsync();
        }
    }
}
