
using System.Linq.Expressions;
using YHMIS.Shared.Application.Abstractions;
using YHMIS.Shared.Results;
using YHMIS.Thirdparty.Application.Thirdparties.Dtos;
using YHMIS.Thirdparty.Domain.Roles;
using YHMIS.Thirdparty.Domain.Thirdparties;
using ThirdpartyE = YHMIS.Thirdparty.Domain.Thirdparties;

namespace YHMIS.Thirdparty.Application.Thirdparties.Contracts;

public interface IThirdpartyRepository : IRepository<int, ThirdpartyE.Thirdparty>
{
    /// <summary>
    /// Creates a new third-party.
    /// </summary>
    /// <returns>Third-party id</returns>
    Task<int> AddAsync(ThirdpartyE.Thirdparty thirdparty);

    Task<bool> ExistsAsync(int id);


    Task<ThirdpartyE.Thirdparty?> GetLastAsync();

    Task<IEnumerable<ThirdpartyWithRoles>> GetWithRolesAsync
    (IEnumerable<int> thirdpartyIds);
}