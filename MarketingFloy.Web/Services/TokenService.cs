namespace MarketingFloy.Web.Services;

public class TokenService
{
    public string? Token { get; private set; }
    public string? Username { get; private set; }
    public bool IsAuthenticated => !string.IsNullOrEmpty(Token);

    public void SetToken(string token, string username)
    {
        Token = token;
        Username = username;
    }

    public void Clear()
    {
        Token = null;
        Username = null;
    }
}
