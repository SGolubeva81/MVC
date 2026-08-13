using MovieApp.Enums;
using System.ComponentModel.DataAnnotations;

namespace MovieApp.Models
{
    public class MovieViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Title is required")]
        [StringLength(200, MinimumLength = 1, ErrorMessage = "Title must be between 1 and 200 characters")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Please select a genre")]
        [Display(Name = "Genre of the movie")]
        public Genre Genre { get; set; }

        [Required(ErrorMessage = "Release date is required")]
        [Display(Name = "Release date")]
        [DataType(DataType.Date)]
        [CustomValidation(typeof(MovieViewModel), nameof(ValidateReleaseDate))]
        public DateTime ReleaseDate { get; set; }

        [Required(ErrorMessage = "Short description is required")]
        [StringLength(500, MinimumLength = 10, ErrorMessage = "Short description must be between 10 and 500 characters")]
        [Display(Name = "Short description")]
        public string ShortDescription { get; set; }

        [StringLength(2000, ErrorMessage = "Long description cannot exceed 2000 characters")]
        [Display(Name = "Long description")]
        public string LongDescription { get; set; }

        [Required(ErrorMessage = "Director name is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Director name must be between 2 and 100 characters")]
        public string Director { get; set; }

        [StringLength(500, ErrorMessage = "Main cast cannot exceed 500 characters")]
        [Display(Name = "Main cast")]
        public string MainCast { get; set; }

        public static ValidationResult ValidateReleaseDate(DateTime releaseDate, ValidationContext context)
        {
            var minDate = new DateTime(1888, 1, 1); // First motion picture film
            var maxDate = DateTime.Today;

            if (releaseDate < minDate)
            {
                return new ValidationResult($"Release date cannot be before {minDate:yyyy-MM-dd}");
            }

            if (releaseDate > maxDate)
            {
                return new ValidationResult("Release date cannot be in the future");
            }

            return ValidationResult.Success;
        }
    }
}