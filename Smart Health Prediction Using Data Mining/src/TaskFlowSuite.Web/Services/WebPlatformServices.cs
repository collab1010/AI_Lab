using Microsoft.JSInterop;
using TaskFlowSuite.Shared.Services;

namespace TaskFlowSuite.Web.Services;

public class WebFormFactorService : IFormFactorService
{
    public string GetFormFactor() => "Web Browser";
    public string GetPlatform() => Environment.OSVersion.ToString();
    public bool IsNativeHybrid => false;
}

public class WebTokenStorageService : ITokenStorageService
{
    private readonly IJSRuntime _js;
    public WebTokenStorageService(IJSRuntime js) => _js = js;

    public async Task SaveTokenAsync(string token, string fullName, string email)
    {
        await _js.InvokeVoidAsync("localStorage.setItem", "tf_token", token);
        await _js.InvokeVoidAsync("localStorage.setItem", "tf_name", fullName);
        await _js.InvokeVoidAsync("localStorage.setItem", "tf_email", email);
    }
    public async Task<string?> GetTokenAsync() { try { return await _js.InvokeAsync<string?>("localStorage.getItem", "tf_token"); } catch { return null; } }
    public async Task<(string? FullName, string? Email)> GetUserProfileAsync()
    {
        try { return (await _js.InvokeAsync<string?>("localStorage.getItem", "tf_name"), await _js.InvokeAsync<string?>("localStorage.getItem", "tf_email")); }
        catch { return (null, null); }
    }
    public async Task ClearAsync()
    {
        await _js.InvokeVoidAsync("localStorage.removeItem", "tf_token");
        await _js.InvokeVoidAsync("localStorage.removeItem", "tf_name");
        await _js.InvokeVoidAsync("localStorage.removeItem", "tf_email");
    }
}

public class WebFeedbackService : INativeFeedbackService
{
    private readonly IJSRuntime _js;
    public WebFeedbackService(IJSRuntime js) => _js = js;
    public async Task NotifyAsync(string title, string message) => await _js.InvokeVoidAsync("console.log", $"[{title}] {message}");
    public void TriggerHapticClick() { }
}
