using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace AdoptMe.Data.Models
{
    public class Shelter
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public string Address { get; set; } = default!;
        public string ContactInfo { get; set; } = default!;

        public string UserId { get; set; } = default!;
        public virtual Microsoft.AspNetCore.Identity.IdentityUser? User { get; set; }

        public virtual ICollection<Animal> Animals { get; set; } = new List<Animal>();
    }
}