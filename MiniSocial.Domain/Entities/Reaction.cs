using MiniSocial.Domain.Enums;

namespace MiniSocial.Domain.Entities;

public class Reaction
{
    public int Id { get; set; }
    public int PostId { get; set; }
    public int UserId { get; set; }
    public ReactionType Type { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    private object? DbModel { get; set; }

    public void Validate()
    {
        if (PostId <= 0)
            throw new Exception("PostId is required");

        if (UserId <= 0)
            throw new Exception("UserId is required");

        if (!Enum.IsDefined(typeof(ReactionType), Type))
            throw new Exception("Reaction type is invalid");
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