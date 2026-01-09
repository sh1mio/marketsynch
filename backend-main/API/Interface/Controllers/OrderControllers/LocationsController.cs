using Microsoft.AspNetCore.Mvc;
using Market.Domain.Entities.BusinessEntities.OrderEntities;
using Market.Domain.Abstractions.Mapper;
using Market.Domain.Entities;
using Market.Domain.Abstractions.Storage;
using Market.Infrastructure.Storage.DataManipulations;

namespace API.Interface.Controllers.OrderControllers;

[Route("api/[controller]")]
[ApiController]
public class LocationsController(IRepository<Location> repo) : Controller
{
    private readonly IRepository<Location> _repo = repo;

    [HttpGet("{id}")]
    public async Task<ActionResult<ReadLocationDTO>> GetById(Guid id)
    {
        var item = await _repo.ReadAsync(id);
        var readDto = item.MapToRead<ReadLocationDTO, Location>();
        return Ok(readDto);
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<ReadLocationDTO>>> Get([FromQuery] DataManipulationDTO dataManipulation)
    {
        var pagedResult = await _repo.ListAsync(dataManipulation);
        var result = new PagedResult<ReadLocationDTO>()
        {
            PageNumber = pagedResult.PageNumber,
            PageSize = pagedResult.PageSize,
            TotalCount = pagedResult.TotalCount,
            Items = pagedResult.Items.Select(x => x.MapToRead<ReadLocationDTO, Location>()).ToList()
        };
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Post(CreateLocationDTO dto)
    {
        var item = dto.MapToEntity<Location>();
        await _repo.CreateAsync(item);
        return Ok();
    }

    [HttpPut]
    public async Task<IActionResult> Put(Guid id, UpdateLocationDTO dto)
    {
        var updateDto = dto.Map();
        await _repo.UpdateAsync(id, updateDto);
        return Ok();
    }

    [HttpDelete]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _repo.DeleteAsync(id);
        return Ok();
    }
}
