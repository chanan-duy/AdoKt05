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
}
