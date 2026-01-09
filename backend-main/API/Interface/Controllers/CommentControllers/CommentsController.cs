using Microsoft.AspNetCore.Mvc;
using Market.Domain.Entities.BusinessEntities.CommentEntities;
using Market.Domain.Entities;
using Market.Domain.Abstractions.Storage;
using Market.Domain.Abstractions.Mapper;
using Market.Infrastructure.Storage.DataManipulations;

namespace API.Interface.Controllers.CommentControllers;

[Route("api/[controller]")]
[ApiController]
public class CommentsController(IRepository<Comment> repo) : Controller
{
    private readonly IRepository<Comment> _repo = repo;

    /// <summary>
    /// 123
    /// </summary>
    /// <param name="id">321</param>
    /// <returns>222</returns>
    [HttpGet("{id}")]
    public async Task<ActionResult<ReadCommentDTO>> GetById(Guid id)
    {
        var item = await _repo.ReadAsync(id);
        var readDto = item.MapToRead<ReadCommentDTO, Comment>();
        return Ok(readDto);
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<ReadCommentDTO>>> Get([FromQuery] DataManipulationDTO dataManipulation)
    {
        var pagedResult = await _repo.ListAsync(dataManipulation);
        var result = new PagedResult<ReadCommentDTO>()
        {
            PageNumber = pagedResult.PageNumber,
            PageSize = pagedResult.PageSize,
            TotalCount = pagedResult.TotalCount,
            Items = pagedResult.Items.Select(x => x.MapToRead<ReadCommentDTO, Comment>()).ToList()
        };
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Post(CreateCommentDTO dto)
    {
        var item = dto.MapToEntity<Comment>();
        await _repo.CreateAsync(item);
        return Ok();
    }

    [HttpPut]
    public async Task<IActionResult> Put(Guid id, UpdateCommentDTO dto)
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
