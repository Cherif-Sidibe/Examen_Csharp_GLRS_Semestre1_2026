using Models;

namespace Services
{
 
    public interface IInscriptionService
    {
        Task<IEnumerable<Inscription>> FindAllAsync();
        Task<IEnumerable<Inscription>> FindByClasseAsync(int classeId);
        Task<Inscription> CreateAsync(Inscription inscription);
    }
}

