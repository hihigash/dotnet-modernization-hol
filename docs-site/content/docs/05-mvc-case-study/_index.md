---
title: ASP.NET MVC をケーススタディに app-model 固有差分を学ぶ
linkTitle: 5. MVC ケーススタディ
weight: 5
---

この章では、**ASP.NET MVC を具体例として**、アプリモデル固有の移行ポイントを確認します。

前章で学んだ共通移行論点（プロジェクト形式、依存関係、設定、テスト）は、ここでも同様に適用されます。この章で扱うのは、それに **加えて** Web アプリ特有で対処が必要な差分です。

> [!NOTE]
> Desktop アプリ（WPF / WinForms）を開発されている方は、ここでの「Web 固有の差分」を「自身のアプリモデルにも固有差分があるはず」という視点で読み替えてください。例えば WPF では `App.xaml` の起動処理、WinForms では `Program.cs` と `Form` のライフサイクルに固有の移行ポイントがあります。

## 5.1 ASP.NET MVC で置き換わる要素

ASP.NET MVC（System.Web ベース）から ASP.NET Core への移行では、**アプリモデル自体が置き換わり**ます。単なる API の差し替えではなく、アーキテクチャの変化を伴います。

### 主要な変更点

| 要素 | ASP.NET MVC (.NET Framework) | ASP.NET Core (.NET) |
|:---|:---|:---|
| **エントリーポイント** | `Global.asax` + `Application_Start` | `Program.cs` + `WebApplicationBuilder` |
| **ルーティング設定** | `App_Start/RouteConfig.cs` | `Program.cs` 内の Minimal API またはコントローラー属性 |
| **DI コンテナ** | 外部ライブラリ（Unity、Autofac 等）または手動 | 組み込み DI コンテナ |
| **設定** | `Web.config` (`appSettings`, `connectionStrings`) | `appsettings.json` + `IConfiguration` |
| **ミドルウェア** | `IHttpModule` / `IHttpHandler` | ミドルウェアパイプライン (`app.Use...`) |
| **認証・認可** | OWIN / `FormsAuthentication` | ASP.NET Core Identity / Cookie / JWT |
| **セッション** | `Session` (InProc / StateServer / SQL) | 分散キャッシュベースのセッション |
| **静的ファイル** | IIS が直接提供 | `UseStaticFiles()` ミドルウェア |
| **Razor** | `System.Web.Mvc.WebViewPage` | `Microsoft.AspNetCore.Mvc.Razor` |

### アーキテクチャの変化

```
【ASP.NET MVC (.NET Framework)】
IIS → System.Web パイプライン → HttpModule → MvcHandler → Controller → View

【ASP.NET Core (.NET)】
Kestrel → ミドルウェアパイプライン → ルーティング → Controller/Endpoint → View
```

ASP.NET Core では、`System.Web` への依存がなくなり、**Kestrel** をベースとしたアーキテクチャに変わります。IIS はリバースプロキシとして引き続き利用できますが、アプリ自体は Kestrel 上で動作します。

## 5.2 このリポジトリで観察するファイル

このリポジトリの `LegacyReportApp` には、以下のファイルに移行時の変更ポイントが集中しています。

### ファイルごとの移行ポイント

#### Global.asax.cs

```csharp
public class MvcApplication : System.Web.HttpApplication
{
    protected void Application_Start() { /* ルーティング、フィルター等の初期化 */ }
    protected void Application_Error() { /* グローバルエラーハンドリング */ }
    protected void Application_BeginRequest() { /* リクエスト前処理 */ }
    protected void Application_EndRequest() { /* リクエスト後処理 */ }
    protected void Session_Start() { /* セッション初期化 */ }
}
```

→ ASP.NET Core では `Program.cs` の `WebApplicationBuilder` と ミドルウェア構成に置き換わります。

#### ServiceLocator.cs

```csharp
// Service Locator アンチパターン
public static class ServiceLocator
{
    public static T GetService<T>() where T : class
    {
        // HttpContext.Current に依存した実装
    }
}
```

→ ASP.NET Core の組み込み DI コンテナに移行し、`HttpContext.Current` 依存を除去します。

#### AppHelper.cs

`HttpContext.Current`、`ConfigurationManager`、`Session` への静的アクセスが集中しています。

→ `IHttpContextAccessor`、`IConfiguration`、分散キャッシュ等に置き換え、DI で注入します。

#### Web.config

接続文字列、`appSettings`、`sessionState`、`log4net` 設定、Entity Framework 設定が集中しています。

→ `appsettings.json` + 環境別ファイル + `IOptions<T>` パターンに移行します。

## 5.3 Desktop アプリに読み替えると何が学べるか

この章で見た ASP.NET MVC 固有の差分は、Desktop アプリの移行でも **構造的に同じパターン** が現れます。

| 共通する移行パターン | ASP.NET MVC での例 | Desktop アプリでの対応例 |
|:---|:---|:---|
| **エントリーポイントの変化** | `Global.asax` → `Program.cs` | `App.xaml.cs` の起動処理変更 (WPF) / `Program.cs` の変更 (WinForms) |
| **設定方式の変化** | `Web.config` → `appsettings.json` | `App.config` → `appsettings.json` |
| **DI の導入** | 手動 / Service Locator → 組み込み DI | `Microsoft.Extensions.DependencyInjection` の導入 |
| **プラットフォーム依存の分離** | `System.Web` 依存の除去 | Windows 固有 API の分離・条件付きコンパイル |
| **ミドルウェア / パイプライン** | `IHttpModule` → ミドルウェア | メッセージフィルター / ビヘイビアの見直し |

> [!IMPORTANT]
> **アプリモデル固有の差分は違っても、「プロジェクト形式・依存関係・設定・テスト・近代化」の流れは同じ** です。この共通構造を理解しておくことで、初めてのアプリ種別でも移行計画を立てやすくなります。
