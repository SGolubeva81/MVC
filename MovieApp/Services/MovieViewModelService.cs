using MovieApp.Core.Data;
using MovieApp.Core.Interfaces;
using MovieApp.Interfaces;
using MovieApp.Models;

namespace MovieApp.Services
{
    public class MovieViewModelService : IMovieViewModelService
    {
        private readonly IRepository<Movie> _db;

        public MovieViewModelService(IRepository<Movie> db)
        {
            _db = db;
        }

        public IEnumerable<MovieViewModel> GetAllMovies()
        {
            var movies = _db.FindAll().ToArray();

            if (movies.Any())
            {
                return movies.Select(x => Map(x));
            }

            return null;
        }

        public MovieViewModel GetMovieById(int id)
        {
            var movie = _db.FindByCondition(x => x.Id == id);

            if (movie.Any())
            {
                return Map(movie.First());
            }

            return null;
        }

        public void AddMovie(MovieViewModel movie)
        {
            _db.Create(Map(movie));
        }

        public void UpdateMovie(MovieViewModel movie)
        {
            var existingMovie = _db.FindByCondition(x => x.Id == movie.Id).FirstOrDefault();
            if (existingMovie != null)
            {
                existingMovie.Title = movie.Title;
                existingMovie.Genre = (Genre)movie.Genre;
                existingMovie.ReleaseDate = movie.ReleaseDate;
                existingMovie.ShortDescription = movie.ShortDescription;
                existingMovie.LongDescription = movie.LongDescription;
                existingMovie.Director = movie.Director;
                existingMovie.MainCast = movie.MainCast;

                _db.Update(existingMovie);
            }
        }

        public void DeleteMovie(int id)
        {
            var movie = _db.FindByCondition(x => x.Id == id).FirstOrDefault();
            if (movie != null)
            {
                _db.Delete(movie);
            }
        }

        private static MovieViewModel Map(Movie movie)
        {
            if (movie != null)
            {
                return new MovieViewModel()
                {
                    Id = movie.Id,
                    Title = movie.Title,
                    Genre = (Enums.Genre)movie.Genre,
                    ReleaseDate = movie.ReleaseDate,
                    ShortDescription = movie.ShortDescription,
                    LongDescription = movie.LongDescription,
                    Director = movie.Director,
                    MainCast = movie.MainCast
                };
            }

            return null;
        }

        private static Movie Map(MovieViewModel model)
        {
            return new Movie
            {
                Id = model.Id,
                Title = model.Title,
                Genre = (Genre)model.Genre,
                ReleaseDate = model.ReleaseDate,
                ShortDescription = model.ShortDescription,
                LongDescription = model.LongDescription,
                Director = model.Director,
                MainCast = model.MainCast
            };
        }
    }
}