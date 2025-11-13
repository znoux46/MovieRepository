using Microsoft.EntityFrameworkCore;
using Project.Data;
using Project.Models;
using Project.DTOs;

namespace Project.Repositories
{
    public class MovieRepository : IMovieRepository
    {
        private readonly ApplicationDbContext _context;

        public MovieRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Movie?> GetByIdAsync(Guid id)
        {
            return await _context.Movies.FindAsync(id);
        }

        public async Task<PagedResultDto<Movie>> GetAllAsync(MovieQueryDto query)
        {
            var queryable = _context.Movies.AsQueryable();

            // Search
            if (!string.IsNullOrWhiteSpace(query.Search))
            {
                var searchTerm = query.Search.ToLower();
                queryable = queryable.Where(p => 
                    p.Name.ToLower().Contains(searchTerm) || 
                    p.Description.ToLower().Contains(searchTerm));
            }

            // Filter by Genre
            if (!string.IsNullOrWhiteSpace(query.Genre))
            {
                queryable = queryable.Where(p => p.Genre != null && p.Genre.ToLower() == query.Genre.ToLower());
            }

            // Sort
            queryable = query.SortBy?.ToLower() switch
            {
                "name" => query.SortOrder?.ToLower() == "desc" 
                    ? queryable.OrderByDescending(p => p.Name)
                    : queryable.OrderBy(p => p.Name),
                "rating" => query.SortOrder?.ToLower() == "desc"
                    ? queryable.OrderByDescending(p => p.Rating ?? 0)
                    : queryable.OrderBy(p => p.Rating ?? 0),
                "createdat" => query.SortOrder?.ToLower() == "desc"
                    ? queryable.OrderByDescending(p => p.CreatedAt)
                    : queryable.OrderBy(p => p.CreatedAt),
                "updatedat" => query.SortOrder?.ToLower() == "desc"
                    ? queryable.OrderByDescending(p => p.UpdatedAt)
                    : queryable.OrderBy(p => p.UpdatedAt),
                _ => queryable.OrderBy(p => p.Name)
            };

            // Count total
            var totalCount = await queryable.CountAsync();

            // Paginate
            var items = await queryable
                .Skip((query.Page - 1) * query.PageSize)
                .Take(query.PageSize)
                .ToListAsync();

            return new PagedResultDto<Movie>
            {
                Items = items,
                TotalCount = totalCount,
                Page = query.Page,
                PageSize = query.PageSize
            };
        }

        public async Task<Movie> CreateAsync(Movie movie)
        {
            movie.CreatedAt = DateTime.UtcNow;
            movie.UpdatedAt = DateTime.UtcNow;
            _context.Movies.Add(movie);
            await _context.SaveChangesAsync();
            return movie;
        }

        public async Task<Movie> UpdateAsync(Movie movie)
        {
            movie.UpdatedAt = DateTime.UtcNow;
            _context.Movies.Update(movie);
            await _context.SaveChangesAsync();
            return movie;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var movie = await _context.Movies.FindAsync(id);
            if (movie == null)
                return false;

            _context.Movies.Remove(movie);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExistsAsync(Guid id)
        {
            return await _context.Movies.AnyAsync(p => p.Id == id);
        }
    }
}


