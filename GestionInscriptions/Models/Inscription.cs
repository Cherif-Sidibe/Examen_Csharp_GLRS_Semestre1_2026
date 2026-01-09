using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Models
{
    public class Inscription
    {
        [Key]
        public int Id { get; set; }
        public DateTime? Date { get; set; }
        public int? Montant { get; set; }

        public int EtudiantId { get; set; }
        public int ClasseId { get; set; }
        public int AnneScolaireId { get; set; }

        // Navigation properties
        [ForeignKey("EtudiantId")]
        public Etudiant? Etudiant { get; set; }

        [ForeignKey("ClasseId")]
        public Classe? Classe { get; set; }

        [ForeignKey("AnneScolaireId")]
        public AnneScolaire? AnneScolaire { get; set; }
    }
}