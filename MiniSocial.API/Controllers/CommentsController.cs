using System.Net.Mime;
using Microsoft.AspNetCore.Mvc;
using MiniSocial.Application.DTOs.Comment;
using MiniSocial.Application.Interfaces.Comment;

namespace MiniSocial_API.Controllers;

[ApiController, Route("api")]
public class CommentsController : ControllerBase
{
    [HttpPost("comments")]
    [Produces(MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(CommentResponse), StatusCodes.Status201Created)]
    public IActionResult AddComment(
        [FromServices] ICreateComment service,
        [FromBody] CreateCommentRequest request)
    {
        CommentResponse response = service.Execute(request);
        return Created(string.Empty, response);
    }

    [HttpGet("posts/{postId:int}/comments")]
    [Produces(MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(List<CommentResponse>), StatusCodes.Status200OK)]
    public IActionResult GetCommentsByPostId(int postId, [FromServices] IGetCommentsByPostId service)
    {
        List<CommentResponse> response = service.Execute(postId);
        return Ok(response);
    }
}

