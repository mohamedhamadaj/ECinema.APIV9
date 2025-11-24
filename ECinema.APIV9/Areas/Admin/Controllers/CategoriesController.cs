using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ECinema.APIV9.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Route("api/[area]/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly IRepository<Category> _categoryRepository;

        public CategoriesController(IRepository<Category> categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }
        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            var categorias = await _categoryRepository.GetAllAsync(tracked: false, cancellationToken:
                cancellationToken);
            return Ok(categorias.AsEnumerable());
        }


        [HttpGet("GetOne/{id}")]
        [Authorize(Roles = $"{SD.SUPER_ADMIN_ROLE},{SD.ADMIN_ROLE}")]
        //Edit
        public async Task<IActionResult> GetOne(int id, CancellationToken cancellationToken)
        {
            var category = await _categoryRepository.GetOneAsync(e => e.Id == id, cancellationToken:
                cancellationToken, tracked:false);

            if (category is null)
                return NotFound();

            return Ok(category);
        }

        [HttpPost ("Create")]
        [Authorize(Roles = $"{SD.SUPER_ADMIN_ROLE},{SD.ADMIN_ROLE}")]
        public async Task<IActionResult> Create(Category category, CancellationToken cancellationToken)
        {
            await _categoryRepository.AddAsync(category, cancellationToken);
            await _categoryRepository.CommitAsync(cancellationToken);

            //return View(nameof(Index));
            return CreatedAtAction (nameof(GetOne), new { id = category.Id }, new
            {
                Success_Notification = "Category created successfully"
            });
        }


        [HttpPut("Edit/{id}")]
        [Authorize(Roles = $"{SD.SUPER_ADMIN_ROLE},{SD.ADMIN_ROLE}")]
        //should have Id
        public async Task<IActionResult> Edit(int id,Category category, CancellationToken cancellationToken)
        {
            var categoryInDB = await _categoryRepository.GetOneAsync(e => e.Id == id, cancellationToken:
               cancellationToken);

            categoryInDB.Name = category.Name;
            categoryInDB.Description = category.Description;
            categoryInDB.Status = category.Status;

            if (categoryInDB is null)
                return NotFound();
            _categoryRepository.Update(category);
            await _categoryRepository.CommitAsync(cancellationToken);

            return NoContent();
        }


        [HttpDelete("Delete/{id}")]
        [Authorize(Roles = $"{SD.SUPER_ADMIN_ROLE},{SD.ADMIN_ROLE}")]
        //should have Id
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var category = await _categoryRepository.GetOneAsync(e => e.Id == id, cancellationToken:
               cancellationToken);

            if (category is null)
                return NotFound();

            _categoryRepository.Delet(category);
            await _categoryRepository.CommitAsync(cancellationToken);

            return NoContent();
        }


    }
}
