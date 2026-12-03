using TaskFlowSuite.Shared.Services;
using TaskFlowSuite.Web.Components;
using TaskFlowSuite.Web.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorComponents().AddInteractiveServerComponents();
builder.Services.AddScoped<AuthStateService>();
builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.Configuration["ApiBaseUrl"] ?? "http://localhost:5101/") });
builder.Services.AddScoped<TaskApiClient>();
builder.Services.AddScoped<IFormFactorService, WebFormFactorService>();
builder.Services.AddScoped<ITokenStorageService, WebTokenStorageService>();
builder.Services.AddScoped<INativeFeedbackService, WebFeedbackService>();

var app = builder.Build();
app.UseStaticFiles();
app.UseAntiforgery();
app.MapRazorComponents<App>().AddInteractiveServerRenderMode().AddAdditionalAssemblies(typeof(TaskFlowSuite.Shared.Routes).Assembly);
app.Run();
