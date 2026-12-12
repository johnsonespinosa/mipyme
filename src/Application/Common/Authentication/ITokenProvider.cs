using Domain.Entities;

namespace Application.Common.Authentication;

public interface ITokenProvider
{
    AccessTokenResult Create(User user);
}
