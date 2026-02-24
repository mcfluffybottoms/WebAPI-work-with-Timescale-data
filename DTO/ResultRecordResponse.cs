namespace TimescaleApp_.DTO
{
    public class ResultRecordResponse
    {
        public int Id { get; set; }
        public required string FileName { get; set; }
        public TimeSpan DeltaTime { get; set; }
        public DateTime StartTime { get; set; }
        public TimeSpan AvgExecutionTime { get; set; }
        public double AvgValue { get; set; }
        public double MedianValue { get; set; }
        public double MinValue { get; set; }
        public double MaxValue { get; set; }
    }
}
