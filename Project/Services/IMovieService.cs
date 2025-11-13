using Project.DTOs;

namespace Project.Services
{
    public interface IMovieService
    {
        Task<MovieDto?> GetByIdAsync(Guid id);
        Task<PagedResultDto<MovieDto>> GetAllAsync(MovieQueryDto query);
        Task<MovieDto> CreateAsync(CreateMovieDto createDto);
        Task<MovieDto?> UpdateAsync(Guid id, UpdateMovieDto updateDto);
        Task<bool> DeleteAsync(Guid id);
    }
}


