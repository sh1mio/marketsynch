using Market.Domain.Abstractions.Storage;
using Market.Domain.Entities;
using Market.Domain.Entities.BusinessEntities.OrderEntities;
using Market.Domain.Abstractions.Mapper;
using Microsoft.AspNetCore.Mvc;
using Market.Infrastructure.Storage.DataManipulations;

namespace API.Interface.Controllers.OrderControllers;

[ApiController]
[Route("/api/[controller]")]
public class SubDirectionsController(IRepository<SubDirection> repo) : Controller
{
    private readonly IRepository<SubDirection> _repo = repo;

    [HttpGet("{id}")]
    public async Task<ActionResult<ReadSubDirectionDTO>> GetById(Guid id)
    {
        SubDirection subDirection = await _repo.ReadAsync(id);
        ReadSubDirectionDTO readDto = subDirection.MapToRead<ReadSubDirectionDTO, SubDirection>();
        return Ok(readDto);
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<ReadSubDirectionDTO>>> Get([FromQuery] DataManipulationDTO dataManipulation)
    {
        var pagedResult = await _repo.ListAsync(dataManipulation);
        PagedResult<ReadSubDirectionDTO> result = new()
        {
            PageNumber = pagedResult.PageNumber,
            PageSize = pagedResult.PageSize,
            TotalCount = pagedResult.TotalCount,
            Items = pagedResult.Items.Select(x => x.MapToRead<ReadSubDirectionDTO, SubDirection>()).ToList()
        };
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Post(CreateSubDirectionDTO dto)
    {
        SubDirection direction = dto.MapToEntity<SubDirection>();
        await _repo.CreateAsync(direction);
        return Ok();
    }

    [HttpPut]
    public async Task<IActionResult> Put(Guid id, UpdateSubDirectionDTO dto)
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
