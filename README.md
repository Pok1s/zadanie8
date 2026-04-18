# CloudApp (.NET 8)

Aplikacja Blazor Server z Minimal API (`/api/tasks`), model `CloudTask` w `CloudApp.Domain` oraz testy xUnit.

## Uruchomienie

```bash
dotnet restore CloudApp.sln
dotnet run --project src/CloudApp.Web/CloudApp.Web.csproj
```

Strona główna: lista zadań, dodawanie i przycisk **Usuń** (wywołanie `DELETE /api/tasks/{id}`).

## Testy

```bash
dotnet test CloudApp.sln
```

Test `NewTask_ShouldNotBeCompleted` sprawdza, że nowe zadanie ma `IsCompleted == false`.

## API

- `GET /api/tasks` — lista  
- `POST /api/tasks` — JSON: `{ "name": "tekst" }`  
- `DELETE /api/tasks/{id}` — usunięcie  

Logika in-memory: `TaskStore`, endpointy w `Program.cs`.

## CI/CD

Workflow w `.github/workflows/azure-webapp-dotnet.yml`: build, testy, publikacja i (przy skonfigurowanym sekrecie) wdrożenie do Azure App Service. Przykładowy adres wdrożenia: `https://test-adi-e922c62e.azurewebsites.net`.
