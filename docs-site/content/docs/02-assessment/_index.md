---
title: 移行前の現状をどう見るか
linkTitle: 2. 移行前の現状把握
weight: 2
---

移行を始める前に、**現在のコードにどんなレガシー要素があるか**を種類別に観察します。この観察方法はアプリ種別（Web / Desktop / コンソール）が違っても再利用できます。

## 2.1 プロジェクト構造と依存関係

移行の入口として、まずプロジェクトの構造と依存関係を確認します。

### 確認ポイント

| 観察対象 | 確認すること | このリポジトリでの例 |
|:---|:---|:---|
| **プロジェクトファイル** | SDK-style か従来形式か | `LegacyReportApp.csproj` は `TargetFrameworkVersion v4.7.2` を持つ従来形式 |
| **パッケージ管理** | `packages.config` か `PackageReference` か | `packages.config` に 27 個のパッケージが列挙されている |
| **参照アセンブリ** | .NET Framework 固有アセンブリへの依存 | `System.Web`、`System.Web.Mvc` など Web 固有参照が多数 |
| **プロジェクト間依存** | ソリューション内の依存関係 | `LegacyReportApp.Tests` が `LegacyReportApp` を参照 |

### デモアプリでの観察

このリポジトリの `LegacyReportApp.csproj` を開くと、以下のような従来形式のプロジェクトファイルが確認できます。

```xml
<!-- 従来形式の .csproj（SDK-style ではない） -->
<Project ToolsVersion="15.0" ...>
  <PropertyGroup>
    <TargetFrameworkVersion>v4.7.2</TargetFrameworkVersion>
    ...
  </PropertyGroup>
  <!-- 多数の Reference 要素 -->
  <ItemGroup>
    <Reference Include="System.Web" />
    <Reference Include="System.Web.Mvc, Version=5.2.9.0, ..." />
    ...
  </ItemGroup>
</Project>
```

また、`packages.config` には MVC、OWIN、Entity Framework 6、log4net などが並んでいます。

```xml
<!-- packages.config の一部 -->
<packages>
  <package id="Microsoft.AspNet.Mvc" version="5.2.7" targetFramework="net472" />
  <package id="EntityFramework" version="6.4.4" targetFramework="net472" />
  <package id="log4net" version="2.0.12" targetFramework="net472" />
  <package id="Microsoft.Owin" version="4.2.2" targetFramework="net472" />
  ...
</packages>
```

> [!NOTE]
> `packages.config` を使ったパッケージ管理は Web アプリに限った話ではありません。WPF や WinForms のプロジェクトでも同様に `packages.config` から `PackageReference` への移行が必要になります。

## 2.2 設定・実行環境・プラットフォーム依存

次に、設定ファイルと実行環境への依存を確認します。

### 確認ポイント

| 観察対象 | 確認すること |
|:---|:---|
| **設定ファイル** | `Web.config` / `App.config` に何が集中しているか |
| **接続文字列** | ハードコードされていないか、環境ごとの切り替え方法は |
| **プラットフォーム依存** | Windows 固有 API やレジストリアクセスはあるか |
| **ランタイム依存** | `HttpContext.Current`、`ConfigurationManager` などのアンビエント依存はあるか |

### デモアプリでの観察

`Web.config` には以下のような設定が集中しています。

- **接続文字列** (`connectionStrings`) — データベースへの接続情報
- **アプリケーション設定** (`appSettings`) — アプリ固有のキー・バリュー
- **セッション管理** (`sessionState mode="InProc"`) — インプロセスセッション
- **ログ設定** (`log4net`) — ログフレームワークの設定
- **Entity Framework 設定** — ORM の設定

`AppHelper.cs` と `ServiceLocator.cs` では、`HttpContext.Current`、`ConfigurationManager`、`Session` に静的にアクセスしています。これらは **アンビエント依存**（実行コンテキストへの暗黙的な依存）の典型例です。

```csharp
// アンビエント依存の例（AppHelper.cs）
public static string GetCurrentUserName()
{
    return HttpContext.Current?.User?.Identity?.Name ?? "Anonymous";
}

public static string GetAppSetting(string key)
{
    return ConfigurationManager.AppSettings[key];
}
```

> [!IMPORTANT]
> アンビエント依存は Web アプリ特有の問題ではありません。Desktop アプリでも `ConfigurationManager` への静的アクセスや、UI スレッドコンテキストへの暗黙的な依存が見られることがあります。移行時には、これらを **DI（Dependency Injection）や明示的な引数渡し** に置き換えることが推奨されます。

## 2.3 テストと検証ポイント

移行後の「完成条件」を早い段階で意識するために、テストの現状を確認します。

### 確認ポイント

- テストプロジェクトは存在するか
- テストフレームワークは何を使っているか
- テスト内で .NET Framework 固有の API に依存していないか
- テストカバレッジは移行後の回帰確認に十分か

### デモアプリでの観察

`LegacyReportApp.Tests` プロジェクトでは、テストコード内で `HttpContext.Current` を手動設定しています。

```csharp
// テストでの HttpContext.Current 依存（移行時に問題になる）
HttpContext.Current = new HttpContext(
    new HttpRequest("", "http://localhost", ""),
    new HttpResponse(new StringWriter())
);
```

このようなテストは、移行後の ASP.NET Core 環境では `HttpContext.Current` が存在しないためそのまま動作しません。

> [!NOTE]
> テスト基盤の更新は移行作業の一部です。テストが .NET Framework 固有の API に依存している場合、アプリコードと同時にテストコードも更新する必要があります。
