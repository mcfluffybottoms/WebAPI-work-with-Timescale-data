using System.ComponentModel.DataAnnotations;

namespace TimescaleApp_.Models
{
    public class DataRecord(string fileName, DateTime time, TimeSpan executionTime, double value)
    {
        [Key]
        public int Id { get; set; }
        public string FileName { get; set; } = fileName;
        public DateTime Time { get; set; } = time;
        public TimeSpan ExecutionTime { get; set; } = executionTime;
        public double Value { get; set; } = value;
    }
}
