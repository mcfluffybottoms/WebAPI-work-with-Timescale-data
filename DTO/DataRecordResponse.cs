namespace TimescaleApp_.DTO
{
    public class DataRecordResponse
    {
        public int Id { get; set; }
        public required string FileName { get; set; }
        public DateTime Time { get; set; }
        public TimeSpan ExecutionTime { get; set; }
        public double Value { get; set; }
    }
}
