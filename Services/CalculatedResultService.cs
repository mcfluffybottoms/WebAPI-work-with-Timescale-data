using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace TimescaleApp_.Services
{
    public class CalculatedResult(Models.ResultRecord results)
    {
        public Models.ResultRecord Results = results;
    }

    public interface ICalculatedResultService
    {
        Task<CalculatedResult> CalculateResult(string fileName, List<Models.DataRecord> records);
    }

    public class CalculatedResultService : ICalculatedResultService
    {
        public async Task<CalculatedResult> CalculateResult(
            string fileName,
            List<Models.DataRecord> records
        )
        {
            TimeSpan deltaTime = records.Max(r => r.Time) - records.Min(r => r.Time);
            DateTime startTime = records.Min(r => r.Time);
            var avgExecutionTime = records
                .Select(r => r.ExecutionTime)
                .Average(r => r.TotalSeconds);
            var avgValue = records.Average(r => r.Value);
            var minValue = records.Min(r => r.Value);
            var maxValue = records.Max(r => r.Value);

            var size = records.Count;
            var sortedValues = records.Select(r => r.Value).OrderBy(v => v).ToList();
            double medianValue;
            if (sortedValues.Count == 1)
            {
                medianValue = sortedValues[0];
            }
            else
            {
                medianValue =
                    size % 2 == 0
                        ? (sortedValues[size / 2 - 1] + sortedValues[size / 2]) / 2.0
                        : sortedValues[size / 2 - 1];
                ;
            }
            Models.ResultRecord result = new(
                fileName,
                deltaTime,
                startTime,
                avgValue,
                TimeSpan.FromSeconds(avgExecutionTime),
                medianValue,
                minValue,
                maxValue
            );

            return new CalculatedResult(result);
        }
    }
}
