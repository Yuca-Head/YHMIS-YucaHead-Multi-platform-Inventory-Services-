namespace YHMIS.Thirdparty.Application.ThirdpartyRoles.UseCases.AssignRole;

public readonly record struct AssignRoleCommand(int ThirdpartyId, string? Code);