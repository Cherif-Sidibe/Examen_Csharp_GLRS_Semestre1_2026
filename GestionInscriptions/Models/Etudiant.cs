using System.ComponentModel.DataAnnotations;

namespace Models
{
    public class Etudiant
    {
        [Key]
        public int Id { get; set; }
        public string? Matricule { get; set; }
        public string? Nom { get; set; }
        public string? Prenom { get; set; }

        public ICollection<Inscription>? Inscriptions { get; set; }
    }
}