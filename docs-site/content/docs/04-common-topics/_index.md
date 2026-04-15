---
title: すべての .NET Framework アプリに共通する移行論点
linkTitle: 4. 共通移行論点
weight: 4
---

この章は、ワークショップの **中心** となるパートです。ここで扱う論点は、ASP.NET MVC に限らず、**WPF・WinForms・コンソールアプリ・クラスライブラリなど、すべての .NET Framework アプリの移行で考慮すべき共通事項**です。

Desktop アプリの開発者も、この章の内容をそのまま自身のプロジェクトに適用できます。

## 4.1 SDK-style とパッケージ管理

### SDK-style プロジェクトへの移行

.NET Framework のプロジェクトは、多くの場合 **従来形式の `.csproj`** を使用しています。.NET への移行では、これを **SDK-style の `.csproj`** に変換する必要があります。

| 項目 | 従来形式 | SDK-style |
|:---|:---|:---|
| **ファイル列挙** | すべてのソースファイルを明示的に列挙 | ワイルドカードで自動包含（`<Compile>` 不要） |
| **ターゲット指定** | `<TargetFrameworkVersion>v4.7.2</TargetFrameworkVersion>` | `<TargetFramework>net8.0</TargetFramework>` |
| **パッケージ参照** | `packages.config` + `<Reference>` | `<PackageReference>` で統合 |
| **プロジェクトサイズ** | 数百行になることも | 数十行程度にスリム化 |

> [!NOTE]
> SDK-style への変換は、GitHub Copilot modernization の Execution フェーズで自動的に行われることが多いですが、変換結果を理解しておくことで、手動での調整が必要な場合にも対応できます。

### packages.config から PackageReference への移行

`packages.config` は .NET Framework 時代のパッケージ管理方式です。.NET では `PackageReference` が標準です。

**移行時のポイント:**

1. `packages.config` に列挙されたパッケージを `<PackageReference>` に変換する
2. **不要なパッケージを整理する** — 移行先の .NET で不要になるパッケージ（例: `Microsoft.AspNet.Mvc` は ASP.NET Core に置換）を削除する
3. **パッケージバージョンの互換性を確認する** — 各パッケージが .NET 対応版を提供しているか確認する
4. `packages/` フォルダーへの直接参照を削除し、グローバルパッケージキャッシュを使う

> [!WARNING]
> パッケージの中には .NET への移行で **名前が変わる**もの、**別のパッケージに統合される**もの、**廃止される**ものがあります。`assessment.md` の依存関係セクションで事前に確認してください。

## 4.2 設定・互換性・プラットフォーム依存

### 設定方式の変化

.NET Framework では `App.config` や `Web.config` に設定を集中させるのが一般的でした。.NET では、より柔軟な設定方式が用意されています。

| .NET Framework | .NET |
|:---|:---|
| `Web.config` / `App.config` | `appsettings.json` + 環境別ファイル |
| `ConfigurationManager.AppSettings` | `IConfiguration` / `IOptions<T>` |
| `connectionStrings` セクション | `IConfiguration.GetConnectionString()` |
| XML ベース | JSON ベース（環境変数、コマンドライン引数も統合） |

> [!NOTE]
> 移行の初期段階では、`System.Configuration.ConfigurationManager` NuGet パッケージを使って既存コードをそのまま動かし、後から段階的に `appsettings.json` へ移行する方法もあります。

### Windows Compatibility Pack

.NET Framework 専用だった API の一部は、**Windows Compatibility Pack** (`Microsoft.Windows.Compatibility`) を通じて .NET でも利用できます。

- `System.Drawing`（一部）
- `System.IO.Ports`
- `System.ServiceModel`（WCF クライアント）
- Windows レジストリアクセス
- Windows イベントログ

ただし、これはあくまで **互換性のための橋渡し** です。長期的にはプラットフォーム非依存の代替手段に移行することが推奨されます。

### 未サポート技術の確認

以下の技術は .NET ではサポートされていないか、大幅な変更が必要です。

| 技術 | .NET での状況 |
|:---|:---|
| **WCF サーバー** | サポート外。gRPC や REST API への移行が必要 |
| **AppDomain** | 制限付き。プロセス分離やプラグインアーキテクチャの見直しが必要 |
| **Remoting** | サポート外。代替の通信方式への移行が必要 |
| **Code Access Security (CAS)** | サポート外。OS レベルのセキュリティに移行 |
| **Security Transparency** | サポート外 |

## 4.3 テスト・回帰確認・段階的近代化

### テスト更新の必要性

テストプロジェクトも移行対象です。ビルドが通るだけでは移行は完了しません。

**テスト移行のチェックリスト:**

- [ ] テストプロジェクトの `.csproj` を SDK-style に変換する
- [ ] テストフレームワーク（MSTest / NUnit / xUnit）のバージョンを .NET 対応版に更新する
- [ ] .NET Framework 固有の API（`HttpContext.Current` 等）への依存をテストコードから除去する
- [ ] テストランナーの設定を更新する
- [ ] すべてのテストが通ることを確認する

### 回帰確認の観点

| 観点 | 確認方法 |
|:---|:---|
| **ビルド成功** | `dotnet build` がエラーなく完了するか |
| **テスト成功** | `dotnet test` ですべてのテストが通るか |
| **主要ユースケース** | アプリの主要な機能が期待通りに動作するか |
| **設定の引き継ぎ** | 接続文字列やアプリ設定が正しく読み込まれるか |
| **パフォーマンス** | 明らかな性能劣化がないか |

### 段階的近代化の考え方

移行（ビルドが通る状態にすること）と近代化（新しい流儀に寄せること）は **分けて考える** のが安全です。

```
Step 1: ビルドを通す（移行）
  ↓
Step 2: テストを通す
  ↓
Step 3: 動作確認
  ↓
Step 4: 不要な互換パッケージを削除（近代化）
  ↓
Step 5: 設定方式を更新（近代化）
  ↓
Step 6: より新しいライブラリに置換（近代化）
```

> [!IMPORTANT]
> **Step 1〜3 を完了させてから Step 4〜6 に進む**ことが推奨されます。移行と近代化を同時に進めると、問題発生時に「移行の問題か、近代化の問題か」の切り分けが困難になります。
