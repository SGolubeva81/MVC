using MovieApp.Enums;
using System.ComponentModel.DataAnnotations;

namespace MovieApp.Models
{
    public class MovieViewModel
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; }

        [Display(Name = "Genre of the movie")]
        public Genre Genre { get; set; }

        [Display(Name = "Release date")]
        [DataType(DataType.Date)]
        public DateTime ReleaseDate { get; set; }

        [Display(Name = "Short description")]
        public string ShortDescription { get; set; }

        [Display(Name = "Long description")]
        public string LongDescription { get; set; }

        public string Director { get; set; }

        [Display(Name = "Main cast")]
        public string MainCast { get; set; }
    }
}