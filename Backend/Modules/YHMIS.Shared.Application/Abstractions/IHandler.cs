namespace YHMIS.Shared.Application.Abstractions;


/// <summary>
/// It serves just to sync save logic, overall for transactions.
/// </summary>
public interface IHandler
{
    bool CanSaveChanges {get; set;}

    Task SaveChangesAsync(CancellationToken cancellationToken);
}