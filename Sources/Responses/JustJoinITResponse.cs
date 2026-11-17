namespace JobFinder.Sources.Responses;

public class JustJoinITResponse
{
    public required List<JustJoinITListing> Data { get; set; }
}

public class JustJoinITListing
{
    public Guid Guid { get; set; }

    public string? Slug { get; set; }

    public string? Title { get; set; }

    public string? WorkplaceType { get; set; }

    public string? WorkingTime { get; set; }

    public string? ExperienceLevel { get; set; }

    // public Category category { get; set; }
    public string? City { get; set; }

    public string? Street { get; set; }

    // public double Latitude { get; set; }
    // public double Longitude { get; set; }
    // public bool IsRemoteInterview { get; set; }
    public string? CompanyName { get; set; }

    // public string companyLogoThumbUrl { get; set; }
    public DateTime PublishedAt { get; set; }

    // public bool isOpenToHireUkrainians { get; set; }
    // public List<Location> locations { get; set; }
    // public List<EmploymentType> employmentTypes { get; set; }
    // public List<RequiredSkill> requiredSkills { get; set; }
    // public List<object> niceToHaveSkills { get; set; }
    // public List<Language> languages { get; set; }
    public bool isPromoted { get; set; }

    public bool isSuperOffer { get; set; }

    // public string ApplyMethod { get; set; }
    public string? ApplyUrl { get; set; }

    public DateTime lastPublishedAt { get; set; }

    public DateTime expiredAt { get; set; }

    // public string companyProfileSlug { get; set; }
    // public HybridWorkSchedule hybridWorkSchedule { get; set; }
}
