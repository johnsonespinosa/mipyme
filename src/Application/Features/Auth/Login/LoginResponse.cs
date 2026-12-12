namespace Application.Features.Auth.Login;

public sealed record LoginResponse(string AccessToken, int ExpiresIn, string TokenType);
