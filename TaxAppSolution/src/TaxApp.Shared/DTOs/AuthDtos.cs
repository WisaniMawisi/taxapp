namespace TaxApp.Shared.DTOs;

public class RegisterRequest
{
    public string Email { get; set; }
    public string Password { get; set; }
    public string FullName { get; set; }

    public RegisterRequest(string email, string password, string fullName)
    {
        Email = email;
        Password = password;
        FullName = fullName;
    }
}

public class LoginRequest
{
    public string Email { get; set; }
    public string Password { get; set; }

    public LoginRequest(string email, string password)
    {
        Email = email;
        Password = password;
    }
}

public class GoogleLoginRequest
{
    public string IdToken { get; set; }

    public GoogleLoginRequest(string idToken)
    {
        IdToken = idToken;
    }
}

public class AuthResponse
{
    public string Token { get; set; }
    public Guid UserId { get; set; }
    public string Email { get; set; }
    public string FullName { get; set; }

    public AuthResponse(string token, Guid userId, string email, string fullName)
    {
        Token = token;
        UserId = userId;
        Email = email;
        FullName = fullName;
    }
}