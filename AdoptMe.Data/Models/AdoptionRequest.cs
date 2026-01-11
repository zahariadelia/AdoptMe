using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace AdoptMe.Data.Models
{
    public class AdoptionRequest
    {
        public int Id { get; set; }
        public int AnimalId { get; set; }
        public virtual Animal? Animal { get; set; }

        public string AdopterId { get; set; } = default!;
        public virtual Microsoft.AspNetCore.Identity.IdentityUser? Adopter { get; set; }

        public string Status { get; set; } = "Pending";
        public DateTime Date { get; set; } = DateTime.Now;
    }
}