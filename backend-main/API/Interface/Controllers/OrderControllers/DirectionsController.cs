using Market.Domain.Abstractions.Storage;
using Market.Domain.Entities;
using Market.Domain.Entities.BusinessEntities.OrderEntities;
using Market.Domain.Abstractions.Mapper;
using Microsoft.AspNetCore.Mvc;
using Market.Infrastructure.Storage.DataManipulations;
using Microsoft.AspNetCore.Authorization;

namespace API.Interface.Controllers.OrderControllers;

[ApiController]
[Route("/api/[controller]")]
public class DirectionsController(IRepository<Direction> repo) : Controller
{
    private readonly IRepository<Direction> _repo = repo;

    [HttpGet("{id}")]
    public async Task<ActionResult<ReadDirectionDTO>> GetById(Guid id)
    {
        var item = await _repo.ReadAsync(id);
        var readDto = item.MapToRead<ReadDirectionDTO, Direction>();
        return Ok(readDto);
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<ReadDirectionDTO>>> Get([FromQuery] DataManipulationDTO dataManipulation)
    {
        var pagedResult = await _repo.ListAsync(dataManipulation);
        var result = new PagedResult<ReadDirectionDTO>()
        {
            PageNumber = pagedResult.PageNumber,
            PageSize = pagedResult.PageSize,
            TotalCount = pagedResult.TotalCount,
            Items = pagedResult.Items.Select(x => x.MapToRead<ReadDirectionDTO, Direction>()).ToList()
        };
        return Ok(result);
    }

    [HttpPost, Authorize(Roles = "Admin")]
    public async Task<IActionResult> Post(CreateDirectionDTO dto)
    {
        var item = dto.MapToEntity<Direction>();
        await _repo.CreateAsync(item);
        return Ok();
    }

    [HttpPut, Authorize(Roles = "Admin")]
    public async Task<IActionResult> Put(Guid id, UpdateDirectionDTO dto)
    {
        var updateDto = dto.Map();
        await _repo.UpdateAsync(id, updateDto);
        return Ok();
    }

    [HttpDelete, Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _repo.DeleteAsync(id);
        return Ok();
    }
}
