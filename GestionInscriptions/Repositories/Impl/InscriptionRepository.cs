using Data;
using Microsoft.EntityFrameworkCore;
using Models;

namespace Repositories
{
    public class InscriptionRepository : IInscriptionRepository
    {
        private readonly GesInsDbContext _context;

        public InscriptionRepository(GesInsDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Inscription>> FindAllAsync()
        {
            return await _context.Inscriptions
                .Include(i => i.Etudiant)
                .Include(i => i.Classe)
                .Include(i => i.AnneScolaire)
                .OrderByDescending(i => i.Date)
                .ToListAsync();
        }

        public async Task<IEnumerable<Inscription>> FindByClasseAsync(int classeId)
        {
            return await _context.Inscriptions
                .Include(i => i.Etudiant)
                .Include(i => i.Classe)
                .Include(i => i.AnneScolaire)
                .Where(i => i.ClasseId == classeId)
                .OrderByDescending(i => i.Date)
                .ToListAsync();
        }

        public async Task<Inscription> CreateAsync(Inscription inscription)
        {
            _context.Inscriptions.Add(inscription);
            await _context.SaveChangesAsync();
            return inscription;
        }
    }
}
