---
title: GitHub Copilot による .NET Modernization ハンズオン
linkTitle: ハンズオン
cascade:
  type: docs
  params:
    reversePagination: false
---

このハンズオンは、ASP.NET MVC を題材にしつつ、**.NET Migration の共通原則**と **GitHub Copilot modernization の進め方**を学ぶものです。

ASP.NET MVC に限らず、WPF や WinForms などの Desktop アプリ開発者にとっても、移行の考え方・判断軸・共通論点を理解できる構成になっています。

## ハンズオンの構成

| 章 | タイトル | 内容 |
|:---:|:---|:---|
| 1 | [ハンズオンの目的と全体像](01-purpose/) | 移行理由と GitHub Copilot modernization の役割 |
| 2 | [移行前の現状をどう見るか](02-assessment/) | プロジェクト構造・依存関係・設定の棚卸し |
| 3 | [GitHub Copilot modernization のワークフロー](03-copilot-workflow/) | Assessment / Planning / Execution の進め方 |
| 4 | [すべての .NET Framework アプリに共通する移行論点](04-common-topics/) | SDK-style、パッケージ管理、互換性、テスト |
| 5 | [ASP.NET MVC ケーススタディ](05-mvc-case-study/) | Web 固有の置き換えとリポジトリの具体例 |
| 6 | [移行後の検証と次の Modernization](06-post-migration/) | 検証、依存整理、実案件への展開 |

## 対象者

- .NET Framework アプリケーションの移行を検討している開発者
- GitHub Copilot を使った移行ワークフローに関心がある方
- Desktop アプリ（WPF / WinForms）の移行にも応用できる知識を得たい方

## 前提条件

- .NET Framework / C# の基本的な開発経験
- Visual Studio または Visual Studio Code の基本操作
- GitHub Copilot のライセンス（ハンズオン実施時）
