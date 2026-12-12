namespace Application.Common.Authentication;

public interface IUserContext
{
    Guid UserId { get; }
    string Role { get; }
}