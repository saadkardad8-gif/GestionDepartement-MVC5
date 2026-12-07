using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionDepartement.Models
{
    /// <summary>Un enseignant du département (table ENSEIGNANT).</summary>
    [Table("ENSEIGNANT")]
    public class Enseignant
    {
        [Key]
        public int IdEnseignant { get; set; }

        [Required(ErrorMessage = "Le nom est obligatoire.")]
        [StringLength(80, ErrorMessage = "Le nom ne peut pas dépasser 80 caractères.")]
        [Display(Name = "Nom")]
        public string Nom { get; set; }

        [Required(ErrorMessage = "Le prénom est obligatoire.")]
        [StringLength(80, ErrorMessage = "Le prénom ne peut pas dépasser 80 caractères.")]
        [Display(Name = "Prénom")]
        public string Prenom { get; set; }

        [Required(ErrorMessage = "L'adresse e-mail est obligatoire.")]
        [EmailAddress(ErrorMessage = "L'adresse e-mail n'est pas valide.")]
        [StringLength(120, ErrorMessage = "L'e-mail ne peut pas dépasser 120 caractères.")]
        [Display(Name = "E-mail")]
        public string Email { get; set; }

        // Un enseignant peut être responsable de plusieurs modules (relation 1-N).
        public virtual ICollection<Module> Modules { get; set; }

        [NotMapped]
        [Display(Name = "Enseignant responsable")]
        public string NomComplet
        {
            get { return Nom + " " + Prenom; }
        }
    }
}
