using Microsoft.AspNetCore.Mvc;
using Market.Domain.Entities.BusinessEntities.UserEntities;
using Market.Domain.Entities;
using Market.Domain.Abstractions.Storage;
using Market.Infrastructure.Storage.DataManipulations;
using Market.Domain.Mapper.UserMapper;

namespace API.Interface.Controllers.UserControllers;

[Route("api/[controller]")]
[ApiController]
public class UsersController(
    IRepository<User> userRepo, 
    IRepository<Role> roleRepo) : Controller
{
    private readonly IRepository<User> _userRepo = userRepo;
    private readonly IRepository<Role> _roleRepo = roleRepo;

    [HttpGet("{id}")]
    public async Task<ActionResult<ReadUserDTO>> GetById(Guid id)
    {
        var item = await _userRepo.ReadAsync(id,includes: x => x.Role);
        ReadUserDTO readDto = item.MapToRead(item.Role);
        return Ok(readDto);
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<ReadUserDTO>>> Get([FromQuery] DataManipulationDTO dataManipulation)
    {
        var pagedResult = await _userRepo.ListAsync(dataManipulation, x => x.Role);
        var result = new PagedResult<ReadUserDTO>()
        {
            PageNumber = pagedResult.PageNumber,
            PageSize = pagedResult.PageSize,
            TotalCount = pagedResult.TotalCount,
            Items = [.. pagedResult.Items.Select(x => x.MapToRead(x.Role))]
        };
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Post(CreateUserDTO dto)
    {
        var item = dto.MapToEntity();
        await _userRepo.CreateAsync(item);
        return Ok();
    }

    [HttpPut]
    public async Task<IActionResult> Put(Guid id, UpdateUserDTO dto)
    {
        var updateDto = dto.Map();
        await _userRepo.UpdateAsync(id, updateDto);
        return Ok();
    }

    [HttpDelete]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _userRepo.DeleteAsync(id);
        return Ok();
    }
}
