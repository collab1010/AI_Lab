namespace TaskFlowSuite.Shared.Services;

public interface IFormFactorService
{
    string GetFormFactor();
    string GetPlatform();
    bool IsNativeHybrid { get; }
}

public interface ITokenStorageService
{
    Task SaveTokenAsync(string token, string fullName, string email);
    Task<string?> GetTokenAsync();
    Task<(string? FullName, string? Email)> GetUserProfileAsync();
    Task ClearAsync();
}

public interface INativeFeedbackService
{
    Task NotifyAsync(string title, string message);
    void TriggerHapticClick();
}
