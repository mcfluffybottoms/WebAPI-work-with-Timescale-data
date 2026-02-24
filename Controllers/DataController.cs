using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TimescaleApp_.Services;

namespace TimescaleApp_.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class DataController(IDataService dataService, ILogger<DataController> loggerFactory)
        : ControllerBase
    {
        private readonly IDataService _dataService = dataService;
        private readonly ILogger<DataController> _loggerFactory = loggerFactory;

        [HttpPost("upload")]
        [ProducesResponseType(typeof(DTO.CsvParseResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(DTO.CsvParseResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(
            typeof(DTO.CsvParseResponse),
            StatusCodes.Status500InternalServerError
        )]
        public async Task<IActionResult> LoadCsv(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest(
                    new DTO.CsvParseResponse(false, "", "File was not chosen or is empty.", 0)
                );
            }
            if (!file.FileName.EndsWith(".csv", StringComparison.OrdinalIgnoreCase))
            {
                return BadRequest(
                    new DTO.CsvParseResponse(false, file.FileName, "File must be csv format.", 0)
                );
            }

            try
            {
                using var stream = file.OpenReadStream();
                var parseResult = await _dataService.LoadCsv(stream, file.FileName);
                return parseResult.Success ? Ok(parseResult) : BadRequest(parseResult);
            }
            catch (DbUpdateException e)
            {
                _loggerFactory.LogError("Error while loading file contents: {Message}", e.Message);
                string message = e.InnerException != null ? e.InnerException.Message : e.Message;
                return StatusCode(
                    500,
                    new DTO.CsvParseResponse(false, "", "Internal server error: " + message, 0)
                );
            }
        }

        [HttpGet("results")]
        [ProducesResponseType(typeof(List<DTO.ResultRecordResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetResultsByFilter(
            [FromQuery] DTO.ResultFilterResponse filter
        )
        {
            var results = await _dataService.GetResultsByFilter(filter);
            return Ok(results);
        }

        [HttpGet("last-values")]
        [ProducesResponseType(typeof(List<DTO.DataRecordResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetLastTenValues([FromQuery] string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName))
            {
                return BadRequest("File name is empty.");
            }
            var results = await _dataService.GetLastTenValues(fileName);
            return Ok(results);
        }
    }
}
