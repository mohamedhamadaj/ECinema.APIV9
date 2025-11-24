using ECinema.APIV9.ViewModels.ECinema.APIV9.ViewModels;
using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECinema.APIV9.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Route("api/[area][controller]")]
    [ApiController]
    public class MoviesController : ControllerBase
    {
        private readonly ApplicationDbContext _context; //= new();
        private readonly IMovieRepository _movieRepository;  //= new();
        private readonly IRepository<Category> _CategoryRepository; //= new();
        private readonly IRepository<Cinema> _CinemaRepository; //= new();
        private readonly IRepository<MovieSubimage> _MovieSubimageRepository; // = new();
        private readonly Logger<MoviesController> _logger;

        public MoviesController(ApplicationDbContext context,
            IMovieRepository movieRepository,
            IRepository<Category> categoryRepository,
            IRepository<Cinema> cinemaRepository,
            IRepository<MovieSubimage> movieSubimageRepository, Logger<MoviesController> logger)
        {
            _context = context;
            _movieRepository = movieRepository;
            _CategoryRepository = categoryRepository;
            _CinemaRepository = cinemaRepository;
            _MovieSubimageRepository = movieSubimageRepository;
            _logger = logger;
        }

        FilterMovieResponse filterMovieResponse = new();
        [HttpPost("GetAll")]
        public async Task<IActionResult> GetAll(FilterMovieRequest filterMovieRequest, CancellationToken cancellationToken,[FromQuery] int page = 1)
        {

            var Movies = await _movieRepository.GetAllAsync(includes: [e => e.Category, e => e.Cinema],
                tracked: false, cancellationToken: cancellationToken);

            #region Filter Movie
            // Add Filter 
            if (filterMovieRequest.Name is not null)
            {
                Movies = Movies.Where(e => e.Name.Contains(filterMovieRequest.Name.Trim()));
                filterMovieResponse.Name = filterMovieRequest.Name;
            }

            if (filterMovieRequest.Price is not null)
            {
                Movies = Movies.Where(e => e.Price == filterMovieRequest.Price);
                filterMovieResponse.Price = filterMovieRequest.Price;
            }

            if (filterMovieRequest.CategoryId is not null)
            {
                Movies = Movies.Where(e => e.CategoryId == filterMovieRequest.CategoryId);
                filterMovieResponse.CategoryId = filterMovieRequest.CategoryId;
            }

            if (filterMovieRequest.CinemaId is not null)
            {
                Movies = Movies.Where(e => e.CinemaId == filterMovieRequest.CinemaId);
                filterMovieResponse.CinemaId = filterMovieRequest.CinemaId;
            }
            #endregion
            #region Pagination
            PaginationResponse paginationResponse = new();
            // Pagination
            paginationResponse.TotalPages = Math.Ceiling(Movies.Count() / 8.0);
            paginationResponse.CurrentPage = page;
            Movies = Movies.Skip((page - 1) * 8).Take(8); // 0 .. 8 
            #endregion

            return Ok(new
            {
                Movies = Movies.AsEnumerable(),
                FilterMovieResponse = filterMovieResponse,
                PaginationResponse = paginationResponse
            });
        }



        [HttpGet("GetOne/{id}")]
        public async Task<IActionResult> GetOne(int id, CancellationToken cancellationToken)
        {
            var movie = await _movieRepository.GetOneAsync(e => e.Id == id,
                includes: [e => e.MovieSubimages], cancellationToken: cancellationToken);

            if (movie is null)
                return NotFound();


            return Ok(movie);
        }


        [HttpPost("Create")]
        [Authorize(Roles = $"{SD.SUPER_ADMIN_ROLE},{SD.ADMIN_ROLE}")]
        public async Task<IActionResult> Create(CreateMovieRequest createMovieRequest, CancellationToken cancellationToken)
        {
            var transaction = _context.Database.BeginTransaction();

            Movie movie = createMovieRequest.Adapt<Movie>();

            try
            {
                if (createMovieRequest.Img is not null && createMovieRequest.Img.Length > 0)
                {
                    // Save Img in wwwroot
                    var fileName = Guid.NewGuid().ToString() + Path.GetExtension(createMovieRequest.Img.FileName); // 30291jsfd4-210klsdf32-4vsfksgs.png
                    var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\Movie_images", fileName);

                    using (var stream = System.IO.File.Create(filePath))
                    {
                        await createMovieRequest.Img.CopyToAsync(stream);
                    }

                    // Save Img in db
                    movie.MainImg = fileName;
                }

                // Save Movie in db
                var MovieCreated = _movieRepository.AddAsync(movie, cancellationToken: cancellationToken);
                await _movieRepository.CommitAsync(cancellationToken);

                if (createMovieRequest.SubImgs is not null && createMovieRequest.SubImgs.Count > 0)
                {
                    foreach (var item in createMovieRequest.SubImgs)
                    {
                        // Save Img in wwwroot
                        var fileName = Guid.NewGuid().ToString() + Path.GetExtension(item.FileName); // 30291jsfd4-210klsdf32-4vsfksgs.png
                        var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\images\\Movie_images", fileName);

                        using (var stream = System.IO.File.Create(filePath))
                        {
                            await item.CopyToAsync(stream);
                        }

                        await _MovieSubimageRepository.AddAsync(new()
                        {
                            Img = fileName,
                            MovieId = MovieCreated.Id,
                        }, cancellationToken: cancellationToken);
                    }

                    await _MovieSubimageRepository.CommitAsync(cancellationToken);
                }

                transaction.Commit();
                return CreatedAtAction(nameof(GetOne), new { id = movie.Id }, new
                {
                    Success_notification = "Add movie Successfully"
                });
            }
            catch (Exception ex)
            {
                // Logging
                _logger.LogError("Error While Saving the Movie");
                transaction.Rollback();

                // Validation
                return BadRequest(new ErrorModelResponse
                {
                    Code = "Error While Saving the Movie",
                    Description = ex.Message,
                });
            }
        }


        [HttpPut("Edit/{id}")]
        [Authorize(Roles = $"{SD.SUPER_ADMIN_ROLE},{SD.ADMIN_ROLE}")]
        public async Task<IActionResult> Edit(int id, UpdateMovieRequest updateMovieRequest, CancellationToken cancellationToken)
        {
            var movieInDb = await _movieRepository.GetOneAsync(e => e.Id == id, tracked: true, cancellationToken: cancellationToken);
            if (movieInDb is null)
                return NotFound();

            if (updateMovieRequest.Img is not null)
            {
                if (updateMovieRequest.Img.Length > 0)
                {
                    // Save Img in wwwroot
                    var fileName = Guid.NewGuid().ToString() + Path.GetExtension(updateMovieRequest.Img.FileName); // 30291jsfd4-210klsdf32-4vsfksgs.png
                    var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\movie_images", fileName);

                    using (var stream = System.IO.File.Create(filePath))
                    {
                        await updateMovieRequest.Img.CopyToAsync(stream);
                    }

                    // Remove old Img in wwwroot
                    var oldPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\movie_images", movieInDb.MainImg);
                    if (System.IO.File.Exists(oldPath))
                    {
                        System.IO.File.Delete(oldPath);
                    }

                    // Save Img in db
                    movieInDb.MainImg = fileName;
                }
            }

            movieInDb.Name = updateMovieRequest.Name;
            movieInDb.Status = updateMovieRequest.Status;
            movieInDb.Description = updateMovieRequest.Description;
            movieInDb.Price = updateMovieRequest.Price;
            movieInDb.CategoryId = updateMovieRequest.CategoryId;
            movieInDb.CinemaId = updateMovieRequest.CinemaId;

            _movieRepository.Update(movieInDb);
            await _movieRepository.CommitAsync(cancellationToken);

            if (updateMovieRequest.SubImgs is not null && updateMovieRequest.SubImgs.Count > 0)
            {
                var oldMovieSubImges = await _MovieSubimageRepository.GetAllAsync(e => e.MovieId == id);

                foreach (var item in oldMovieSubImges)
                {
                    // Remove old Img in wwwroot
                    var oldPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\images\\movie_images", item.Img);
                    if (System.IO.File.Exists(oldPath))
                        System.IO.File.Delete(oldPath);

                    _MovieSubimageRepository.Delet(item);
                }

                foreach (var item in updateMovieRequest.SubImgs)
                {
                    // Save Img in wwwroot
                    var fileName = Guid.NewGuid().ToString() + Path.GetExtension(item.FileName); // 30291jsfd4-210klsdf32-4vsfksgs.png
                    var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\images\\movie_images", fileName);

                    using (var stream = System.IO.File.Create(filePath))
                    {
                        await item.CopyToAsync(stream);
                    }

                    await _MovieSubimageRepository.AddAsync(new()
                    {
                        Img = fileName,
                        MovieId = id,
                    }, cancellationToken);

                }

               

                await _MovieSubimageRepository.CommitAsync(cancellationToken);
            }
            return NoContent();

        }


        [HttpDelete("Delete/{id}")]
        [Authorize(Roles = $"{SD.SUPER_ADMIN_ROLE},{SD.ADMIN_ROLE}")]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var movie = await _movieRepository.GetOneAsync(e => e.Id == id, includes: [equals => equals.MovieSubimages], cancellationToken: cancellationToken);

            if (movie is null)
                return NotFound();

            // Remove old Img in wwwroot
            var oldPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\movie_images", movie.MainImg);
            if (System.IO.File.Exists(oldPath))
            {
                System.IO.File.Delete(oldPath);
            }

            foreach (var item in movie.MovieSubimages)
            {
                var subImgOldPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\images\\movie_images", item.Img);
                if (System.IO.File.Exists(subImgOldPath))
                {
                    System.IO.File.Delete(subImgOldPath);
                }
            }


            _movieRepository.Delet(movie);
            await _movieRepository.CommitAsync(cancellationToken);

            return NoContent();
        }

        [HttpDelete("DeleteSubImg/{movieId}/{img}")]
        [Authorize(Roles = $"{SD.SUPER_ADMIN_ROLE},{SD.ADMIN_ROLE}")]
        public async Task<IActionResult> DeleteSubImg(int movieId, string img, CancellationToken cancellationToken)
        {
            var movieSubImgInDb = await _MovieSubimageRepository.GetOneAsync(e => e.MovieId == movieId && e.Img == img);

            if (movieSubImgInDb is null)
                return NotFound();

            // Remove old Img in wwwroot
            var oldPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\images\\movie_images", movieSubImgInDb.Img);
            if (System.IO.File.Exists(oldPath))
            {
                System.IO.File.Delete(oldPath);
            }

            _MovieSubimageRepository.Delet(movieSubImgInDb);
            await _movieRepository.CommitAsync(cancellationToken);

            return NoContent();
        }

    }
}