namespace YHMIS.Shared.Abstractions;

public abstract class Handler(IUnitOfWork unitOfWork) : IHandler
{
    public bool CanSaveChanges {get; set;} = true;

    public virtual Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        if(CanSaveChanges)
            return unitOfWork.SaveChangesAsync(cancellationToken);
        else
            return Task.CompletedTask;
    }
}