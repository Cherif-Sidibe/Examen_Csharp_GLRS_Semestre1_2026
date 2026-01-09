using Models;

namespace Repositories
{
   
    public interface IClasseRepository
    {
        Task<IEnumerable<Classe>> FindAllAsync();
    }
}
