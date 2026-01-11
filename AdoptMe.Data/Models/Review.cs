using System;
using System.Collections.Generic;
using System.Text;

namespace AdoptMe.Data.Models
{
    public class Review
    {
        public int Id { get; set; }
        public int AdopterId { get; set; }
        public User Adopter { get; set; }

        public int ShelterId { get; set; }
        public Shelter Shelter { get; set; }

        public int Rating { get; set; } 
        public string Comment { get; set; }
        public DateTime Date { get; set; }
    }
}

