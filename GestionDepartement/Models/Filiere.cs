using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionDepartement.Models
{
    /// <summary>Une filière de formation (table FILIERE).</summary>
    [Table("FILIERE")]
    public class Filiere
    {
        [Key]
        public int IdFiliere { get; set; }

        [Required(ErrorMessage = "Le nom de la filière est obligatoire.")]
        [StringLength(100, ErrorMessage = "Le nom ne peut pas dépasser 100 caractères.")]
        [Display(Name = "Nom de la filière")]
        public string NomFiliere { get; set; }

        // Une filière regroupe plusieurs étudiants (relation 1-N).
        public virtual ICollection<Etudiant> Etudiants { get; set; }
    }
}
