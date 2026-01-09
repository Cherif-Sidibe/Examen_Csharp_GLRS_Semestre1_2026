using Models;
using Repositories;

namespace Services
{
    
    public class InscriptionService : IInscriptionService
    {
        private readonly IInscriptionRepository _inscriptionRepository;

        public InscriptionService(IInscriptionRepository inscriptionRepository)
        {
            _inscriptionRepository = inscriptionRepository;
        }

        public async Task<IEnumerable<Inscription>> FindAllAsync()
        {
            return await _inscriptionRepository.FindAllAsync();
        }

        public async Task<IEnumerable<Inscription>> FindByClasseAsync(int classeId)
        {
            return await _inscriptionRepository.FindByClasseAsync(classeId);
        }

        public async Task<Inscription> CreateAsync(Inscription inscription)
        {
            inscription.Date = DateTime.Now;
            return await _inscriptionRepository.CreateAsync(inscription);
        }
    }
}

