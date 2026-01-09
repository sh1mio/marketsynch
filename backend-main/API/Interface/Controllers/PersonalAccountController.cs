using Market.Domain.Abstractions.Services;
using Market.Domain.Abstractions.Storage;
using Market.Domain.Entities.BusinessEntities.UserEntities;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Market.Domain.Mapper.UserMapper;
using Microsoft.AspNetCore.Authorization;
using Market.Domain.Abstractions.Mapper;

namespace API.Interface.Controllers;

[Route("api/[controller]")]
[ApiController]
public class PersonalAccountController(
    IRepository<User> userRepo) : ControllerBase
{
    private readonly IRepository<User> _userRepo = userRepo;
    /// <summary>
    /// Конечная точка для получения информации о личном кабинете
    /// </summary>
    /// <returns>Объект, представляющий информацию о пользователе</returns>
    [HttpGet, Authorize]
    public async Task<ActionResult<ReadUserDTO>> Get()
    {
        Claim? userIdClaim = User.FindFirst("Id");
        if (userIdClaim == null)
            return BadRequest("Токен некорректный");

        User? user = await _userRepo.ReadAsync(new Guid(userIdClaim.Value), includes: x => x.Role);
        if (user == null)
            return Unauthorized("Пользователь не найден");

        ReadUserDTO readDto = user.MapToRead(user.Role);
        return Ok(readDto);
    }
    /// <summary>
    /// Конечная точка для обновления информации о пользователе
    /// </summary>
    /// <param name="dto">Объект, представляющий допустимые поля для обновления</param>
    /// <returns>Статус обновления</returns>
    [HttpPut, Authorize]
    public async Task<IActionResult> Update(UpdateUserDTO dto)
    {
        Claim? userIdClaim = User.FindFirst("Id");
        if (userIdClaim == null)
            return BadRequest("Токен некорректный");

        Guid userId = new(userIdClaim.Value);
        User? user = await _userRepo.ReadAsync(userId, includes: x => x.Role);
        if (user == null)
            return Unauthorized("Пользователь не найден");

        await _userRepo.UpdateAsync(userId, dto.Map(DateTime.UtcNow));
        return Ok();
    }
    /// <summary>
    /// Конечная точка для удаления пользователя
    /// </summary>
    /// <returns>Статус удаления</returns>
    [HttpDelete, Authorize]
    public async Task<IActionResult> Delete()
    {
        Claim? userIdClaim = User.FindFirst("Id");
        if (userIdClaim == null)
            return BadRequest("Токен некорректный");

        Guid userId = new(userIdClaim.Value);
        User? user = await _userRepo.ReadAsync(userId, includes: x => x.Role);
        if (user == null)
            return Unauthorized("Пользователь не найден");

        await _userRepo.DeleteAsync(userId);
        return Ok();
    }
}
