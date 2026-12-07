using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionDepartement.Models
{
    /// <summary>Un étudiant rattaché à une seule filière (table ETUDIANT).</summary>
    [Table("ETUDIANT")]
    public class Etudiant
    {
        [Key]
        public int IdEtudiant { get; set; }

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

        // Clé étrangère vers FILIERE. La valeur 0 correspond à « Choisir une filière » dans la liste déroulante.
        [Range(1, int.MaxValue, ErrorMessage = "Choisissez une filière.")]
        [Display(Name = "Filière")]
        public int IdFiliere { get; set; }

        [ForeignKey("IdFiliere")]
        public virtual Filiere Filiere { get; set; }

        public virtual ICollection<Inscription> Inscriptions { get; set; }

        [NotMapped]
        [Display(Name = "Étudiant")]
        public string NomComplet
        {
            get { return Nom + " " + Prenom; }
        }
    }
}
