namespace TaskFlowSuite.Shared.Services;

public class AuthStateService
{
    private readonly ITokenStorageService _storage;
    public AuthStateService(ITokenStorageService storage) => _storage = storage;

    public bool IsAuthenticated { get; private set; }
    public string? Token { get; private set; }
    public string? FullName { get; private set; }
    public string? Email { get; private set; }
    public event Action? OnAuthStateChanged;

    public async Task InitializeAsync()
    {
        var token = await _storage.GetTokenAsync();
        if (!string.IsNullOrWhiteSpace(token))
        {
            var profile = await _storage.GetUserProfileAsync();
            Token = token;
            FullName = profile.FullName ?? "Developer";
            Email = profile.Email;
            IsAuthenticated = true;
            OnAuthStateChanged?.Invoke();
        }
    }

    public async Task SetAuthenticatedAsync(string token, string fullName, string email)
    {
        await _storage.SaveTokenAsync(token, fullName, email);
        Token = token;
        FullName = fullName;
        Email = email;
        IsAuthenticated = true;
        OnAuthStateChanged?.Invoke();
    }

    public async Task LogoutAsync()
    {
        await _storage.ClearAsync();
        Token = null;
        FullName = null;
        Email = null;
        IsAuthenticated = false;
        OnAuthStateChanged?.Invoke();
    }
}
