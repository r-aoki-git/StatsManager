# 群馬県 統計データ管理ツール (`StatsManager`)

C# / WPF / Prism.Unity を用いた、新人研修向けの改修演習用デスクトップアプリケーションです。  
統計ダッシュボード（e-Stat）から取得した群馬県の有効求人倍率データ（788件：1963年1月〜2026年10月の月次・年次・年度データ）を `DataGrid` で閲覧・検索・編集・CSV保存できます。

## 技術スタック

- **.NET 8** (`net8.0-windows`)
- **WPF**
- **Prism.Unity 8.1.97** (MIT License)
  - DIコンテナ (`Unity` / `IContainerRegistry`)
  - MVVM (`BindableBase`, `DelegateCommand`, `ViewModelLocator`)
  - リージョン遷移 (`IRegionManager`, `INavigationAware`)
  - モーダルダイアログ (`IDialogService`, `IDialogAware`)
  - Pub/Sub イベント連携 (`IEventAggregator`, `PubSubEvent<T>`)
- **xUnit + Moq**（単体テスト）

## プロジェクト構成

```text
StatsManager.sln
├── docs/
│   └── TRAINING_TASKS.md          # 改修課題一覧
├── src/StatsManager/
│   ├── Constants/                 # Region名・Dialog名の定数
│   ├── Data/                      # 初期読込用の群馬県統計CSV（788件）
│   ├── Events/                    # Prism EventAggregator 用イベント定義
│   ├── Models/                    # データモデル (JobRatioRecord, PeriodType)
│   ├── Services/                  # CSVリポジトリ・ファイルダイアログサービス
│   ├── ViewModels/                # MainWindow / StatsList / EditRecordDialog ViewModel
│   ├── Views/                     # XAMLビュー
│   ├── App.xaml / App.xaml.cs     # PrismApplication・DI登録
└── tests/StatsManager.Tests/ # ViewModel / Repository の単体テスト
```

## 起動方法

### Visual Studio で開く場合
1. `StatsManager.sln` を開く
2. スタートアッププロジェクトに `StatsManager` が設定されていることを確認し、F5 で実行

### CLI で実行・テストする場合
```powershell
dotnet build StatsManager.sln
dotnet test StatsManager.sln
dotnet run --project src/StatsManager/StatsManager.csproj
```

## 研修課題ドキュメント

- 改修課題書: [docs/TRAINING_TASKS.md](docs/TRAINING_TASKS.md)
