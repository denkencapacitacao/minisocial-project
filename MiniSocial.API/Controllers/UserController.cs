using System.Net.Mime;
using Microsoft.AspNetCore.Mvc;
using MiniSocial.Application.DTOs.User;
using MiniSocial.Application.Interfaces.User;

namespace MiniSocial_API.Controllers;

[ApiController, Route("api/users")]
public class UserController : ControllerBase
{
    [HttpPost]
    [Produces(MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(CreateUserResponse), StatusCodes.Status201Created)]
    public IActionResult AddUser(
        [FromServices] ICreateUser service,
        [FromBody] CreateUserRequest request)
    {
        CreateUserResponse createdUser = service.Execute(request);
        return Created(string.Empty, createdUser);
    }

    [HttpGet]
    [Produces(MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(List<UserResponse>), StatusCodes.Status200OK)]
    public IActionResult GetUsers([FromServices] IGetAllUsers service)
    {
        List<UserResponse> response = service.Execute();
        return Ok(response);
    }

    [HttpGet("{userId:int}")]
    [Produces(MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(GetUserByIdResponse), StatusCodes.Status200OK)]
    public IActionResult GetUserById(
        int userId,
        [FromServices] IGetUserById service)
    {
        GetUserByIdResponse response = service.Execute(userId);
        return Ok(response);
    }
}