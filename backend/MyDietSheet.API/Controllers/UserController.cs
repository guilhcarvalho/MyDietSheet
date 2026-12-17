using Microsoft.AspNetCore.Mvc;
using MyDietSheet.API.DTO;
using MyDietSheet.API.Models;
using MyDietSheet.API.Services;

namespace MyDietSheet.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController(UserService userService) : ControllerBase
{
    private readonly UserService _userService = userService;

    [HttpGet]
    public async Task<ActionResult<ICollection<User>>> ListAsync()
    {
        ICollection<User> response = await _userService.ListAsync();
        return Ok(response);
    }

    [HttpPost]
    public async Task<ActionResult> UserRegisterAsync([FromBody] UserRegisterAsyncIn dto)
    {
        try
        {
            await _userService.UserRegisterAsync(dto);
            return StatusCode(201, "Conta registrada com sucesso!");
        }
        catch (Exception ex)
        {
            return Conflict(ex.Message);
        }
    }

    /*
    [HttpDelete("{id}")]
    public async Task<ActionResult> UserDeleteAsync(int id)
    // Controller que recebe UserDeleteAsync(Exclusão de usuário).
    {
        await _userService.UserDeleteAsync(id);
        return NoContent();
    }
    */
}


