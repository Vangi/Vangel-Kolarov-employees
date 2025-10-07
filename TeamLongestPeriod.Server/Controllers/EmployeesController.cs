using Microsoft.AspNetCore.Mvc;
using TeamLongestPeriod.Server.Domain;
using TeamLongestPeriod.Server.Services;

namespace TeamLongestPeriod.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesController(ICsvWorkRecordParser parser, IEmployeePairService pairService) : ControllerBase
    {
        [HttpPost("upload")]
        [RequestSizeLimit(10_000_000)] // 10 MB
        public async Task<ActionResult<UploadResponse>> Upload([FromForm] IFormFile file, CancellationToken ct)
        {
            if (file is null || file.Length == 0)
                return BadRequest("No file uploaded.");

            using var stream = file.OpenReadStream();
            var records = await parser.ParseAsync(stream, ct);

            var top = pairService.FindTopPair(records);
            if (top is null)
            {
                return Ok(new UploadResponse
                {
                    TopPair = null,
                    AllCommonProjectsOfTopPair = []
                });
            }

            top.Projects = pairService.GetCommonProjectsForPair(records, top.EmpId1, top.EmpId2);

            var response = new UploadResponse
            {
                TopPair = top,
                AllCommonProjectsOfTopPair = top.Projects
            };

            return Ok(response);
        }
    }
}
