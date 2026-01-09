using Microsoft.AspNetCore.Mvc;
using Models;

namespace Controllers
{
    
    public interface IInscriptionController
    {
        
        Task<IActionResult> Index(int? classeId);
        Task<IActionResult> Create();
        Task<IActionResult> Create(Inscription inscription);
    }
}
