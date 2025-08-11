# ログイン機能付きWEBアプリケーション

## 概要
このプロジェクトは、Next.js（フロントエンド）と.NET 9（バックエンド）を使用したログイン機能を持つWebアプリケーションです。

## 構成
- **フロントエンド**: Next.js 14 + TypeScript + Tailwind CSS
- **バックエンド**: .NET 9 Web API + JWT認証
- **データベース**: スタブデータ（実装時にはDBに置き換え）

## フォルダ構成
```
nextjs/
├── frontend/          # Next.jsアプリケーション
│   ├── src/
│   │   ├── app/       # App Router
│   │   ├── components/ # React コンポーネント
│   │   └── lib/       # ユーティリティ関数
│   ├── package.json
│   └── next.config.js
├── backend/           # .NET 9 API
│   └── LoginApi/
│       ├── Controllers/
│       ├── Models/
│       ├── Services/
│       └── Program.cs
└── README.md
```

## 機能
### フロントエンド
- ログインフォーム
- ユーザー認証状態の管理
- JWT トークンの保存・管理
- レスポンシブデザイン（Tailwind CSS）

### バックエンド
- JWT認証API
- ユーザー認証エンドポイント
- CORS設定
- スタブデータによるユーザー管理

## テストユーザー
以下のユーザーでログインテストが可能です：
- ユーザー名: `admin`, パスワード: `password`
- ユーザー名: `user`, パスワード: `123456`
- ユーザー名: `test`, パスワード: `test123`

## 起動方法

### 1. バックエンドAPIの起動
```bash
cd backend/LoginApi
dotnet run --urls http://localhost:5000
```

### 2. フロントエンドの起動
```bash
cd frontend
npm install  # 初回のみ
npm run dev
```

### 3. アクセス
- フロントエンド: http://localhost:3000
- バックエンドAPI: http://localhost:5000

## API エンドポイント

### POST /api/auth/login
ログイン認証を行います。

**リクエスト**
```json
{
  "username": "admin",
  "password": "password"
}
```

**レスポンス**
```json
{
  "success": true,
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "message": "ログインに成功しました",
  "user": {
    "id": 1,
    "username": "admin"
  }
}
```

### GET /api/auth/me
現在のユーザー情報を取得します（認証が必要）。

**ヘッダー**
```
Authorization: Bearer <JWT_TOKEN>
```

**レスポンス**
```json
{
  "success": true,
  "user": {
    "id": 1,
    "username": "admin"
  }
}
```

### POST /api/auth/logout
ログアウトを行います（認証が必要）。

## 開発時の注意点
1. Node.jsがインストールされていない場合は、まずNode.jsをインストールしてください
2. .NET 9 SDKがインストールされている必要があります
3. CORSの設定により、フロントエンドは http://localhost:3000 からのみアクセス可能です
4. JWTトークンの有効期限は24時間です

## 今後の拡張予定
- 実際のデータベース（PostgreSQL/SQL Server）との連携
- パスワードハッシュ化の実装
- ユーザー登録機能
- パスワードリセット機能
- リフレッシュトークンの実装

## トラブルシューティング
### よくある問題
1. **CORSエラー**: バックエンドのCORS設定を確認
2. **JWT認証エラー**: トークンの有効期限やsignatureを確認
3. **ポート競合**: 他のアプリケーションが同じポートを使用していないか確認

楽しい開発ライフを〜！🎉
