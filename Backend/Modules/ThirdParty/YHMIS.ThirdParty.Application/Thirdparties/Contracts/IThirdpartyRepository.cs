
using YHMIS.Shared.Results;
using YHMIS.Thirdparty.Application.Thirdparties.Dtos;

namespace YHMIS.Thirdparty.Application.Thirdparties.Contracts;

public interface IThirdpartyRepository
{
    /// <summary>
    /// Creates a new third-party.
    /// </summary>
    /// <returns>New thirdparty created.</returns>
    Task<Domain.Thirdparties.Thirdparty> AddAsync(Domain.Thirdparties.Thirdparty thirdparty);

    Task<bool> Exists(int id);
}