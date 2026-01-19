using AdoKt05.Data;
using AdoKt05.Services;
using Microsoft.AspNetCore.Mvc;

namespace AdoKt05.Api;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
	private readonly IUnitOfWork _unitOfWork;
	private readonly IRepository<ProductEntity, Guid> _repository;

	public ProductsController(IUnitOfWork unitOfWork, IRepository<ProductEntity, Guid> repository)
	{
		_unitOfWork = unitOfWork;
		_repository = repository;
	}

	[HttpGet]
	[ProducesResponseType(typeof(IEnumerable<ProductEntity>), 200)]
	public async Task<IActionResult> GetAll()
	{
		var products = await _repository.GetAllAsync();
		return Ok(products);
	}

	[HttpGet("{id:guid}")]
	[ProducesResponseType(typeof(ProductEntity), 200)]
	[ProducesResponseType(404)]
	public async Task<IActionResult> GetById(Guid id)
	{
		var product = await _repository.GetByIdAsync(id);

		if (product == null)
		{
			return NotFound();
		}

		return Ok(product);
	}

	[HttpPost]
	public async Task<IActionResult> Create([FromBody] ProductEntity product)
	{
		_repository.Create(product);
		await _unitOfWork.SaveAsync();

		return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
	}

	[HttpPut("{id:guid}")]
	[ProducesResponseType(204)]
	[ProducesResponseType(404)]
	public async Task<IActionResult> Update(Guid id, [FromBody] ProductEntity product)
	{
		if (id != product.Id)
		{
			return BadRequest();
		}

		_repository.Update(product);
		await _unitOfWork.SaveAsync();

		return NoContent();
	}

	[HttpDelete("{id:guid}")]
	[ProducesResponseType(204)]
	[ProducesResponseType(404)]
	public async Task<IActionResult> Delete(Guid id)
	{
		var product = await _repository.GetByIdAsync(id);
		if (product == null)
		{
			return NotFound();
		}

		await _repository.DeleteAsync(id);
		await _unitOfWork.SaveAsync();
		return NoContent();
	}
}
