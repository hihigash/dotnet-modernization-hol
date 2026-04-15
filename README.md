# LegacyReportApp — .NET Modernization ハンズオン

GitHub Copilot を活用して .NET Framework アプリを .NET へ移行するハンズオン教材です。  
ASP.NET MVC 5 で構築された帳票管理システム (見積書・請求書) を題材に、20 個のレガシーパターンを含むリアルな移行を体験します。

## 概要

| 項目 | 内容 |
|------|------|
| フレームワーク | ASP.NET MVC 5.2.7 / .NET Framework 4.7.2 |
| ORM | Entity Framework 6.4.4 (SQL Server LocalDB) |
| 認証 | ASP.NET Identity 2 + OWIN Cookie 認証 |
| フロントエンド | Bootstrap 3.4.1 / jQuery 3.3.1 / Razor |
| テスト | MSTest 2.2.10 / Moq 4.18.4 |
| ドキュメント | Hugo (Hextra テーマ) |

## 前提条件

- **Visual Studio 2022** (ASP.NET MVC ワークロード)
- **SQL Server LocalDB**
- **Hugo** v0.146.0 以降 (ドキュメントサイトを利用する場合)
- **GitHub Copilot** (ハンズオン実施時)

## セットアップ

```bash
# リポジトリのクローン
git clone <repository-url>

# NuGet パッケージの復元
nuget restore LegacyReportApp.sln

# Visual Studio でソリューションを開いてビルド・実行
# データベースは初回起動時に自動作成されます (LocalDB)
```

## テストの実行

Visual Studio のテストエクスプローラー、または CLI で実行します。

```bash
vstest.console.exe LegacyReportApp.Tests\bin\Debug\LegacyReportApp.Tests.dll
```

## プロジェクト構成

```
LegacyReportApp.sln
├── LegacyReportApp/           # メインの Web アプリケーション
│   ├── Controllers/           #   MVC コントローラー (6 ファイル)
│   ├── Models/                #   エンティティモデル (7 ファイル)
│   ├── Views/                 #   Razor ビュー
│   ├── ViewModels/            #   ビューモデル (6 ファイル)
│   ├── DAL/                   #   データアクセス層 — リポジトリパターン (8 ファイル)
│   ├── BLL/                   #   ビジネスロジック層 — サービス + インターフェース (8 ファイル)
│   ├── Helpers/               #   ユーティリティ・カスタム属性 (6 ファイル)
│   ├── Modules/               #   HTTP モジュール (RequestLoggingModule)
│   ├── App_Start/             #   MVC 構成 (Bundle / Filter / Identity / Route)
│   ├── App_Data/              #   LocalDB ファイル・ログ
│   └── Content / Scripts / fonts/  # 静的アセット
├── LegacyReportApp.Tests/     # 単体テストプロジェクト (MSTest + Moq)
│   ├── Controllers/           #   HomeControllerTest
│   ├── Helpers/               #   AdminAuthorizeAttributeTest, AppHelperTest
│   └── Views/                 #   RazorViewSafetyTest
└── docs-site/                 # ハンズオンドキュメント (Hugo)
    └── content/docs/
        ├── 01-purpose/        #   目的と概要
        ├── 02-assessment/     #   現状分析
        ├── 03-copilot-workflow/ # Assessment → Planning → Execution
        ├── 04-common-topics/  #   共通移行論点
        ├── 05-mvc-case-study/ #   ASP.NET MVC ケーススタディ
        └── 06-post-migration/ #   移行後の検証
```