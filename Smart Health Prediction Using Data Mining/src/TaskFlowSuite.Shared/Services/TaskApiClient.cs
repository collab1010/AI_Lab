using System.Net.Http.Headers;
using System.Net.Http.Json;
using TaskFlowSuite.Shared.Models;

namespace TaskFlowSuite.Shared.Services;

public class TaskApiClient
{
    private readonly HttpClient _http;
    private readonly AuthStateService _authState;

    public TaskApiClient(HttpClient http, AuthStateService authState)
    {
        _http = http;
        _authState = authState;
    }

    private void AttachAuthHeader()
    {
        _http.DefaultRequestHeaders.Authorization = !string.IsNullOrWhiteSpace(_authState.Token)
            ? new AuthenticationHeaderValue("Bearer", _authState.Token)
            : null;
    }

    public async Task<(bool Success, string? Error)> LoginAsync(LoginRequest request)
    {
        try
        {
            var response = await _http.PostAsJsonAsync("api/auth/login", request);
            if (!response.IsSuccessStatusCode) return (false, "Invalid email or password.");
            var auth = await response.Content.ReadFromJsonAsync<AuthResponse>();
            if (auth is null) return (false, "Empty server response.");
            await _authState.SetAuthenticatedAsync(auth.Token, auth.FullName, auth.Email);
            return (true, null);
        }
        catch (Exception ex) { return (false, $"API unreachable: {ex.Message}"); }
    }

    public async Task<(bool Success, string? Error)> RegisterAsync(RegisterRequest request)
    {
        try
        {
            var response = await _http.PostAsJsonAsync("api/auth/register", request);
            if (!response.IsSuccessStatusCode) return (false, await response.Content.ReadAsStringAsync());
            var auth = await response.Content.ReadFromJsonAsync<AuthResponse>();
            if (auth is null) return (false, "Empty server response.");
            await _authState.SetAuthenticatedAsync(auth.Token, auth.FullName, auth.Email);
            return (true, null);
        }
        catch (Exception ex) { return (false, $"API unreachable: {ex.Message}"); }
    }

    public async Task<List<TaskItemDto>> GetTasksAsync(string? search = null, TaskStatusFilter filter = TaskStatusFilter.All)
    {
        AttachAuthHeader();
        var query = $"api/tasks?filter={filter}&search={Uri.EscapeDataString(search ?? string.Empty)}";
        return await _http.GetFromJsonAsync<List<TaskItemDto>>(query) ?? new List<TaskItemDto>();
    }

    public async Task<DashboardSummaryDto> GetDashboardAsync()
    {
        AttachAuthHeader();
        return await _http.GetFromJsonAsync<DashboardSummaryDto>("api/tasks/summary") ?? new DashboardSummaryDto();
    }

    public async Task<TaskItemDto?> CreateTaskAsync(CreateTaskRequest request)
    {
        AttachAuthHeader();
        var response = await _http.PostAsJsonAsync("api/tasks", request);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<TaskItemDto>();
    }

    public async Task ToggleCompleteAsync(Guid id)
    {
        AttachAuthHeader();
        (await _http.PatchAsync($"api/tasks/{id}/toggle", null)).EnsureSuccessStatusCode();
    }

    public async Task DeleteTaskAsync(Guid id)
    {
        AttachAuthHeader();
        (await _http.DeleteAsync($"api/tasks/{id}")).EnsureSuccessStatusCode();
    }
}
