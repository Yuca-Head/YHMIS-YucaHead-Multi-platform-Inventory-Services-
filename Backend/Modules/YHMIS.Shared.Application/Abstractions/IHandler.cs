namespace YHMIS.Shared.Application.Abstractions;


/// <summary>
/// It serves just to sync save logic, overall for transactions.
/// </summary>
public interface IHandler
{
    bool AllowedToSaveChanges {get; set;}

    Task SaveChangesAsync(CancellationToken cancellationToken);
}