namespace JobFinder.Sources.Responses;

public class PracujPlResponse
{
    public required List<PracujGroupedOffer> GroupedOffers { get; set; }
}

public record PracujOffer(
    long PartitionId,
    string OfferAbsoluteUri,
    string? DisplayWorkplace);

public record PracujGroupedOffer(
    string GroupId,
    string JobTitle,
    string? CompanyName,
    DateTimeOffset InitialPublicated,
    string? SalaryDisplayText,
    bool IsRemoteWorkAllowed,
    List<PracujOffer> Offers,
    List<string> PositionLevels,
    List<string> TypesOfContract,
    List<string> WorkModes);
