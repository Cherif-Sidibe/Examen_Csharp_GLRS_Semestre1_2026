using Models;

namespace Repositories
{
    public interface IAnneScolaireRepository
    {
        Task<IEnumerable<AnneScolaire>> FindAllAsync();
    }
}
