using CloudApp.Web.Api;
using CloudApp.Web.Components;
using CloudApp.Web.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddSingleton<TaskStore>();
builder.Services.AddScoped(sp =>
{
    var navigationManager = sp.GetRequiredService<Microsoft.AspNetCore.Components.NavigationManager>();
    return new HttpClient { BaseAddress = new Uri(navigationManager.BaseUri) };
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

var tasks = app.MapGroup("/api/tasks");
tasks.MapGet(string.Empty, (TaskStore store) => Results.Ok(store.GetAll()));
tasks.MapPost(string.Empty, (CreateTaskRequest body, TaskStore store) =>
{
    if (string.IsNullOrWhiteSpace(body.Name))
    {
        return Results.BadRequest("Name is required.");
    }

    var created = store.Add(body.Name);
    return Results.Created($"/api/tasks/{created.Id}", created);
});
tasks.MapDelete("/{id:guid}", (Guid id, TaskStore store) =>
    store.Delete(id) ? Results.NoContent() : Results.NotFound());

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
