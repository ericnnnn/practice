namespace HomelessnessOutreach.Api.Models;
public class ClientEncounter
{
    public int Id { get; set; }
    public string ExternalId { get; set; }
    public string ClientName { get; set; }
    public DateTime EncounterDate { get; set; }
    public string ServiceProvided { get; set; }
}