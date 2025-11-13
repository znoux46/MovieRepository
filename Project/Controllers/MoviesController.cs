using Microsoft.AspNetCore.Mvc;
using Project.DTOs;
using Project.Services;

namespace Project.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class MoviesController : ControllerBase
    {
        private readonly IMovieService _movieService;
        private readonly ILogger<MoviesController> _logger;

        public MoviesController(IMovieService movieService, ILogger<MoviesController> logger)
        {
            _movieService = movieService;
            _logger = logger;
        }

        /// <summary>
        /// Get all movies with pagination, search, and sorting
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(PagedResultDto<MovieDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<PagedResultDto<MovieDto>>> GetAll([FromQuery] MovieQueryDto query)
        {
            try
            {
                var result = await _movieService.GetAllAsync(query);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting movies: {Message}", ex.Message);
                return StatusCode(500, new { message = "An error occurred while retrieving movies", error = ex.Message });
            }
        }

        /// <summary>
        /// Get a movie by ID
        /// </summary>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(MovieDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<MovieDto>> GetById(Guid id)
        {
            try
            {
                var movie = await _movieService.GetByIdAsync(id);
                if (movie == null)
                {
                    return NotFound(new { message = $"Movie with ID {id} not found" });
                }
                return Ok(movie);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting movie {MovieId}", id);
                return StatusCode(500, new { message = "An error occurred while retrieving the movie" });
            }
        }

        /// <summary>
        /// Create a new movie
        /// </summary>
        [HttpPost]
        [ProducesResponseType(typeof(MovieDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<MovieDto>> Create([FromBody] CreateMovieDto createDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errors = ModelState
                        .Where(x => x.Value?.Errors.Count > 0)
                        .SelectMany(x => x.Value!.Errors.Select(e => new { Field = x.Key, Message = e.ErrorMessage }))
                        .ToList();
                    _logger.LogWarning("Validation failed: {Errors}", string.Join(", ", errors.Select(e => $"{e.Field}: {e.Message}")));
                    return BadRequest(new { message = "Validation failed", errors });
                }

                var movie = await _movieService.CreateAsync(createDto);
                return CreatedAtAction(nameof(GetById), new { id = movie.Id }, movie);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating movie: {Message}", ex.Message);
                return StatusCode(500, new { message = "An error occurred while creating the movie", error = ex.Message });
            }
        }

        /// <summary>
        /// Update an existing movie
        /// </summary>
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(MovieDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<MovieDto>> Update(Guid id, [FromBody] UpdateMovieDto updateDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var movie = await _movieService.UpdateAsync(id, updateDto);
                if (movie == null)
                {
                    return NotFound(new { message = $"Movie with ID {id} not found" });
                }
                return Ok(movie);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating movie {MovieId}", id);
                return StatusCode(500, new { message = "An error occurred while updating the movie" });
            }
        }

        /// <summary>
        /// Delete a movie
        /// </summary>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(Guid id)
        {
            try
            {
                var deleted = await _movieService.DeleteAsync(id);
                if (!deleted)
                {
                    return NotFound(new { message = $"Movie with ID {id} not found" });
                }
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting movie {MovieId}", id);
                return StatusCode(500, new { message = "An error occurred while deleting the movie" });
            }
        }
    }
}




