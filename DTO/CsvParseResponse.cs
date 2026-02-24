namespace TimescaleApp_.DTO
{
    public class CsvParseResponse(
        bool success,
        string fileName,
        string message,
        int recordsProcessed
    )
    {
        public bool Success { get; set; } = success;
        public string FileName { get; set; } = fileName;
        public string Message { get; set; } = message;
        public int RecordsProcessed { get; set; } = recordsProcessed;
    }
}
