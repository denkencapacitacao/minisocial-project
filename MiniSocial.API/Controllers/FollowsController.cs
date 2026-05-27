using System.Net.Mime;
using Microsoft.AspNetCore.Mvc;
using MiniSocial.Application.DTOs.Follow;
using MiniSocial.Application.DTOs.User;
using MiniSocial.Application.Interfaces.Follow;

namespace MiniSocial_API.Controllers;

[ApiController, Route("api")]
public class FollowsController : ControllerBase
{
    [HttpPost("follows")]
    [Produces(MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(FollowResponse), StatusCodes.Status201Created)]
    public IActionResult FollowUser(
        [FromServices] IFollowUser service,
        [FromBody] FollowUserRequest request)
    {
        FollowResponse response = service.Execute(request);
        return Created(string.Empty, response);
    }

    [HttpGet("users/{userId:int}/following")]
    [Produces(MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(List<UserResponse>), StatusCodes.Status200OK)]
    public IActionResult GetFollowingByUserId(int userId, [FromServices] IGetFollowingByUserId service)
    {
        List<UserResponse> response = service.Execute(userId);
        return Ok(response);
    }
}

