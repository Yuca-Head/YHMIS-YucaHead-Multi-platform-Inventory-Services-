namespace YHMIS.Shared.Application.Abstractions;

public abstract class Handler(IUnitOfWork unitOfWork) : IHandler
{
    public bool AllowedToSaveChanges {get; set;} = true;

    public virtual Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        if(AllowedToSaveChanges)
            return unitOfWork.SaveChangesAsync(cancellationToken);
        else
            return Task.CompletedTask;
    }
}