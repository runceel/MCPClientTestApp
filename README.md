# MCPClientTestApp

このリポジトリは、Model Context Protocol (MCP) クライアントの実装例を含む .NET 9 プロジェクトです。Microsoft Learn ドキュメント検索機能と Azure OpenAI を統合したチャットアプリケーションやコンソールアプリケーションが含まれています。

## プロジェクト一覧

### 1. MCPClientTestApp
- **種類**: コンソールアプリケーション
- **フレームワーク**: .NET 9
- **説明**: MCP クライアントの基本的な使用例を示すコンソールアプリケーション。Microsoft Learn ドキュメント検索ツールを使用してドキュメントを検索し、結果を表示します。
- **主な機能**:
  - MCP クライアントの初期化
  - 利用可能なツールの一覧表示
  - Microsoft Docs 検索機能のデモ

### 2. McpClientWithChatClient
- **種類**: コンソールアプリケーション
- **フレームワーク**: .NET 9
- **説明**: MCP クライアントと Azure OpenAI Chat Client を統合したコンソールアプリケーション。Azure OpenAI を使用してチャット機能を提供し、MCP ツールを活用してドキュメント検索を行います。
- **主な機能**:
  - Azure OpenAI との統合
  - MCP ツールを使った関数呼び出し
  - チャット形式での質問応答

### 3. MCPClientTestApp.Web
- **種類**: Blazor Server アプリケーション
- **フレームワーク**: .NET 9
- **説明**: MCP クライアントを使用した Web ベースのチャットアプリケーション。ユーザーが Microsoft テクノロジーについて質問し、リアルタイムでドキュメント検索結果に基づいた回答を得ることができます。
- **主な機能**:
  - インタラクティブなチャット UI
  - リアルタイムストリーミング応答
  - Microsoft Learn ドキュメント検索統合
  - レスポンシブデザイン

## セットアップ

### 前提条件
- Visual Studio 2022 (17.8 以降)
- .NET 9 SDK
- Azure OpenAI サービスへのアクセス（McpClientWithChatClient および MCPClientTestApp.Web で必要）

### 1. リポジトリのクローンとソリューションを開く
```bash
git clone <repository-url>
```
Visual Studio 2022 で `MCPClientTestApp.sln` ファイルを開いてください。

### 2. ユーザーシークレットの設定

#### McpClientWithChatClient プロジェクト
1. Visual Studio のソリューション エクスプローラーで `McpClientWithChatClient` プロジェクトを右クリック
2. **「ユーザー シークレットの管理」** を選択
3. 開かれた `secrets.json` ファイルに以下を追加：
```json
{
  "AzureOpenAI:Endpoint": "https://your-azure-openai-endpoint.openai.azure.com/",
  "AzureOpenAI:DeploymentName": "gpt-4.1"
}
```

#### MCPClientTestApp.Web プロジェクト
1. Visual Studio のソリューション エクスプローラーで `MCPClientTestApp.Web` プロジェクトを右クリック
2. **「ユーザー シークレットの管理」** を選択
3. 開かれた `secrets.json` ファイルに以下を追加：
```json
{
  "AzureOpenAI:Endpoint": "https://your-azure-openai-endpoint.openai.azure.com/"
}
```

**注意**: `https://your-azure-openai-endpoint.openai.azure.com/` を実際の Azure OpenAI エンドポイント URL に置き換えてください。

### 3. Azure 認証の設定
両プロジェクトは Azure CLI 認証を使用します。コマンドプロンプトまたは PowerShell で以下のコマンドを実行してログインしてください：
```bash
az login
```

### 4. プロジェクトの実行

#### Visual Studio での実行方法

##### MCPClientTestApp（基本的な MCP クライアント）
1. ソリューション エクスプローラーで `MCPClientTestApp` プロジェクトを右クリック
2. **「スタートアップ プロジェクトに設定」** を選択
3. `F5` キーを押すか、**「開始」** ボタンをクリックして実行

##### McpClientWithChatClient（MCP + Azure OpenAI コンソール）
1. ソリューション エクスプローラーで `McpClientWithChatClient` プロジェクトを右クリック
2. **「スタートアップ プロジェクトに設定」** を選択
3. `F5` キーを押すか、**「開始」** ボタンをクリックして実行

##### MCPClientTestApp.Web（Web チャットアプリケーション）
1. ソリューション エクスプローラーで `MCPClientTestApp.Web` プロジェクトを右クリック
2. **「スタートアップ プロジェクトに設定」** を選択
3. `F5` キーを押すか、**「開始」** ボタンをクリックして実行
4. ブラウザが自動的に開き、チャットアプリケーションが表示されます

#### コマンドラインでの実行方法（代替手段）

```bash
# MCPClientTestApp（基本的な MCP クライアント）
cd MCPClientTestApp
dotnet run

# McpClientWithChatClient（MCP + Azure OpenAI コンソール）
cd McpClientWithChatClient
dotnet run

# MCPClientTestApp.Web（Web チャットアプリケーション）
cd MCPClientTestApp.Web
dotnet run
```

## 技術スタック

### 共通
- **.NET 9**: 最新の .NET フレームワーク
- **ModelContextProtocol**: MCP クライアント実装
- **Microsoft.Extensions.AI**: AI サービス統合

### Web アプリケーション固有
- **Blazor Server**: インタラクティブな Web UI
- **Azure.AI.OpenAI**: Azure OpenAI サービス統合
- **Azure.Identity**: Azure 認証

## 主要機能

### Model Context Protocol (MCP) 統合
- Microsoft Learn ドキュメント検索サーバーへの接続
- SSE (Server-Sent Events) トランスポートの使用
- ツールの動的検出と実行

### Azure OpenAI 統合
- GPT-4.1 モデルの使用
- 関数呼び出し機能
- ストリーミング応答のサポート

### セキュリティ
- Azure CLI 認証による安全な認証
- ユーザーシークレットによる機密情報の管理

## トラブルシューティング

### 認証エラー
- Azure CLI でログインしていることを確認してください
- Azure OpenAI リソースへの適切なアクセス権限があることを確認してください

### 設定エラー
- ユーザーシークレットが正しく設定されていることを確認してください
- Azure OpenAI エンドポイント URL が正しいことを確認してください

### ネットワークエラー
- Microsoft Learn MCP サーバー (`https://learn.microsoft.com/api/mcp`) へのアクセスが可能であることを確認してください

### Visual Studio での問題
- .NET 9 SDK がインストールされていることを確認してください
- NuGet パッケージが正しく復元されていることを確認してください（ソリューションを右クリック → **「NuGet パッケージの復元」**）