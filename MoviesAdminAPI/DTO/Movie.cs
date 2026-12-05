using System.ComponentModel.DataAnnotations;

namespace MoviesAdminAPI.DTO
{
    public class Movie
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Synopsis { get; set; } = string.Empty;

        public double Runtime { get; set; }

        public DateTime ReleaseDate { get; set; }
    }
}
