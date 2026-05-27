using Microsoft.Extensions.DependencyInjection;
using MiniSocial.Application.Interfaces.Comment;
using MiniSocial.Application.Interfaces.Feed;
using MiniSocial.Application.Interfaces.Follow;
using MiniSocial.Application.Interfaces.Post;
using MiniSocial.Application.Interfaces.Reaction;
using MiniSocial.Application.Interfaces.User;
using MiniSocial.Application.Services.Comment;
using MiniSocial.Application.Services.Feed;
using MiniSocial.Application.Services.Follow;
using MiniSocial.Application.Services.Post;
using MiniSocial.Application.Services.Reaction;
using MiniSocial.Application.Services.User;

namespace MiniSocial.Application;

public static class ApplicationDependencyInjectionExtension
{
    public static void AddApplication(this IServiceCollection service)
    {
        service.AddScoped<ICreateUser, CreateUserService>();
        service.AddScoped<IGetAllUsers, GetAllUsersService>();
        service.AddScoped<IGetUserById, GetUserByIdService>();

        service.AddScoped<ICreatePost, CreatePostService>();
        service.AddScoped<IGetAllPosts, GetAllPostsService>();
        service.AddScoped<IGetPostById, GetPostByIdService>();
        service.AddScoped<IGetPostsByUserId, GetPostsByUserIdService>();

        service.AddScoped<ICreateComment, CreateCommentService>();
        service.AddScoped<IGetCommentsByPostId, GetCommentsByPostIdService>();

        service.AddScoped<ICreateReaction, CreateReactionService>();
        service.AddScoped<IGetReactionsByPostId, GetReactionsByPostIdService>();

        service.AddScoped<IFollowUser, FollowUserService>();
        service.AddScoped<IGetFollowingByUserId, GetFollowingByUserIdService>();

        service.AddScoped<IGetFeedByUserId, GetFeedByUserIdService>();
    }
}