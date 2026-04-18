using CloudApp.Domain;

namespace CloudApp.Web.Services;

/// <summary>
/// Prosty magazyn w pamięci — używany przez endpointy API (backend).
/// </summary>
public class TaskStore
{
    private readonly List<CloudTask> _tasks = [];
    private readonly object _sync = new();

    public IReadOnlyList<CloudTask> GetAll()
    {
        lock (_sync)
        {
            return _tasks.OrderBy(t => t.Name).ToList();
        }
    }

    public CloudTask Add(string name)
    {
        var task = new CloudTask { Name = name.Trim() };
        lock (_sync)
        {
            _tasks.Add(task);
        }

        return task;
    }

    public bool Delete(Guid id)
    {
        lock (_sync)
        {
            var index = _tasks.FindIndex(t => t.Id == id);
            if (index < 0)
            {
                return false;
            }

            _tasks.RemoveAt(index);
            return true;
        }
    }
}
