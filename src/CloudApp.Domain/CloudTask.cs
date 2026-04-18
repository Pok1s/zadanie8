namespace CloudApp.Domain;

/// <summary>
/// Model zadania w chmurze. Nowe zadanie domyślnie nie jest ukończone (strażnik logiki).
/// </summary>
public class CloudTask
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Name { get; set; } = string.Empty;

    public bool IsCompleted { get; set; }
}
