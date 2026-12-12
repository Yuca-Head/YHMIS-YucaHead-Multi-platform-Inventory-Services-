namespace YHMIS.Shared.Abstractions;

public abstract class Hanlder(IUnitOfWork unitOfWork) : IHandler
{
    public bool CanSaveChanges {get; set;} = true;

    public virtual Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        if(CanSaveChanges)
            return unitOfWork.SaveChangesAsync(cancellationToken);
        else
            return Task.CompletedTask;
    }
}