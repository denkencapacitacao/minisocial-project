using System.Net.Mime;
using Microsoft.AspNetCore.Mvc;
using MiniSocial.Application.DTOs.Reaction;
using MiniSocial.Application.Interfaces.Reaction;

namespace MiniSocial_API.Controllers;

[ApiController, Route("api")]
public class ReactionsController : ControllerBase
{
    [HttpPost("reactions")]
    [Produces(MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(ReactionResponse), StatusCodes.Status201Created)]
    public IActionResult AddReaction(
        [FromServices] ICreateReaction service,
        [FromBody] CreateReactionRequest request)
    {
        ReactionResponse response = service.Execute(request);
        return Created(string.Empty, response);
    }

    [HttpGet("posts/{postId:int}/reactions")]
    [Produces(MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(List<ReactionResponse>), StatusCodes.Status200OK)]
    public IActionResult GetReactionsByPostId(int postId, [FromServices] IGetReactionsByPostId service)
    {
        List<ReactionResponse> response = service.Execute(postId);
        return Ok(response);
    }
}

