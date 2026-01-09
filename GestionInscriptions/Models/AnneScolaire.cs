using System.ComponentModel.DataAnnotations;

namespace Models
{
    public class AnneScolaire
    {
        [Key]
        public int Id { get; set; }
        public string? Code { get; set; }
        public string? Libelle { get; set; }
        public StatutEnum Statut { get; set; }

        public ICollection<Inscription>? Inscriptions { get; set; }
    }
}