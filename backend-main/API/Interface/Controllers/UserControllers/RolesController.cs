using Market.Domain.Abstractions.Storage;
using Market.Domain.Entities;
using Market.Domain.Entities.BusinessEntities.UserEntities;
using Market.Domain.Abstractions.Mapper;
using Microsoft.AspNetCore.Mvc;
using Market.Infrastructure.Storage.DataManipulations;

namespace API.Interface.Controllers.UserControllers;

[Route("api/[controller]")]
[ApiController]
public class RolesController(IRepository<Role> repo) : ControllerBase
{
    private readonly IRepository<Role> _repo = repo;

    [HttpGet("{id}")]
    public async Task<ActionResult<ReadRoleDTO>> GetById(Guid id)
    {
        var direction = await _repo.ReadAsync(id);
        var readDto = direction.MapToRead<ReadRoleDTO, Role>();
        return Ok(readDto);
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<ReadRoleDTO>>> Get([FromQuery] DataManipulationDTO dataManipulation)
    {
        var pagedResult = await _repo.ListAsync(dataManipulation);
        var result = new PagedResult<ReadRoleDTO>()
        {
            PageNumber = pagedResult.PageNumber,
            PageSize = pagedResult.PageSize,
            TotalCount = pagedResult.TotalCount,
            Items = pagedResult.Items.Select(x => x.MapToRead<ReadRoleDTO, Role>()).ToList()
        };
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Post(CreateRoleDTO dto)
    {
        var direction = dto.MapToEntity<Role>();
        await _repo.CreateAsync(direction);
        return Ok();
    }

    [HttpPut]
    public async Task<IActionResult> Put(Guid id, UpdateRoleDTO dto)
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
