using Models;

namespace Repositories
{
   
    public interface IInscriptionRepository
    {
        Task<IEnumerable<Inscription>> FindAllAsync();
        Task<IEnumerable<Inscription>> FindByClasseAsync(int classeId);
        Task<Inscription> CreateAsync(Inscription inscription);
    }
}
