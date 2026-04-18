# CloudApp — Artefakt 8 (bezpiecznik + CI/CD)

Monorepo .NET 8: biblioteka domenowa `CloudTask`, aplikacja Blazor Server (`CloudApp.Web`) z API REST oraz projekt testów xUnit.

## Struktura

| Ścieżka | Opis |
|--------|------|
| `src/CloudApp.Domain` | Model `CloudTask` (namespace `CloudApp.Domain`) |
| `src/CloudApp.Web` | Frontend (Blazor) + backend (Minimal API `/api/tasks`) |
| `tests/CloudApp.Tests` | Test jednostkowy „strażnika” (`NewTask_ShouldNotBeCompleted`) |
| `.github/workflows/azure-webapp-dotnet.yml` | GitHub Actions: restore, build, test, publish + artefakt (deploy dodaje Azure lub ręcznie) |

## Uruchomienie lokalne

```bash
dotnet restore CloudApp.sln
dotnet run --project src/CloudApp.Web/CloudApp.Web.csproj
```

Otwórz adres z konsoli (np. `https://localhost:7xxx`). Strona główna: lista zadań, **Dodaj**, przycisk **Usuń** (wywołuje `DELETE /api/tasks/{id}`).

## Testy (8.1)

```bash
dotnet test CloudApp.sln
```

Test `NewTask_ShouldNotBeCompleted` sprawdza, że nowe `CloudTask` ma `IsCompleted == false` (`Assert.False`).

## Azure + GitHub (8.2–8.3)

1. Utwórz **Azure App Service** (Web App) dla .NET 8.
2. W **Deployment Center** połącz repozytorium GitHub i pozwól Azure wygenerować workflow (lub użyj pliku z tego repozytorium).
3. Azure może utworzyć **własny** plik workflow z krokiem `azure/webapps-deploy` — możesz go scalić z tym repozytorium lub dodać ten krok ręcznie po pobraniu **Publish profile** z portalu Azure.
4. Po **push** na `main` uruchomi się CI (build + testy); po skonfigurowaniu wdrożenia sprawdź aplikację pod URL z Azure (screen do PDF — 8.3).

## API (backend — 8.4)

- `GET /api/tasks` — lista zadań  
- `POST /api/tasks` — body JSON: `{ "name": "tekst" }`  
- `DELETE /api/tasks/{id}` — usunięcie zadania  

Logika zapisu jest w `TaskStore` (singleton), wywoływana z endpointów w `Program.cs`.

## PDF do Moodle

Złóż **jeden** plik `Artefakt08_Imie_Nazwisko_Numer.pdf` ze screenami: kod testu + wynik `dotnet test`, Azure Deployment Center + fragment workflow, sukces CI + aplikacja po zmianach, przycisk **Usuń**, zaktualizowany README na GitHubie.
