using JobFinder.Models;

namespace JobFinder.Converters;

public static class JobPostKeyConverter
{
    public static List<JobPostKey> ToJobPostKeys(this List<JobPost> jobPosts)
    {
        return jobPosts.Select
        (
            jobPost => new JobPostKey(jobPost.Url!, jobPost.Source)
        )
        .ToList();
    }
}
