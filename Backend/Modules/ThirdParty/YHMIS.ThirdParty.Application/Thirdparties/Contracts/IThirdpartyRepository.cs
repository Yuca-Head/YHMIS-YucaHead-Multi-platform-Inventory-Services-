
using YHMIS.Shared.Results;
using YHMIS.Thirdparty.Application.Thirdparties.Dtos;

namespace YHMIS.Thirdparty.Application.Thirdparties.Contracts;

public interface IThirdpartyRepository
{
    Task<Result<Domain.Thirdparties.Thirdparty>> Create(string name, string? ruc);
}