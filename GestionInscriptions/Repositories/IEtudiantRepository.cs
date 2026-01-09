using Models;

namespace Repositories
{
    
    public interface IEtudiantRepository
    {
        Task<IEnumerable<Etudiant>> FindAllAsync();
    }
}
