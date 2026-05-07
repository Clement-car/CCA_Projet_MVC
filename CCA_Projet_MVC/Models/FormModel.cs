using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.CompilerServices;

namespace TPLOCAL1.Models
{
    public class FormModel
    {
        [Required(ErrorMessage = "Le nom doit être fourni")]
        public string Nom { get; set; }

        [Required(ErrorMessage = "Le prenom doit être fourni")]
        public string Prenom { get; set; }

        [Required(ErrorMessage = "Le genre doit être fourni")]
        public string Genre { get; set; }

        [Required(ErrorMessage = "L'adresse doit être fournie")]
        public string Adresse { get; set; }

        [RegularExpression(@"^[0-9]+$", ErrorMessage = "Le Code Postal doit être numérique")]
        [StringLength(5, ErrorMessage = "Le Code Postal doit être composé de 5 caractères")]
        [Required(ErrorMessage = "Le code postal doit être fourni")]
        public string CodePostal { get; set; }

        [Required(ErrorMessage = "La ville doit être fournie")]
        public string Ville { get; set; }

        [Required(ErrorMessage = "Le courriel doit être fourni")]
        [RegularExpression(@"([\w\-.]+@[\w\-.]+)", ErrorMessage = "Le format du courriel est incorrect")]
        public string AdresseCourriel { get; set; }

        [Required(ErrorMessage = "La date de début de formation doit être fournie")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime DateDebutFormation { get; set; }

        [Required(ErrorMessage = "Le type de formation doit être fourni")]
        public string TypeFormation { get; set; }

        public string? CobolFormation { get; set; }
        
        public string? CFormation { get; set; }
    }
}
