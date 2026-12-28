using Microsoft.AspNetCore.Mvc;

namespace MiniPKI.Api.Controllers;

/// <summary>
/// Provides runtime build information.
/// </summary>
[ApiController]
[Route("api/version")]
public class VersionController : ControllerBase
{
    private readonly IConfiguration _configuration;

    /// <summary>
    /// Initializes a new instance of the <see cref="VersionController"/> class.
    /// </summary>
    public VersionController(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    /// <summary>
    /// Returns the backend commit used to build the running application.
    /// </summary>
    [HttpGet]
    public ActionResult<VersionResponse> Get()
    {
        var commit = _configuration["BackendCommit"];
        return Ok(new VersionResponse(
            string.IsNullOrWhiteSpace(commit) ? "unknown" : commit));
    }
}

/// <summary>
/// Backend build information returned by the version endpoint.
/// </summary>
public sealed record VersionResponse(string BackendCommit);
