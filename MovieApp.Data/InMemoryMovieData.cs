using MovieApp.Core.Data;
using MovieApp.Core.Interfaces;
using System.Linq.Expressions;

namespace MovieApp.Data
{
    public class InMemoryMovieData : IRepository<Movie>
    {
        List<Movie> movies;

        public InMemoryMovieData()
        {
            movies = new List<Movie>()
            {
                new Movie
                {
                    Id = 1,
                    Title = "Very Real Movie",
                    Genre = Genre.Comedy,
                    ReleaseDate = new DateTime(2006, 1, 1),
                    ShortDescription = "A very real comedy movie.",
                    LongDescription = "This is a very long description of a very real movie.",
                    Director = "John Smith",
                    MainCast = "John Smith, Jane Doe"
                },

                new Movie
                {
                    Id = 2,
                    Title = "Very Real Movie 2",
                    Genre = Genre.Tragedy,
                    ReleaseDate = new DateTime(2020, 1, 1),
                    ShortDescription = "A tragic story.",
                    LongDescription = "This movie tells a dramatic and emotional story.",
                    Director = "Jane Smith",
                    MainCast = "Jane Doe, John Doe"
                },

                new Movie
                {
                    Id = 3,
                    Title = "Something, something Love",
                    Genre = Genre.Romance,
                    ReleaseDate = new DateTime(2015, 6, 14),
                    ShortDescription = "Just your typical romance.",
                    LongDescription = "Two people meet and unexpectedly fall in love.",
                    Director = "Alice Brown",
                    MainCast = "Alice Brown, Bob Wilson"
                },

                new Movie
                {
                    Id = 4,
                    Title = ".gitignore: The Movie",
                    Genre = Genre.Horror,
                    ReleaseDate = new DateTime(2022, 10, 31),
                    ShortDescription = "A terrifying file nobody remembers creating.",
                    LongDescription = "A developer discovers that a mysterious .gitignore file has started controlling his life.",
                    Director = "Chris Green",
                    MainCast = "Chris Green, Sarah White"
                }
            };
        }

        public void Create(Movie movie)
        {
            movie.Id = movies.Max(x => x.Id) + 1;
            movies.Add(movie);
        }

        public Movie GetMovieById(int id)
        {
            return movies.FirstOrDefault(m => m.Id == id);
        }

        public void Update(Movie movie)
        {
            var existing = GetMovieById(movie.Id);

            if (existing != null)
            {
                existing.Title = movie.Title;
                existing.Genre = movie.Genre;
                existing.ReleaseDate = movie.ReleaseDate;
                existing.ShortDescription = movie.ShortDescription;
                existing.LongDescription = movie.LongDescription;
                existing.Director = movie.Director;
                existing.MainCast = movie.MainCast;
            }
        }
        public IQueryable<Movie> FindAll()
        {
            return movies.AsQueryable().OrderBy(m => m.Title);
        }

        public IQueryable<Movie> FindByCondition(Expression<Func<Movie, bool>> expression)
        {
            return movies.AsQueryable().Where(expression);
        }

        public void Delete(Movie movie)
        {
            movies.Remove(movie);
        }
    }
}