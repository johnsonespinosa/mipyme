using Domain.Entities;

namespace Application.Common.Authentication;

public interface ITokenProvider
{
    string Create(User user);
}