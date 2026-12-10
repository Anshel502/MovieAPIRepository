using MovieStoreApi.DTOs;
using MovieStoreApi.Models;
using MovieStoreApi.Repositories;

namespace MovieStoreApi.Services
{
    public class GenreService : ICrudService<GenreDto, GenreInsertDto, GenreUpdateDto>
    {
        private readonly IRepository<Genre> _genreRepository;

        public GenreService(IRepository<Genre> genreRepository)
        {
            _genreRepository = genreRepository;
        }

        public async Task<IEnumerable<GenreDto>> Get()
        {
            var genres = await _genreRepository.Get();
            return genres.Select(g => new GenreDto
            {
                GenreId = g.GenreId,
                Name = g.Name,
                Description = g.Description
            });
        }

        public async Task<GenreDto?> GetById(int id)
        {
            var genre = await _genreRepository.GetById(id);
            if (genre == null) return null;

            return new GenreDto
            {
                GenreId = genre.GenreId,
                Name = genre.Name,
                Description = genre.Description
            };
        }

        public async Task<GenreDto> Add(GenreInsertDto insertDto)
        {
            var genre = new Genre
            {
                Name = insertDto.Name.Trim(),
                Description = insertDto.Description?.Trim()
            };

            await _genreRepository.Add(genre);
            await _genreRepository.Save();

            return new GenreDto
            {
                GenreId = genre.GenreId,
                Name = genre.Name,
                Description = genre.Description
            };
        }

        public async Task<GenreDto?> Update(int id, GenreUpdateDto updateDto)
        {
            var genre = await _genreRepository.GetById(id);
            if (genre == null) return null;

            genre.Name = updateDto.Name.Trim();
            genre.Description = updateDto.Description?.Trim();

            _genreRepository.Update(genre);
            await _genreRepository.Save();

            return new GenreDto
            {
                GenreId = genre.GenreId,
                Name = genre.Name,
                Description = genre.Description
            };
        }

        public async Task<GenreDto?> Delete(int id)
        {
            var genre = await _genreRepository.GetById(id);
            if (genre == null) return null;

            var dto = new GenreDto
            {
                GenreId = genre.GenreId,
                Name = genre.Name,
                Description = genre.Description
            };

            _genreRepository.Delete(genre);
            await _genreRepository.Save();

            return dto;
        }
    }
}
