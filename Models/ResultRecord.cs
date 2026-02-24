using System.ComponentModel.DataAnnotations;

namespace TimescaleApp_.Models
{
    public class ResultRecord(
        string fileName,
        TimeSpan deltaTime,
        DateTime startTime,
        double avgValue,
        TimeSpan avgExecutionTime,
        double medianValue,
        double minValue,
        double maxValue
    )
    {
        [Key]
        public int Id { get; set; }
        public string FileName { get; set; } = fileName;
        public TimeSpan DeltaTime { get; set; } = deltaTime;
        public DateTime StartTime { get; set; } = startTime;
        public TimeSpan AvgExecutionTime { get; set; } = avgExecutionTime;
        public double AvgValue { get; set; } = avgValue;
        public double MedianValue { get; set; } = medianValue;
        public double MinValue { get; set; } = minValue;
        public double MaxValue { get; set; } = maxValue;
    }
}
