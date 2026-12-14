using StatsManager.Models;

namespace StatsManager.Services;

public interface IStatsRepository
{
    IList<JobRatioRecord> Load(string filePath);

    void Save(string filePath, IEnumerable<JobRatioRecord> records);
}
