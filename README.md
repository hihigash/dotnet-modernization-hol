# LegacyReportApp - .NET Migration Demo

## 概要

GitHub Copilot の **Upgrade Agent（modernize-dotnet）** を使用した .NET マイグレーション体験用のデモアプリケーションです。

.NET Framework 4.7.2 向けの **ASP.NET MVC 5** で構築されたレガシーな帳票管理システム（見積書・請求書）を提供します。このアプリケーションを Copilot Upgrade Agent で **.NET 8+** にアップグレードする練習ができます。

## 機能

| 機能 | 説明 |
|------|------|
| **ダッシュボード** | 帳票件数サマリー、最近の見積書・請求書一覧 |
| **顧客管理** | 顧客マスタの登録・編集・参照・一覧・検索 |
| **商品管理** | 商品マスタの登録・編集・参照・一覧・検索 |
| **見積書管理** | 見積書の作成・参照・一覧・検索・印刷プレビュー |
| **請求書管理** | 見積書→請求書変換・参照・一覧・検索・印刷プレビュー |
| **認証** | ログイン・ログアウト・ユーザー登録（ASP.NET Identity） |

## 技術スタック

| カテゴリ | 技術 | バージョン |
|---------|------|-----------|
| Framework | .NET Framework | 4.7.2 |
| Web Framework | ASP.NET MVC | 5.2.7 |
| ORM | Entity Framework | 6.4.4 |
| Database | SQL Server LocalDB | - |
| 認証 | ASP.NET Identity + OWIN | 2.2.3 |
| ログ | log4net | 2.0.12 |
| CSS | Bootstrap | 3.4.1 |
| JavaScript | jQuery | 3.3.1 |
| ページング | PagedList.Mvc | 4.5.0 |

## セットアップ

### 前提条件

- Visual Studio 2019 以上
- .NET Framework 4.7.2 Developer Pack
- SQL Server LocalDB

### 手順

1. ソリューションを Visual Studio で開く
2. NuGet パッケージの復元（自動）
3. F5 で実行（LocalDB にデータベースが自動作成されます）

### デモ用アカウント

| ユーザー | メールアドレス | パスワード |
|---------|---------------|-----------|
| 管理者 | admin@example.com | Admin@123 |
| 一般 | user@example.com | User@123 |

## アーキテクチャ

```
┌─────────────────────────────────────────────┐
│  Presentation Layer (ASP.NET MVC 5)         │
│  - Controllers, Razor Views, ViewModels     │
│  - jQuery + Bootstrap 3                     │
├─────────────────────────────────────────────┤
│  Business Logic Layer (BLL)                 │
│  - Service classes                          │
│  - Static Helpers (HttpContext.Current)      │
│  - ServiceLocator (Anti-pattern)            │
├─────────────────────────────────────────────┤
│  Data Access Layer (DAL)                    │
│  - Entity Framework 6 (Code First)          │
│  - Repository Pattern                       │
│  - SQL Server LocalDB                       │
└─────────────────────────────────────────────┘
```

## Upgrade Agent が変換するレガシーパターン

本アプリには以下の **20 のレガシーパターン** が意図的に含まれています：

| # | レガシーパターン | 移行先 |
|---|-----------------|--------|
| 1 | Non-SDK style .csproj | SDK-style .csproj |
| 2 | packages.config | PackageReference |
| 3 | Global.asax (Application_Start) | Program.cs / Startup.cs |
| 4 | Web.config (接続文字列・AppSettings) | appsettings.json |
| 5 | Web.config Transforms | 環境別設定 |
| 6 | RouteConfig.cs | Endpoint Routing |
| 7 | BundleConfig.cs | Modern bundling |
| 8 | FilterConfig.cs | Middleware / Filters |
| 9 | Entity Framework 6 | Entity Framework Core |
| 10 | System.Web 依存 | ASP.NET Core APIs |
| 11 | HttpContext.Current | IHttpContextAccessor (DI) |
| 12 | ConfigurationManager | IConfiguration (DI) |
| 13 | OWIN/Katana 認証 | ASP.NET Core Identity |
| 14 | FormsAuthentication (Web.config) | Cookie Authentication Middleware |
| 15 | InProc Session State | Modern Session/Cache |
| 16 | Custom HttpModule | Middleware |
| 17 | Service Locator Pattern | Built-in DI |
| 18 | Static Helper + HttpContext.Current | DI ベースのサービス |
| 19 | Razor @Html.* Helpers | Tag Helpers |
| 20 | log4net | Microsoft.Extensions.Logging |

## プロジェクト構成

```
LegacyReportApp/
├── App_Start/           # ルーティング、バンドル、フィルター設定
├── BLL/                 # ビジネスロジック層（サービス、ServiceLocator）
├── Controllers/         # MVC コントローラー
├── Content/             # CSS
├── DAL/                 # データアクセス層（DbContext、リポジトリ）
├── Helpers/             # 静的ヘルパー（HttpContext.Current 使用）
├── Models/              # Entity モデル
├── Modules/             # カスタム HttpModule
├── Properties/          # AssemblyInfo
├── Scripts/             # JavaScript
├── ViewModels/          # ビューモデル
├── Views/               # Razor ビュー
├── Global.asax          # アプリケーションエントリポイント
├── Startup.cs           # OWIN Startup
├── Web.config           # 設定ファイル
└── packages.config      # NuGet パッケージ一覧

LegacyReportApp.Tests/
└── Controllers/         # 単体テスト（MSTest）
```

## マイグレーション手順（参考）

1. GitHub Copilot の Upgrade Agent（modernize-dotnet）を起動
2. ターゲットフレームワーク（.NET 8 等）を指定
3. Upgrade Agent が上記レガシーパターンを自動検出・変換
4. 変換結果を確認し、必要に応じて手動調整
5. ビルド・テスト実行で動作確認

## ライセンス

デモ・教育目的専用
