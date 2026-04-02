using HomelessnessOutreach.Api.Models;
using Polly;

public interface IOutreachService
{
    Task<bool> IngestDataAsync(OutreachRequest request);
}

public class OutreachService : IOutreachService
{
    private readonly AppDbContext _context;
    private readonly ILogger<OutreachService> _logger;
    public OutreachService(AppDbContext context, ILogger<OutreachService> logger)
    {
        _context = context;
        _logger = logger;
    }
    public async Task<bool> IngestDataAsync(OutreachRequest request)
    {
        var retryPolicy = Policy.Handle<Exception>()
                          .WaitAndRetryAsync(2, _=>TimeSpan.FromSeconds(1));
        
        return await retryPolicy.ExecuteAsync(async () =>
        {
            if (string.IsNullOrWhiteSpace(request.RemoteId)) return false;

            var encounter = new ClientEncounter
            {
                ExternalId = request.RemoteId,
                ClientName = request.Name.Trim().ToUpper(),
                EncounterDate = DateTime.UtcNow,
                ServiceProvided = request.ServiceType
            };

            _context.Encounters.Add(encounter);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Ingested record {Id} for {Name}", request.RemoteId, request.Name);
            return true;
        });
    }
}