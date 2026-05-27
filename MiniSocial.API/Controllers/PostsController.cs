using System.Net.Mime;
using Microsoft.AspNetCore.Mvc;
using MiniSocial.Application.DTOs.Post;
using MiniSocial.Application.Interfaces.Post;

namespace MiniSocial_API.Controllers;

[ApiController, Route("api/posts")]
public class PostsController : ControllerBase
{
    [HttpPost]
    [Produces(MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(PostResponse), StatusCodes.Status201Created)]
    public IActionResult AddPost(
        [FromServices] ICreatePost service,
        [FromBody] CreatePostRequest request)
    {
        PostResponse response = service.Execute(request);
        return Created(string.Empty, response);
    }

    [HttpGet]
    [Produces(MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(List<PostResponse>), StatusCodes.Status200OK)]
    public IActionResult GetPosts([FromServices] IGetAllPosts service)
    {
        List<PostResponse> response = service.Execute();
        return Ok(response);
    }

    [HttpGet("{postId:int}")]
    [Produces(MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(PostResponse), StatusCodes.Status200OK)]
    public IActionResult GetPostById(int postId, [FromServices] IGetPostById service)
    {
        PostResponse response = service.Execute(postId);
        return Ok(response);
    }

    [HttpGet("user/{userId:int}")]
    [Produces(MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(List<PostResponse>), StatusCodes.Status200OK)]
    public IActionResult GetPostsByUserId(int userId, [FromServices] IGetPostsByUserId service)
    {
        List<PostResponse> response = service.Execute(userId);
        return Ok(response);
    }
}

