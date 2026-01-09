using System.ComponentModel.DataAnnotations;

namespace Models
{
    public class Classe
    {
        [Key]
        public int Id { get; set; }
        public string? Code { get; set; }
        public string? Libelle { get; set; }

        public ICollection<Inscription>? Inscriptions { get; set; }
    }
}