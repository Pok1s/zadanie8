# CloudApp — Artefakt 8 (bezpiecznik + CI/CD)

Monorepo .NET 8: biblioteka domenowa `CloudTask`, aplikacja Blazor Server (`CloudApp.Web`) z API REST oraz projekt testów xUnit.

## Struktura

| Ścieżka | Opis |
|--------|------|
| `src/CloudApp.Domain` | Model `CloudTask` (namespace `CloudApp.Domain`) |
| `src/CloudApp.Web` | Frontend (Blazor) + backend (Minimal API `/api/tasks`) |
| `tests/CloudApp.Tests` | Test jednostkowy „strażnika” (`NewTask_ShouldNotBeCompleted`) |
| `.github/workflows/azure-webapp-dotnet.yml` | GitHub Actions: restore, build, test, publish, artefakt, **deploy do Azure** (tylko `push` na `main`) |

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

Wdrożona aplikacja (Linux, .NET 8): **`https://test-adi-e922c62e.azurewebsites.net`**

- W GitHub Actions ustawiony jest sekret **`AZURE_WEBAPP_PUBLISH_PROFILE`** (publish profile z Azure).  
- Po **push** na **`main`** workflow buduje projekt i wykonuje **`azure/webapps-deploy`** do aplikacji **`test-adi-e922c62e`** (grupa zasobów `test`, subskrypcja ADI-Production).  
- Opcjonalnie w portalu możesz nadal skonfigurować **Deployment Center** (osobny screen do PDF) — nie jest wymagany, jeśli CI już deployuje z GitHub.

## API (backend — 8.4)

- `GET /api/tasks` — lista zadań  
- `POST /api/tasks` — body JSON: `{ "name": "tekst" }`  
- `DELETE /api/tasks/{id}` — usunięcie zadania  

Logika zapisu jest w `TaskStore` (singleton), wywoływana z endpointów w `Program.cs`.

## PDF do Moodle

Złóż **jeden** plik `Artefakt08_Imie_Nazwisko_Numer.pdf` ze screenami: kod testu + wynik `dotnet test`, Azure Deployment Center + fragment workflow, sukces CI + aplikacja po zmianach, przycisk **Usuń**, zaktualizowany README na GitHubie.
