using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Models;
using Repositories;
using Services;

namespace Controllers
{
    public class InscriptionController : Controller, IInscriptionController
    {
        private readonly IInscriptionService _inscriptionService;
        private readonly IEtudiantRepository _etudiantRepository;
        private readonly IClasseRepository _classeRepository;
        private readonly IAnneScolaireRepository _anneScolaireRepository;

        public InscriptionController(
            IInscriptionService inscriptionService,
            IEtudiantRepository etudiantRepository,
            IClasseRepository classeRepository,
            IAnneScolaireRepository anneScolaireRepository)
        {
            _inscriptionService = inscriptionService;
            _etudiantRepository = etudiantRepository;
            _classeRepository = classeRepository;
            _anneScolaireRepository = anneScolaireRepository;
        }


        public async Task<IActionResult> Index(int? classeId)
        {
            IEnumerable<Inscription> inscriptions;
            if (classeId.HasValue && classeId.Value > 0)
            {
                inscriptions = await _inscriptionService.FindByClasseAsync(classeId.Value);
            }
            else
            {
                inscriptions = await _inscriptionService.FindAllAsync();
            }

            var classes = await _classeRepository.FindAllAsync();
            ViewBag.Classes = new SelectList(classes, "Id", "Libelle", classeId);
            ViewBag.SelectedClasseId = classeId;

            return View(inscriptions);
        }


        public async Task<IActionResult> Create()
        {
            await PopulateDropdowns();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Inscription inscription)
        {
            if (ModelState.IsValid)
            {
                await _inscriptionService.CreateAsync(inscription);
                return RedirectToAction(nameof(Index));
            }

            await PopulateDropdowns(inscription);
            return View(inscription);
        }

        private async Task PopulateDropdowns(Inscription? inscription = null)
        {
            var etudiants = await _etudiantRepository.FindAllAsync();
            var classes = await _classeRepository.FindAllAsync();
            var annees = await _anneScolaireRepository.FindAllAsync();

            ViewBag.Etudiants = new SelectList(
                etudiants.Select(e => new { e.Id, NomComplet = $"{e.Prenom} {e.Nom}" }),
                "Id", "NomComplet", inscription?.EtudiantId);

            ViewBag.Classes = new SelectList(classes, "Id", "Libelle", inscription?.ClasseId);
            ViewBag.AnneesScolaires = new SelectList(annees, "Id", "Libelle", inscription?.AnneScolaireId);
        }
    }
}

