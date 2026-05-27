using System.Net.Mime;
using Microsoft.AspNetCore.Mvc;
using MiniSocial.Application.DTOs.Feed;
using MiniSocial.Application.Interfaces.Feed;

namespace MiniSocial_API.Controllers;

[ApiController, Route("api/feed")]
public class FeedController : ControllerBase
{
    [HttpGet("{userId:int}")]
    [Produces(MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(List<FeedItemResponse>), StatusCodes.Status200OK)]
    public IActionResult GetFeedByUserId(int userId, [FromServices] IGetFeedByUserId service)
    {
        List<FeedItemResponse> response = service.Execute(userId);
        return Ok(response);
    }
}

