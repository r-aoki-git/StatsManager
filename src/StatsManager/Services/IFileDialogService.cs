using Microsoft.Win32;

namespace StatsManager.Services;

public interface IFileDialogService
{
    string? ShowOpenCsvDialog(string? initialDirectory = null);

    string? ShowSaveCsvDialog(string? defaultFileName = null, string? initialDirectory = null);
}

public class WpfFileDialogService : IFileDialogService
{
    private const string CsvFilter = "CSVファイル (*.csv)|*.csv|すべてのファイル (*.*)|*.*";

    public string? ShowOpenCsvDialog(string? initialDirectory = null)
    {
        var dialog = new OpenFileDialog
        {
            Title = "統計CSVファイルを開く",
            Filter = CsvFilter,
            CheckFileExists = true
        };

        if (!string.IsNullOrWhiteSpace(initialDirectory) && System.IO.Directory.Exists(initialDirectory))
        {
            dialog.InitialDirectory = initialDirectory;
        }

        return dialog.ShowDialog() == true ? dialog.FileName : null;
    }

    public string? ShowSaveCsvDialog(string? defaultFileName = null, string? initialDirectory = null)
    {
        var dialog = new SaveFileDialog
        {
            Title = "CSVファイルとして保存",
            Filter = CsvFilter,
            FileName = defaultFileName ?? "export.csv",
            DefaultExt = ".csv"
        };

        if (!string.IsNullOrWhiteSpace(initialDirectory) && System.IO.Directory.Exists(initialDirectory))
        {
            dialog.InitialDirectory = initialDirectory;
        }

        return dialog.ShowDialog() == true ? dialog.FileName : null;
    }
}
