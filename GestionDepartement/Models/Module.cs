using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionDepartement.Models
{
    /// <summary>Un module pris en charge par un enseignant responsable (table MODULE).</summary>
    [Table("MODULE")]
    public class Module
    {
        [Key]
        public int IdModule { get; set; }

        [Required(ErrorMessage = "L'intitulé du module est obligatoire.")]
        [StringLength(120, ErrorMessage = "L'intitulé ne peut pas dépasser 120 caractères.")]
        [Display(Name = "Intitulé")]
        public string Intitule { get; set; }

        // Règle de gestion : le volume horaire doit être strictement positif.
        [Range(1, 1000, ErrorMessage = "Le volume horaire doit être un nombre d'heures strictement positif (1 à 1000).")]
        [Display(Name = "Volume horaire (h)")]
        public int VolumeHoraire { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Choisissez un enseignant responsable.")]
        [Display(Name = "Enseignant responsable")]
        public int IdEnseignant { get; set; }

        [ForeignKey("IdEnseignant")]
        public virtual Enseignant Enseignant { get; set; }

        public virtual ICollection<Inscription> Inscriptions { get; set; }
    }
}
