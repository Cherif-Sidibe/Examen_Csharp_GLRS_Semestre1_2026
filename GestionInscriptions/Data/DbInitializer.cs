using Models;

namespace Data
{
    /// <summary>
    /// Implémentation de l'initialisation de la base de données
    /// Principe SOLID : Single Responsibility - Une seule responsabilité (seed data)
    /// </summary>
    public class DbInitializer : IDbInitializer
    {
        private readonly GesInsDbContext _context;

        public DbInitializer(GesInsDbContext context)
        {
            _context = context;
        }

        public void Initialize()
        {
            _context.Database.EnsureCreated();
            InitializeEtudiants();
            InitializeClasses();
            InitializeAnneesScolaires();
        }

        private void InitializeEtudiants()
        {
            // Vérifier si des étudiants existent déjà
            if (_context.Etudiants.Any())
                return;

            var etudiants = new Etudiant[]
            {
                new Etudiant { Matricule = "ETU001",  Nom = "Sidibe", Prenom = "Chérif" },
                new Etudiant { Matricule = "ETU002",  Nom = "Ndiaye", Prenom = "Mohamed" },
                new Etudiant { Matricule = "ETU003",  Nom = "Sow", Prenom = "Fatou" },
                new Etudiant { Matricule = "ETU004",  Nom = "Diallo", Prenom = "Amadou" },
                new Etudiant { Matricule = "ETU005",  Nom = "Kanoute", Prenom = "Aissatou" },
                new Etudiant { Matricule = "ETU006",  Nom = "Ba", Prenom = "Moussa" },
                new Etudiant { Matricule = "ETU007",  Nom = "Cissé", Prenom = "Khadija" },
                new Etudiant { Matricule = "ETU008",  Nom = "Faye", Prenom = "Oumar" },
                new Etudiant { Matricule = "ETU009",  Nom = "Gueye", Prenom = "Awa" },
                new Etudiant { Matricule = "ETU010",  Nom = "Diop", Prenom = "Ibrahima" }
            };

            _context.Etudiants.AddRange(etudiants);
            _context.SaveChanges();
        }

        private void InitializeClasses()
        {
            if (_context.Classes.Any())
                return;

            var classes = new Classe[]
            {
                new Classe { Code = "CLA001", Libelle = "GLRS" },
                new Classe { Code = "CLA002", Libelle = "IAGE" },
                new Classe { Code = "CLA003", Libelle = "ETSE" },
                new Classe { Code = "CLA004", Libelle = "MAIE" },
            };

            _context.Classes.AddRange(classes);
            _context.SaveChanges();
        }

        private void InitializeAnneesScolaires()
        {
            if (_context.AnneScolaires.Any())
                return;

            var annees = new AnneScolaire[]
            {
                new AnneScolaire { Code = "2024-2025", Libelle = "Année 2024-2025", Statut = StatutEnum.Valide },
                new AnneScolaire { Code = "2025-2026", Libelle = "Année 2025-2026", Statut = StatutEnum.EnCours }
            };

            _context.AnneScolaires.AddRange(annees);
            _context.SaveChanges();
        }
    }
}
