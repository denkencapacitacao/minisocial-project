using MiniSocial.Domain.Entities;
using MiniSocial.Domain.Interfaces.Repositories;
using Npgsql;

namespace MiniSocial.Infrastructure.Data.Repositories;

public class NpgsqlFeedRepository : IFeedRepository
{
    private readonly string _connectionString;

    public NpgsqlFeedRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public List<FeedItem> GetByUserId(int userId)
    {
        const string sql = @"
            SELECT
                p.id AS post_id,
                u.username,
                p.content,
                p.created_at,
                COUNT(DISTINCT c.id)::int AS comments_count,
                COUNT(DISTINCT r.id)::int AS reactions_count
            FROM follows f
            INNER JOIN posts p ON p.user_id = f.followed_id
            INNER JOIN users u ON u.id = p.user_id
            LEFT JOIN comments c ON c.post_id = p.id
            LEFT JOIN reactions r ON r.post_id = p.id
            WHERE f.follower_id = @userId
            GROUP BY p.id, u.username, p.content, p.created_at
            ORDER BY p.created_at DESC;";

        List<FeedItem> items = new();

        using NpgsqlConnection connection = new(_connectionString);
        connection.Open();

        using NpgsqlCommand command = new(sql, connection);
        command.Parameters.AddWithValue("userId", userId);

        using NpgsqlDataReader reader = command.ExecuteReader();
        while (reader.Read())
        {
            items.Add(new FeedItem()
            {
                PostId = reader.GetInt32(reader.GetOrdinal("post_id")),
                Username = reader.GetString(reader.GetOrdinal("username")),
                Content = reader.GetString(reader.GetOrdinal("content")),
                CreatedAt = reader.GetDateTime(reader.GetOrdinal("created_at")),
                CommentsCount = reader.GetInt32(reader.GetOrdinal("comments_count")),
                ReactionsCount = reader.GetInt32(reader.GetOrdinal("reactions_count"))
            });
        }

        return items;
    }
}


