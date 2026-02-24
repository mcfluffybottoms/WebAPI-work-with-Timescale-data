using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TimescaleApp_.Data;
using TimescaleApp_.DTO;

namespace TimescaleApp_.Services
{
    public interface IDataService
    {
        public Task<CsvParseResponse> LoadCsv(Stream fileStream, string fileName);
        public Task<List<ResultRecordResponse>> GetResultsByFilter(ResultFilterResponse filter);
        public Task<List<DataRecordResponse>> GetLastTenValues(string fileName);
    }

    public class DataService : IDataService
    {
        private readonly ApplicationContext _context;
        private readonly ICSVParserService _csvParser;
        private readonly ICalculatedResultService _resultCalculator;
        private readonly ILogger<DataService> _loggerFactory;

        public DataService(
            ApplicationContext context,
            ICSVParserService csvParser,
            ICalculatedResultService resultCalculator,
            ILogger<DataService> loggerFactory
        )
        {
            _context = context;
            _csvParser = csvParser;
            _resultCalculator = resultCalculator;
            _loggerFactory = loggerFactory;
        }

        public async Task<CsvParseResponse> LoadCsv(Stream fileStream, string fileName)
        {
            _loggerFactory.LogDebug("DEBUG: {Message}", "Loading info from CSV file " + fileName);
            using var transaction = await _context.Database.BeginTransactionAsync();

            var parsedResult = await _csvParser.ParseCSV(fileStream, fileName);

            // parse failed
            if (parsedResult.Records == null)
            {
                _loggerFactory.LogError(
                    "ERROR: {Message}",
                    "Failed CSV Parse. Message: " + parsedResult.Message
                );
                return new(false, fileName, parsedResult.Message, 0);
            }

            // clear existing records
            var existingRecords = _context.DataRecords.Where(d => d.FileName == fileName);
            if (existingRecords.Any())
            {
                _loggerFactory.LogDebug(
                    "DEBUG: {Message}",
                    "File name " + fileName + " was already put in. Rewriting data."
                );
                _context.DataRecords.RemoveRange(existingRecords);

                var existingResult = await _context.ResultRecords.FirstOrDefaultAsync(d =>
                    d.FileName == fileName
                );
                if (existingResult != null)
                    _context.ResultRecords.Remove(existingResult);
                else
                    _loggerFactory.LogWarning(
                        "WARNING: {Message}",
                        "File exists in Values table, but not in Results."
                    );

                await _context.SaveChangesAsync();
            }

            // add new data to Values table
            await _context.DataRecords.AddRangeAsync(parsedResult.Records);
            await _context.SaveChangesAsync();

            // add new data to Results table
            var resultRecords = await _resultCalculator.CalculateResult(
                fileName,
                parsedResult.Records
            );
            await _context.ResultRecords.AddRangeAsync(resultRecords.Results);
            await _context.SaveChangesAsync();

            // commit transaction
            await transaction.CommitAsync();
            return new(true, fileName, parsedResult.Message, parsedResult.Records.Count);
        }

        public async Task<List<ResultRecordResponse>> GetResultsByFilter(
            ResultFilterResponse filter
        )
        {
            var query = _context.ResultRecords.AsNoTracking();

            // file name
            if (!string.IsNullOrWhiteSpace(filter.FileName))
            {
                query = query.Where(q => q.FileName == filter.FileName);
            }

            // start time
            if (filter.MinStartTime.HasValue)
            {
                query = query.Where(q => q.StartTime >= filter.MinStartTime);
            }
            if (filter.MaxStartTime.HasValue)
            {
                query = query.Where(q => q.StartTime <= filter.MaxStartTime);
            }

            // average value
            if (filter.MinAvgValue.HasValue)
            {
                query = query.Where(q => q.AvgValue >= filter.MinAvgValue);
            }
            if (filter.MaxAvgValue.HasValue)
            {
                query = query.Where(q => q.AvgValue <= filter.MaxAvgValue);
            }

            // execution time
            if (filter.MinAvgExecutionTime.HasValue)
            {
                query = query.Where(q =>
                    q.AvgExecutionTime >= TimeSpan.FromSeconds((double)filter.MinAvgExecutionTime)
                );
            }
            if (filter.MaxAvgExecutionTime.HasValue)
            {
                query = query.Where(q =>
                    q.AvgExecutionTime <= TimeSpan.FromSeconds((double)filter.MaxAvgExecutionTime)
                );
            }

            var results = await query
                .Select(q => new ResultRecordResponse
                {
                    Id = q.Id,
                    FileName = q.FileName,
                    DeltaTime = q.DeltaTime,
                    StartTime = q.StartTime,
                    AvgExecutionTime = q.AvgExecutionTime,
                    AvgValue = q.AvgValue,
                    MedianValue = q.MedianValue,
                    MinValue = q.MinValue,
                    MaxValue = q.MaxValue,
                })
                .ToListAsync();

            return results;
        }

        public async Task<List<DataRecordResponse>> GetLastTenValues(string fileName)
        {
            var query = _context.DataRecords.AsNoTracking();

            query = query
                .Where(q => q.FileName == fileName)
                .OrderByDescending(q => q.Time)
                .Take(10);

            var results = await query
                .Select(q => new DataRecordResponse
                {
                    Id = q.Id,
                    FileName = q.FileName,
                    Time = q.Time,
                    ExecutionTime = q.ExecutionTime,
                    Value = q.Value,
                })
                .ToListAsync();

            return results;
        }
    }
}
