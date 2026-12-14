using Prism.Events;

namespace StatsManager.Events;

/// <summary>
/// ステータスバーへ通知メッセージを送るためのイベント。
/// </summary>
public class StatusMessageEvent : PubSubEvent<string>
{
}

public record FileStateInfo(string FilePath, int TotalCount, bool HasUnsavedChanges);

/// <summary>
/// 読み込み中ファイルおよび保存状態の変更を通知するイベント。
/// </summary>
public class FileStateChangedEvent : PubSubEvent<FileStateInfo>
{
}
