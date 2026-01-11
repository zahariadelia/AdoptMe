using AdoptMe.Data.Models;
using System.ComponentModel.DataAnnotations;
namespace AdoptMe.Data.Models
{

    public class Animal
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Numele este obligatoriu.")]
        [StringLength(50, ErrorMessage = "Numele nu poate avea mai mult de 50 de caractere.")]
        public string Name { get; set; } = default!;
        [Required(ErrorMessage = "Specia este obligatorie.")]
        public string Species { get; set; } = default!;
        [Required(ErrorMessage = "Rasa este obligatorie.")]
        public string Breed { get; set; } = default!;
        [Range(0, 30, ErrorMessage = "Vârsta trebuie să fie între 0 și 30.")]
        public int Age { get; set; }
        [StringLength(500, ErrorMessage = "Descrierea nu poate avea mai mult de 500 de caractere.")]
        public string Description { get; set; } = default!;

        public string ImagePath { get; set; } = default!;
        [Required(ErrorMessage = "Statusul este obligatoriu.")]
        public string Status { get; set; } = default!;
        [Required(ErrorMessage = "Trebuie să alegi un adăpost.")]
        public int ShelterId { get; set; }
        public Shelter Shelter { get; set; } = default!;
    }
}