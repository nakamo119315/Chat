# チャットアプリケーション開発プロジェクト

## プロジェクト概要

ユーザー認証機能を持ち、プライベート/オープンの2種類のチャットルームでリアルタイムコミュニケーションを実現するWebアプリケーション

## 実装状況

### 完了
- [x] バックエンド プロジェクト構造 (Clean Architecture)
- [x] ドメイン層 (エンティティ、値オブジェクト、ドメインイベント)
- [x] アプリケーション層 (CQRS、MediatR、FluentValidation)
- [x] インフラストラクチャ層 (EF Core、リポジトリ、SignalR Hub)
- [x] Web API層 (コントローラー、JWT認証、例外ハンドリング)
- [x] ユニットテスト (Domain: 34, Application: 19)
- [x] 統合テスト (Infrastructure: 17, WebApi: 10)
- [x] Reactフロントエンド (認証、ルーム管理、チャット)

### 未実装
- [ ] 招待機能 (URL招待、ユーザー指定招待)
- [ ] プロフィール編集機能
- [ ] メッセージ編集・削除UI
- [ ] ファイル添付機能
- [ ] オンライン/オフライン表示
- [ ] タイピングインジケーター表示

## 技術スタック

- **フロントエンド**: React 19, TypeScript, Vite, Tailwind CSS
- **バックエンド**: .NET 10 (ASP.NET Core)
- **リアルタイム通信**: SignalR
- **認証**: ASP.NET Core Identity + JWT
- **データベース**: PostgreSQL (Entity Framework Core)
- **アーキテクチャ**: DDD + Clean Architecture

## プロジェクト構造

```
Chat/
├── src/
│   ├── Chat.Domain/          # ドメイン層
│   │   ├── Entities/         # User, ChatRoom, Message, Invitation, ChatRoomMember
│   │   ├── ValueObjects/     # Email, RoomType, InvitationType
│   │   ├── Events/           # ドメインイベント
│   │   └── Interfaces/       # リポジトリインターフェース
│   │
│   ├── Chat.Application/     # アプリケーション層
│   │   ├── Common/           # Behaviors, Interfaces, Mappings
│   │   ├── Users/            # Commands (Register, Login), Queries
│   │   ├── ChatRooms/        # Commands (Create, Join, Leave), Queries
│   │   ├── Messages/         # Commands (Send, Edit, Delete), Queries
│   │   └── Invitations/      # 招待関連 (未実装)
│   │
│   ├── Chat.Infrastructure/  # インフラストラクチャ層
│   │   ├── Persistence/      # DbContext, Repositories, Configurations
│   │   └── Services/         # ChatHub (SignalR)
│   │
│   └── Chat.WebApi/          # プレゼンテーション層
│       ├── Controllers/      # Auth, Rooms, Messages
│       └── Middleware/       # ExceptionHandling
│
├── tests/
│   ├── Chat.Domain.Tests/
│   ├── Chat.Application.Tests/
│   ├── Chat.Infrastructure.Tests/
│   └── Chat.WebApi.Tests/
│
└── client/                   # React フロントエンド
    └── src/
        ├── api/              # API クライアント
        ├── contexts/         # AuthContext
        ├── hooks/            # useSignalR
        └── pages/            # Login, Register, Home, ChatRoom
```

## 開発コマンド

```bash
# バックエンドテスト
dotnet test

# バックエンド起動
dotnet run --project src/Chat.WebApi

# フロントエンド起動
cd client && npm run dev

# フロントエンドビルド
cd client && npm run build
```

## 機能要件

### 1. ユーザー管理機能
- メールアドレス/パスワードでの新規登録
- ユーザー名(表示名)の設定
- ログイン/ログアウト
- JWT トークンベース認証

### 2. チャットルーム管理機能
- ルーム作成 (オープン/プライベート)
- ルーム一覧表示 (参加中/オープン)
- ルーム参加・退出

### 3. チャット機能
- テキストメッセージの送信
- リアルタイムメッセージ表示 (SignalR)
- メッセージ履歴表示
- 自動スクロール

## 非機能要件

### セキュリティ
- HTTPS通信
- JWT トークンベース認証
- パスワードのハッシュ化 (ASP.NET Core Identity)
- 入力バリデーション (FluentValidation)

### テスト
- ユニットテスト (xUnit, FluentAssertions, Moq)
- 統合テスト (WebApplicationFactory, SQLite InMemory)
