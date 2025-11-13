using Project.Models;
using Project.DTOs;

namespace Project.Repositories
{
    public interface IMovieRepository
    {
        Task<Movie?> GetByIdAsync(Guid id);
        Task<PagedResultDto<Movie>> GetAllAsync(MovieQueryDto query);
        Task<Movie> CreateAsync(Movie movie);
        Task<Movie> UpdateAsync(Movie movie);
        Task<bool> DeleteAsync(Guid id);
        Task<bool> ExistsAsync(Guid id);
    }
}


