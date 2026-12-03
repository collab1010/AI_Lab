using TaskFlowSuite.Shared.Services;

namespace TaskFlowSuite.Maui.Services;

public class MauiFormFactorService : IFormFactorService
{
    public string GetFormFactor() => DeviceInfo.Current.Idiom.ToString();
    public string GetPlatform() => $"{DeviceInfo.Current.Platform} {DeviceInfo.Current.VersionString}";
    public bool IsNativeHybrid => true;
}

public class MauiTokenStorageService : ITokenStorageService
{
    public async Task SaveTokenAsync(string token, string fullName, string email)
    {
        await SecureStorage.Default.SetAsync("tf_token", token);
        Preferences.Default.Set("tf_name", fullName);
        Preferences.Default.Set("tf_email", email);
    }
    public async Task<string?> GetTokenAsync() => await SecureStorage.Default.GetAsync("tf_token");
    public Task<(string? FullName, string? Email)> GetUserProfileAsync() =>
        Task.FromResult<(string?, string?)>((Preferences.Default.Get<string?>("tf_name", null), Preferences.Default.Get<string?>("tf_email", null)));
    public Task ClearAsync()
    {
        SecureStorage.Default.Remove("tf_token");
        Preferences.Default.Remove("tf_name");
        Preferences.Default.Remove("tf_email");
        return Task.CompletedTask;
    }
}

public class MauiNativeFeedbackService : INativeFeedbackService
{
    public async Task NotifyAsync(string title, string message)
    {
        if (Application.Current?.Windows.FirstOrDefault()?.Page is Page page)
            await page.DisplayAlert(title, message, "OK");
    }
    public void TriggerHapticClick() { try { HapticFeedback.Default.Perform(HapticFeedbackType.Click); } catch { } }
}
