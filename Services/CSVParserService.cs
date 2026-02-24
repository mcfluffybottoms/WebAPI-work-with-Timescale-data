using System.Globalization;

namespace TimescaleApp_.Services
{
    public class ParsedResult(List<Models.DataRecord>? records, string fileName, string message)
    {
        public List<Models.DataRecord>? Records = records;
        public string FileName { get; set; } = fileName;
        public string Message { get; set; } = message;
    }

    public interface ICSVParserService
    {
        Task<ParsedResult> ParseCSV(Stream fileStream, string fileName);
    }

    public class CSVParserService : ICSVParserService
    {
        private const int MinNumOfRows = 1;
        private const int MaxNumOfRows = 10000;
        private readonly TimeSpan MinExecutionTime = TimeSpan.FromSeconds(0);
        private const int MinValue = 0;
        private readonly DateTime MinDate = new(2000, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        public async Task<ParsedResult> ParseCSV(Stream fileStream, string fileName)
        {
            var records = new List<Models.DataRecord>();
            try
            {
                // read CSV
                StreamReader reader = new StreamReader(fileStream);
                string? line;
                while ((line = reader.ReadLine()) != null)
                {
                    var row = line.Split(';');

                    // ---- wrong number of fields ---- //
                    if (row.Length != 3)
                    {
                        return new ParsedResult(
                            null,
                            fileName,
                            "Wrong number of Fields. Got " + row.Length + ". Expected 3."
                        );
                    }

                    // ---- check for wrong types ---- //
                    if (
                        !DateTime.TryParseExact(
                            row[0],
                            "yyyy-MM-dd'T'HH-mm-ss.ffff'Z'",
                            CultureInfo.InvariantCulture,
                            DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal,
                            out DateTime time
                        )
                    )
                    {
                        return new ParsedResult(
                            null,
                            fileName,
                            "Wrong date-time format - should be " + "yyyy-MM-ddTHH-mm-ss.ffffZ."
                        );
                    }
                    if (
                        !double.TryParse(
                            row[1],
                            NumberStyles.Any,
                            CultureInfo.InvariantCulture,
                            out double executionTimeSeconds
                        )
                    )
                    {
                        return new ParsedResult(
                            null,
                            fileName,
                            "Execution time should be a number."
                        );
                    }
                    TimeSpan executionTime = TimeSpan.FromSeconds(executionTimeSeconds);

                    if (
                        !double.TryParse(
                            row[2],
                            NumberStyles.Any,
                            CultureInfo.InvariantCulture,
                            out double value
                        )
                    )
                    {
                        return new ParsedResult(
                            null,
                            fileName,
                            "Valur should be a floating number."
                        );
                    }

                    // ---- validation ---- //
                    // time
                    DateTime currentTime = DateTime.Now;
                    if (time < MinDate)
                    {
                        return new ParsedResult(
                            null,
                            fileName,
                            "Time cannot be earlier than "
                                + MinDate.ToString("yyyy-MM-ddTHH-mm-ss.ffffZ")
                                + "."
                        );
                    }
                    if (time > DateTime.Now)
                    {
                        return new ParsedResult(
                            null,
                            fileName,
                            "Time cannot be later than the time now."
                        );
                    }

                    // execution time
                    if (executionTime < MinExecutionTime)
                    {
                        return new ParsedResult(
                            null,
                            fileName,
                            "Execution time cannot be less than " + MinExecutionTime + "."
                        );
                    }

                    // value
                    if (value < MinValue)
                    {
                        return new ParsedResult(
                            null,
                            fileName,
                            "Value cannot be less than " + MinValue + "."
                        );
                    }

                    // ---- added ---- //
                    Models.DataRecord record = new(fileName, time, executionTime, value);
                    records.Add(record);

                    if (records.Count > MaxNumOfRows)
                    {
                        return new ParsedResult(
                            null,
                            fileName,
                            "Number of rows cannot be more than  " + MaxNumOfRows + "."
                        );
                    }
                }
            }
            catch (Exception ex)
            {
                return new ParsedResult(null, fileName, ex.Message);
            }

            // number of rows
            if (records.Count < MinNumOfRows)
            {
                return new ParsedResult(
                    null,
                    fileName,
                    "Number of rows cannot be less than  " + MinNumOfRows + "."
                );
            }
            return new ParsedResult(records, fileName, "");
        }
    }
}
