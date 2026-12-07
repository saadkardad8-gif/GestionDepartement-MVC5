using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionDepartement.Models
{
    /// <summary>
    /// Inscription d'un étudiant à un module pour une année universitaire (table INSCRIPTION).
    /// Elle matérialise la relation N-N entre ETUDIANT et MODULE.
    /// L'index unique (étudiant, module, année) empêche les doublons.
    /// </summary>
    [Table("INSCRIPTION")]
    public class Inscription
    {
        [Key]
        public int IdInscription { get; set; }

        [Index("IX_Inscription_Unique", 1, IsUnique = true)]
        [Range(1, int.MaxValue, ErrorMessage = "Choisissez un étudiant.")]
        [Display(Name = "Étudiant")]
        public int IdEtudiant { get; set; }

        [Index("IX_Inscription_Unique", 2, IsUnique = true)]
        [Range(1, int.MaxValue, ErrorMessage = "Choisissez un module.")]
        [Display(Name = "Module")]
        public int IdModule { get; set; }

        [Index("IX_Inscription_Unique", 3, IsUnique = true)]
        [Required(ErrorMessage = "L'année universitaire est obligatoire.")]
        [StringLength(9)]
        [RegularExpression(@"^\d{4}-\d{4}$", ErrorMessage = "Saisissez l'année sous la forme 2025-2026.")]
        [Display(Name = "Année universitaire")]
        public string AnneeUniversitaire { get; set; }

        [ForeignKey("IdEtudiant")]
        public virtual Etudiant Etudiant { get; set; }

        [ForeignKey("IdModule")]
        public virtual Module Module { get; set; }
    }
}
