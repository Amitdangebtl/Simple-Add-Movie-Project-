
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
namespace MovieWeb
{
    public class MovieClass
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Director { get; set; }
        public string LeadActor { get; set; }
        public string LeadActress { get; set; }
        public int ReleaseYear { get; set; }
        public string Language { get; set; }
        public RatingCategory RatingCategory { get; set; }
        public string Country { get; set; }
    }

    public enum RatingCategory
    {
        General = 1,
        Restricted = 2
    }
}