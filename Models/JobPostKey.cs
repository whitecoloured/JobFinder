namespace JobFinder.Models;

public class JobPostKey
{
    public string Id { get; private set; }

    public string Source { get; private set; }

    public JobPostKey(string id, string source)
    {
        Id = id;
        Source = source;
    }
}
