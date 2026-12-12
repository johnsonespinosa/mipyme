namespace Infrastructure.Authorization;

public interface IPermissionProvider
{
    Task<IReadOnlyList<string>> GetForUserIdAsync(Guid userId);
}