namespace TimescaleApp_.DTO
{
    public class ResultFilterResponse
    {
        public string? FileName { get; set; }
        public DateTime? MinStartTime { get; set; }
        public DateTime? MaxStartTime { get; set; }
        public double? MinAvgValue { get; set; }
        public double? MaxAvgValue { get; set; }
        public double? MinAvgExecutionTime { get; set; }
        public double? MaxAvgExecutionTime { get; set; }
    }
}
