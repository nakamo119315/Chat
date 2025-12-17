# Chat Application

リアルタイムチャットアプリケーション - .NET 10 + React + SignalR

## 技術スタック

### バックエンド
- **.NET 10** (ASP.NET Core)
- **SignalR** - リアルタイム通信
- **Entity Framework Core** - ORM
- **PostgreSQL** - データベース
- **ASP.NET Core Identity** - ユーザー管理
- **JWT** - 認証トークン
- **MediatR** - CQRS パターン
- **FluentValidation** - バリデーション

### フロントエンド
- **React 19** + **TypeScript**
- **Vite** - ビルドツール
- **Tailwind CSS** - スタイリング
- **@microsoft/signalr** - SignalR クライアント
- **React Router** - ルーティング
- **Axios** - HTTP クライアント

### アーキテクチャ
- **Clean Architecture** + **DDD (ドメイン駆動設計)**

```
src/
├── Chat.Domain/          # ドメイン層 (エンティティ、値オブジェクト)
├── Chat.Application/     # アプリケーション層 (ユースケース、CQRS)
├── Chat.Infrastructure/  # インフラ層 (リポジトリ、SignalR)
└── Chat.WebApi/          # プレゼンテーション層 (API コントローラー)

client/                   # React フロントエンド
```

## 機能

### 実装済み
- ユーザー登録・ログイン (JWT認証)
- チャットルーム作成 (オープン/プライベート)
- ルーム一覧表示・参加・退出
- リアルタイムメッセージ送受信 (SignalR)
- メッセージ履歴表示

### 未実装
- 招待機能 (URL招待、ユーザー指定招待)
- プロフィール編集
- メッセージ編集・削除
- ファイル添付
- タイピングインジケーター表示

## セットアップ

### 必要条件
- .NET 10 SDK
- Node.js 18+
- PostgreSQL

### データベース設定

`src/Chat.WebApi/appsettings.json` で接続文字列を設定:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=chatapp;Username=postgres;Password=yourpassword"
  }
}
```

### バックエンド起動

```bash
# マイグレーション実行
cd src/Chat.WebApi
dotnet ef database update

# 起動
dotnet run
```

API: https://localhost:5001

### フロントエンド起動

```bash
cd client
npm install
npm run dev
```

アプリ: http://localhost:5173

## テスト

```bash
# 全テスト実行
dotnet test

# 結果: 80 tests passed
# - Chat.Domain.Tests: 34
# - Chat.Application.Tests: 19
# - Chat.Infrastructure.Tests: 17
# - Chat.WebApi.Tests: 10
```

## API エンドポイント

### 認証
- `POST /api/auth/register` - ユーザー登録
- `POST /api/auth/login` - ログイン
- `POST /api/auth/logout` - ログアウト
- `POST /api/auth/refresh` - トークンリフレッシュ

### ルーム
- `GET /api/rooms/my` - 参加中のルーム一覧
- `GET /api/rooms/open` - オープンルーム一覧
- `GET /api/rooms/{id}` - ルーム詳細
- `POST /api/rooms` - ルーム作成
- `POST /api/rooms/{id}/join` - ルーム参加
- `POST /api/rooms/{id}/leave` - ルーム退出

### メッセージ
- `GET /api/messages/{roomId}` - メッセージ一覧
- `POST /api/messages` - メッセージ送信
- `PUT /api/messages/{id}` - メッセージ編集
- `DELETE /api/messages/{id}` - メッセージ削除

### SignalR Hub
- `/hubs/chat` - チャットハブ
  - `JoinRoom(roomId)` - ルーム参加
  - `LeaveRoom(roomId)` - ルーム退出
  - `SendTyping(roomId)` - タイピング通知

## ライセンス

MIT
