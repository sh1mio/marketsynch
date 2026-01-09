using System.Security.Claims;
using Market.Domain.Abstractions.Storage;
using Market.Domain.Entities.BusinessEntities.OrderEntities;
using Market.Infrastructure.Storage.DataManipulations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Interface.Controllers;

[Route("api/[controller]")]
[ApiController]
public class FileController(IRepository<FileModel> fileRepo, IRepository<Order> orderRepo, IWebHostEnvironment appEnvironment) : ControllerBase
{
    private readonly IRepository<FileModel> _fileRepo = fileRepo;
    private readonly IRepository<Order> _orderRepo = orderRepo;
    private readonly IWebHostEnvironment _appEnvironment = appEnvironment;

    [HttpPost("{orderId}")]
    public async Task<IActionResult> AddFile(Guid orderId, IFormFile file)
    {
        Order? order = await _orderRepo.ReadByIdAsync(orderId);
        if (order == null)
            return BadRequest("Заявка не найдена");

        if (file == null)
            return BadRequest("Файл не может быть пустым");

        string path = "/Files/" + file.FileName;
        using (var fileStream = new FileStream(_appEnvironment.ContentRootPath + path, FileMode.Create))
        {
            await file.CopyToAsync(fileStream);
        }

        FileModel fileModel = new() { Id = Guid.NewGuid(), Name = file.FileName, Path = path, OrderId = orderId };
        await _fileRepo.CreateAsync(fileModel);
        
        return Ok();
    }

    [HttpGet("{orderId}"), Authorize(Roles = $"Admin, ActiveContractor, ActiveCustomer")]
    public async Task<IActionResult> GetFile(Guid orderId)
    {
        var userId = new Guid(HttpContext.User.FindFirst("Id")?.Value 
            ?? throw new ArgumentException("В токене нет идентификатора пользователя")); 
            
        Order? order = await _orderRepo.ReadByIdAsync(orderId);
        if (order == null)
            return BadRequest("Такой заявки нет");
        
        if(order.UserId != userId)
            return BadRequest("Заявка не принадлежит пользователю");

        var fileModel = await _fileRepo.ReadAsync(manipulations: new DataManipulationDTO()
        {
            Filters = new() { { "OrderId", orderId} }
        });

        if (fileModel == null)
            return BadRequest("Файл не найден");

        var net = new System.Net.WebClient();
        var data = net.DownloadData(_appEnvironment.ContentRootPath + fileModel.Path);
        var content = new MemoryStream(data);
        return File(content, "APPLICATION/octet-stream", fileModel.Name);
    }
}
