using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ECinema.APIV9.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Route("api/[area]/[controller]")]
    [ApiController]
    public class CinemasController : ControllerBase
    {
        private readonly IRepository<Cinema> _CinemaRepository;
        public CinemasController(IRepository<Cinema> cinemaRepository)
        {
            _CinemaRepository = cinemaRepository;
        }

        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            var Cinemas = await _CinemaRepository.GetAllAsync(tracked: false);

            // Add Filter

            return Ok(Cinemas.Select(e => new
            {
                e.Id,
                e.Name,
                e.Description,
                e.Status,
            }).AsEnumerable());
        }


        [HttpGet("GetOne/{id}")]
        [Authorize(Roles = $"{SD.SUPER_ADMIN_ROLE},{SD.ADMIN_ROLE}")]
        public async Task<IActionResult> GetOne(int id, CancellationToken cancellationToken)
        {
            var Cinema = await _CinemaRepository.GetOneAsync(e => e.Id == id, cancellationToken: cancellationToken,tracked:false);

            if (Cinema is null)
                return NotFound();

            return Ok(Cinema);
        }

        [HttpPost("Create")]
        [Authorize(Roles = $"{SD.SUPER_ADMIN_ROLE},{SD.ADMIN_ROLE}")]
        public async Task<IActionResult> Create(CreateCinemaRequest createCinemaRequest, IFormFile img, CancellationToken cancellationToken)
        {
            Cinema cinema = createCinemaRequest.Adapt<Cinema>();
            if (createCinemaRequest.Img is not null && createCinemaRequest.Img.Length > 0)
            {
                // Save Img in wwwroot
                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(createCinemaRequest.Img.FileName); // 30291jsfd4-210klsdf32-4vsfksgs.png
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\Cinema_images", fileName);

                using (var stream = System.IO.File.Create(filePath))
                {
                   await createCinemaRequest.Img.CopyToAsync(stream);
                }

                // Save Img in db
                cinema.Img = fileName;
            }

            // Save Cinema in db
            await _CinemaRepository.AddAsync(cinema, cancellationToken);
            await _CinemaRepository.CommitAsync(cancellationToken);

            //Response.Cookies.Append("success-notification", "Add Cinema Successfully");
            return CreatedAtAction(nameof(GetAll), new { id = cinema.Id }, new
            {
                Success_Notification = "Add Cinema Successfully",
            });
        }


        [HttpPut("Edit/{Id}")]
        [Authorize(Roles = $"{SD.SUPER_ADMIN_ROLE},{SD.ADMIN_ROLE}")]
        public async Task<IActionResult> Edit(int Id, UpdateCinemaRequest updateCinemaRequest, IFormFile? img, CancellationToken cancellationToken)
        {
            
            var CinemaInDb = await _CinemaRepository.GetOneAsync(e => e.Id == Id, tracked: false);
            if (CinemaInDb is null)
                return NotFound();

            if (updateCinemaRequest.NewImg is not null)
            {
                if (updateCinemaRequest.NewImg.Length > 0)
                {
                    // Save Img in wwwroot
                    var fileName = Guid.NewGuid().ToString() + Path.GetExtension(updateCinemaRequest.NewImg.FileName); // 30291jsfd4-210klsdf32-4vsfksgs.png
                    var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\Cinema_images", fileName);

                    using (var stream = System.IO.File.Create(filePath))
                    {
                       await updateCinemaRequest.NewImg.CopyToAsync(stream);
                    }

                    // Remove old Img in wwwroot
                    var oldPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\Cinema_images", CinemaInDb.Img);
                    if (System.IO.File.Exists(oldPath))
                    {
                        System.IO.File.Delete(oldPath);
                    }

                    // Save Img in db
                    CinemaInDb.Img = fileName;
                }
            }

            CinemaInDb.Name = updateCinemaRequest.Name;
            CinemaInDb.Description = updateCinemaRequest.Description;
            CinemaInDb.Status = updateCinemaRequest.Status;

            _CinemaRepository.Update(CinemaInDb);

            await _CinemaRepository.CommitAsync(cancellationToken);

            return NoContent();
        }

        [HttpDelete("Delete/{id}")]
        [Authorize(Roles = $"{SD.SUPER_ADMIN_ROLE},{SD.ADMIN_ROLE}")]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var cinema = await _CinemaRepository.GetOneAsync(e => e.Id == id);

            if (cinema is null)
                return NoContent();

            // Remove old Img in wwwroot
            var oldPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\Cinema_images", cinema.Img);
            if (System.IO.File.Exists(oldPath))
            {
                System.IO.File.Delete(oldPath);
            }

            _CinemaRepository.Delet(cinema);
            await _CinemaRepository.CommitAsync(cancellationToken);

            return NoContent();

        }
    }
}
