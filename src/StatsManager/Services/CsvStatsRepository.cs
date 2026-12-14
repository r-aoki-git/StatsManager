using System.Globalization;
using System.IO;
using System.Text;
using StatsManager.Models;

namespace StatsManager.Services;

/// <summary>
/// 統計ダッシュボード形式（一括ダウンロード）のCSVを読み書きするリポジトリ。
/// </summary>
public class CsvStatsRepository : IStatsRepository
{
    private const string HeaderLine = "\"時点\",\"地域コード\",\"地域\",\"有効求人倍率【倍】\",\"注記\"";

    public IList<JobRatioRecord> Load(string filePath)
    {
        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException($"CSVファイルが見つかりません: {filePath}", filePath);
        }

        var records = new List<JobRatioRecord>();
        var lines = File.ReadAllLines(filePath, Encoding.UTF8);

        for (var i = 1; i < lines.Length; i++)
        {
            var line = lines[i];
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            var columns = line.Split(',');
            if (columns.Length < 4)
            {
                continue;
            }

            var period = Unquote(columns[0]);
            var areaCode = Unquote(columns[1]);
            var areaName = Unquote(columns[2]);
            var ratioText = Unquote(columns[3]);
            var note = columns.Length >= 5 ? Unquote(columns[4]) : string.Empty;

            decimal.TryParse(ratioText, NumberStyles.Number, CultureInfo.InvariantCulture, out var ratio);

            records.Add(new JobRatioRecord
            {
                Period = period,
                AreaCode = areaCode,
                AreaName = areaName,
                JobOfferRatio = ratio,
                Note = note
            });
        }

        return records;
    }

    public void Save(string filePath, IEnumerable<JobRatioRecord> records)
    {
        var directory = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
        }

        var lines = new List<string> { HeaderLine };
        foreach (var record in records)
        {
            var ratioText = record.JobOfferRatio.ToString("0.00", CultureInfo.InvariantCulture);
            lines.Add(
                $"\"{record.Period}\",\"{record.AreaCode}\",\"{record.AreaName}\",\"{ratioText}\",\"{record.Note}\"");
        }

        var utf8WithBom = new UTF8Encoding(encoderShouldEmitUTF8Identifier: true);
        File.WriteAllLines(filePath, lines, utf8WithBom);
    }

    private static string Unquote(string value)
    {
        return value.Trim().Trim('"');
    }
}
