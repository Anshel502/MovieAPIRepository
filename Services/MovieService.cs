using MovieStoreApi.DTOs;
using MovieStoreApi.Models;
using MovieStoreApi.Repositories;

namespace MovieStoreApi.Services
{
    public class MovieService : ICrudService<MovieDto, MovieInsertDto, MovieUpdateDto>
    {
        private readonly IRepository<Movie> _movieRepository;
        private readonly IRepository<Genre> _genreRepository;
        private readonly IRepository<Director> _directorRepository;

        public MovieService(
            IRepository<Movie> movieRepository,
            IRepository<Genre> genreRepository,
            IRepository<Director> directorRepository)
        {
            _movieRepository = movieRepository;
            _genreRepository = genreRepository;
            _directorRepository = directorRepository;
        }

        public async Task<IEnumerable<MovieDto>> Get()
        {
            var movies = await _movieRepository.Get();
            return movies.Select(MapToDto);
        }

        public async Task<MovieDto?> GetById(int id)
        {
            var movie = await _movieRepository.GetById(id);
            return movie == null ? null : MapToDto(movie);
        }

        public async Task<MovieDto> Add(MovieInsertDto insertDto)
        {
            var movie = new Movie
            {
                Title = insertDto.Title.Trim(),
                ReleaseYear = insertDto.ReleaseYear,
                Price = insertDto.Price,
                Stock = insertDto.Stock,
                Format = insertDto.Format.Trim(),
                GenreId = insertDto.GenreId,
                DirectorId = insertDto.DirectorId
            };

            await _movieRepository.Add(movie);
            await _movieRepository.Save();

            movie.Genre = await _genreRepository.GetById(movie.GenreId);
            movie.Director = await _directorRepository.GetById(movie.DirectorId);

            return MapToDto(movie);
        }

        public async Task<MovieDto?> Update(int id, MovieUpdateDto updateDto)
        {
            var movie = await _movieRepository.GetById(id);
            if (movie == null) return null;

            movie.Title = updateDto.Title.Trim();
            movie.ReleaseYear = updateDto.ReleaseYear;
            movie.Price = updateDto.Price;
            movie.Stock = updateDto.Stock;
            movie.Format = updateDto.Format.Trim();
            movie.GenreId = updateDto.GenreId;
            movie.DirectorId = updateDto.DirectorId;

            _movieRepository.Update(movie);
            await _movieRepository.Save();

            movie.Genre = await _genreRepository.GetById(movie.GenreId);
            movie.Director = await _directorRepository.GetById(movie.DirectorId);

            return MapToDto(movie);
        }

        public async Task<MovieDto?> Delete(int id)
        {
            var movie = await _movieRepository.GetById(id);
            if (movie == null) return null;

            var dto = MapToDto(movie);
            _movieRepository.Delete(movie);
            await _movieRepository.Save();

            return dto;
        }

        private static MovieDto MapToDto(Movie movie) => new MovieDto
        {
            MovieId = movie.MovieId,
            Title = movie.Title,
            ReleaseYear = movie.ReleaseYear,
            Price = movie.Price,
            Stock = movie.Stock,
            Format = movie.Format,
            GenreId = movie.GenreId,
            GenreName = movie.Genre?.Name ?? string.Empty,
            DirectorId = movie.DirectorId,
            DirectorName = movie.Director?.Name ?? string.Empty
        };
    }
}
