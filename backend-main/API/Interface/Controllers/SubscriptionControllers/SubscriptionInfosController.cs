using Microsoft.AspNetCore.Mvc;
using Market.Domain.Entities.BusinessEntities.SubscriptionEntities;
using Market.Domain.Abstractions.Mapper;
using Market.Domain.Entities;
using Market.Domain.Abstractions.Storage;
using Market.Infrastructure.Storage.DataManipulations;

namespace API.Interface.Controllers.SubscriptionControllers;

[Route("api/[controller]")]
[ApiController]
public class SubscriptionInfosController(IRepository<SubscriptionInfo> repo) : Controller
{
    private readonly IRepository<SubscriptionInfo> _repo = repo;

    [HttpGet("{id}")]
    public async Task<ActionResult<ReadSubscriptionInfoDTO>> GetById(Guid id)
    {
        var item = await _repo.ReadAsync(id);
        var readDto = item.MapToRead<ReadSubscriptionInfoDTO, SubscriptionInfo>();
        return Ok(readDto);
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<ReadSubscriptionInfoDTO>>> Get([FromQuery] DataManipulationDTO dataManipulation)
    {
        var pagedResult = await _repo.ListAsync(dataManipulation);
        var result = new PagedResult<ReadSubscriptionInfoDTO>()
        {
            PageNumber = pagedResult.PageNumber,
            PageSize = pagedResult.PageSize,
            TotalCount = pagedResult.TotalCount,
            Items = pagedResult.Items.Select(x => x.MapToRead<ReadSubscriptionInfoDTO, SubscriptionInfo>()).ToList()
        };
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Post(CreateSubscriptionInfoDTO dto)
    {
        var item = dto.MapToEntity<SubscriptionInfo>();
        await _repo.CreateAsync(item);
        return Ok();
    }

    [HttpPut]
    public async Task<IActionResult> Put(Guid id, UpdateSubscriptionInfoDTO dto)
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
