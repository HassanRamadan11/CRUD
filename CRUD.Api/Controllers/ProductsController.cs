using CRUD.Application.DTOs;
using CRUD.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CRUD.Api.Controllers
{
  [ApiController]
  [Route("api/[controller]")]
  [Authorize] // protected by SSO
  public class ProductsController : ControllerBase
  {
    private readonly IProductService _service;

    public ProductsController(IProductService service)
    {
      _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
        => Ok(await _service.GetAll());

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(Guid id)
        => Ok(await _service.GetById(id));

    [HttpPost]
    public async Task<IActionResult> Create(ProductDto dto)
    {
      await _service.Create(dto);
      return Ok();
    }

    [HttpPut]
    public async Task<IActionResult> Update(ProductDto dto)
    {
      await _service.Update(dto);
      return Ok();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
      await _service.Delete(id);
      return Ok();
    }
  }
}
