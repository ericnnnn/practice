using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class OutreachController : ControllerBase {
    private readonly IOutreachService _service;
    public OutreachController(IOutreachService service) => _service = service;

    [HttpPost("ingest")]
    public async Task<IActionResult> Post([FromBody] OutreachRequest request) {
        var result = await _service.IngestDataAsync(request);
        return result ? Ok("Data Synced") : BadRequest("Invalid Data");
    }
}