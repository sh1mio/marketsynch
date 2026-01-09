using Microsoft.AspNetCore.Mvc;
using Market.Domain.Entities.BusinessEntities.UserEntities;
using Market.Domain.Abstractions.Mapper;
using Market.Domain.Entities;
using Market.Domain.Abstractions.Storage;
using Market.Infrastructure.Storage.DataManipulations;

namespace API.Interface.Controllers.UserControllers;

[Route("api/[controller]")]
[ApiController]
public class ActiveSubscriptionsController(IRepository<ActiveSubscription> repo) : Controller
{
    private readonly IRepository<ActiveSubscription> _repo = repo;

    [HttpGet("{id}")]
    public async Task<ActionResult<ReadActiveSubscriptionDTO>> GetById(Guid id)
    {
        var item = await _repo.ReadAsync(id);
        var readDto = item.MapToRead<ReadActiveSubscriptionDTO, ActiveSubscription>();
        return Ok(readDto);
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<ReadActiveSubscriptionDTO>>> Get([FromQuery] DataManipulationDTO dataManipulation)
    {
        var pagedResult = await _repo.ListAsync(dataManipulation);
        var result = new PagedResult<ReadActiveSubscriptionDTO>()
        {
            PageNumber = pagedResult.PageNumber,
            PageSize = pagedResult.PageSize,
            TotalCount = pagedResult.TotalCount,
            Items = pagedResult.Items.Select(x => x.MapToRead<ReadActiveSubscriptionDTO, ActiveSubscription>()).ToList()
        };
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Post(CreateActiveSubscriptionDTO dto)
    {
        var item = dto.MapToEntity<ActiveSubscription>();
        await _repo.CreateAsync(item);
        return Ok();
    }

    [HttpPut]
    public async Task<IActionResult> Put(Guid id, UpdateActiveSubscriptionDTO dto)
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
