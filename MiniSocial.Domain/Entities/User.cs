namespace MiniSocial.Domain.Entities;

public class User
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string Username { get; set; }
    public required string Email { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    private object? DbModel { get; set; } = null;

    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(Email))
            throw new Exception("Email is required");

        if (string.IsNullOrWhiteSpace(Username))
            throw new Exception("Username is required");

        if (string.IsNullOrWhiteSpace(Name))
            throw new Exception("Name is required");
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