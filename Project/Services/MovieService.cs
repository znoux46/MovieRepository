using AutoMapper;
using Project.DTOs;
using Project.Models;
using Project.Repositories;

namespace Project.Services
{
    public class MovieService : IMovieService
    {
        private readonly IMovieRepository _repository;
        private readonly IMapper _mapper;

        public MovieService(IMovieRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<MovieDto?> GetByIdAsync(Guid id)
        {
            var movie = await _repository.GetByIdAsync(id);
            return movie == null ? null : _mapper.Map<MovieDto>(movie);
        }

        public async Task<PagedResultDto<MovieDto>> GetAllAsync(MovieQueryDto query)
        {
            var result = await _repository.GetAllAsync(query);
            return new PagedResultDto<MovieDto>
            {
                Items = _mapper.Map<List<MovieDto>>(result.Items),
                TotalCount = result.TotalCount,
                Page = result.Page,
                PageSize = result.PageSize
            };
        }

        public async Task<MovieDto> CreateAsync(CreateMovieDto createDto)
        {
            var movie = _mapper.Map<Movie>(createDto);
            var createdMovie = await _repository.CreateAsync(movie);
            return _mapper.Map<MovieDto>(createdMovie);
        }

        public async Task<MovieDto?> UpdateAsync(Guid id, UpdateMovieDto updateDto)
        {
            var existingMovie = await _repository.GetByIdAsync(id);
            if (existingMovie == null)
                return null;

            existingMovie.Name = updateDto.Name;
            existingMovie.Description = updateDto.Description;
            existingMovie.ImageUrl = updateDto.ImageUrl;
            existingMovie.Genre = updateDto.Genre;
            existingMovie.Rating = updateDto.Rating;

            var updatedMovie = await _repository.UpdateAsync(existingMovie);
            return _mapper.Map<MovieDto>(updatedMovie);
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            return await _repository.DeleteAsync(id);
        }
    }
}


