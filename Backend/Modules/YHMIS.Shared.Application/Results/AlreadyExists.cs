namespace YHMIS.Shared.Application.Results;

public readonly record struct AlreadyExists(string? Value = null, string? Property = null);