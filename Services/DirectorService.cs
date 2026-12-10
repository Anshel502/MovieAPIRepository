using MovieStoreApi.DTOs;
using MovieStoreApi.Models;
using MovieStoreApi.Repositories;

namespace MovieStoreApi.Services
{
    public class DirectorService : ICrudService<DirectorDto, DirectorInsertDto, DirectorUpdateDto>
    {
        private readonly IRepository<Director> _directorRepository;

        public DirectorService(IRepository<Director> directorRepository)
        {
            _directorRepository = directorRepository;
        }

        public async Task<IEnumerable<DirectorDto>> Get()
        {
            var directors = await _directorRepository.Get();
            return directors.Select(d => new DirectorDto
            {
                DirectorId = d.DirectorId,
                Name = d.Name,
                Nationality = d.Nationality
            });
        }

        public async Task<DirectorDto?> GetById(int id)
        {
            var director = await _directorRepository.GetById(id);
            if (director == null) return null;

            return new DirectorDto
            {
                DirectorId = director.DirectorId,
                Name = director.Name,
                Nationality = director.Nationality
            };
        }

        public async Task<DirectorDto> Add(DirectorInsertDto insertDto)
        {
            var director = new Director
            {
                Name = insertDto.Name.Trim(),
                Nationality = insertDto.Nationality.Trim()
            };

            await _directorRepository.Add(director);
            await _directorRepository.Save();

            return new DirectorDto
            {
                DirectorId = director.DirectorId,
                Name = director.Name,
                Nationality = director.Nationality
            };
        }

        public async Task<DirectorDto?> Update(int id, DirectorUpdateDto updateDto)
        {
            var director = await _directorRepository.GetById(id);
            if (director == null) return null;

            director.Name = updateDto.Name.Trim();
            director.Nationality = updateDto.Nationality.Trim();

            _directorRepository.Update(director);
            await _directorRepository.Save();

            return new DirectorDto
            {
                DirectorId = director.DirectorId,
                Name = director.Name,
                Nationality = director.Nationality
            };
        }

        public async Task<DirectorDto?> Delete(int id)
        {
            var director = await _directorRepository.GetById(id);
            if (director == null) return null;

            var dto = new DirectorDto
            {
                DirectorId = director.DirectorId,
                Name = director.Name,
                Nationality = director.Nationality
            };

            _directorRepository.Delete(director);
            await _directorRepository.Save();

            return dto;
        }
    }
}
