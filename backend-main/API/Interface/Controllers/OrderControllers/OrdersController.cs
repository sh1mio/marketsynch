using Market.Domain.Abstractions.Storage;
using Market.Domain.Entities;
using Market.Domain.Entities.BusinessEntities.OrderEntities;
using Market.Domain.Mapper.OrderMapper;
using Microsoft.AspNetCore.Mvc;
using Market.Infrastructure.Storage.DataManipulations;

namespace API.Interface.Controllers.OrderControllers;

[ApiController]
[Route("/api/[controller]")]
public class OrdersController(
    IRepository<Order> orderRepo) : Controller
{
    private readonly IRepository<Order> _orderRepo = orderRepo;

    [HttpGet("{id}")]
    public async Task<ActionResult<ReadOrderDTO>> GetById(Guid id)
    {
        var item = await _orderRepo.ReadAsync(id,includes: [
            x => x.Location,
            x => x.Direction,
            x => x.SubDirection]);

        var readDto = item.MapToRead(item.Location,item.Direction,item.SubDirection);
        return Ok(readDto);
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<ReadOrderDTO>>> Get([FromQuery] DataManipulationDTO dataManipulation)
    {
        var pagedResult = await _orderRepo.ListAsync(dataManipulation, includes: [
            x => x.Location,
            x => x.Direction,
            x => x.SubDirection]);
        var result = new PagedResult<ReadOrderDTO>()
        {
            PageNumber = pagedResult.PageNumber,
            PageSize = pagedResult.PageSize,
            TotalCount = pagedResult.TotalCount,
            Items = pagedResult.Items.Select(x => x.MapToRead(x.Location,x.Direction,x.SubDirection)).ToList()
        };
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Post(CreateOrderDTO dto)
    {
        var item = dto.MapToEntity();
        await _orderRepo.CreateAsync(item);
        return Ok();
    }

    [HttpPut]
    public async Task<IActionResult> Put(Guid id, UpdateOrderDTO dto)
    {
        var updateDto = dto.Map();
        await _orderRepo.UpdateAsync(id, updateDto);
        return Ok();
    }

    [HttpDelete]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _orderRepo.DeleteAsync(id);
        return Ok();
    }
}
