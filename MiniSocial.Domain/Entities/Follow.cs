namespace MiniSocial.Domain.Entities;

public class Follow
{
    public int Id { get; set; }
    public int FollowerId { get; set; }
    public int FollowedId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    private object? DbModel { get; set; }

    public void Validate()
    {
        if (FollowerId <= 0)
            throw new Exception("FollowerId is required");

        if (FollowedId <= 0)
            throw new Exception("FollowedId is required");

        if (FollowerId == FollowedId)
            throw new Exception("A user cannot follow himself");
    }

    public void TrackDbModel<T>(T dbModel)
    {
        DbModel = dbModel;
    }

    public void TrackId()
    {
        if (DbModel == null)
            throw new Exception("DbModel is required. No model to track.");

        Type type = DbModel.GetType();
        if (int.TryParse(type.GetProperty(nameof(Id))?.GetValue(DbModel)?.ToString(), out int id))
        {
            Id = id;
        }
    }
}