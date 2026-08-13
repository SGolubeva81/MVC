namespace MovieApp.Core.Data
{
    public class Movie : BaseEntity
    {
        public string Title { get; set; }

        public string ShortDescription { get; set; }

        public DateTime ReleaseDate { get; set; }

        public Genre Genre { get; set; }

        public string LongDescription { get; set; }

        public string Director { get; set; }

        public string MainCast { get; set; }
    }
}
