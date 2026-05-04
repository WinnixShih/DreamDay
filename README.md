# DreamLog

夢境記錄與 AI 分析應用程式。記錄每天的夢境，一鍵呼叫 Google Gemini AI 進行深度心理分析。

## 功能

- 新增、編輯、刪除夢境記錄（標題、內容、日期、情緒、類型）
- 卡片式列表瀏覽所有夢境
- 一鍵 AI 分析（Google Gemini，繁體中文心理解析）

## 技術棧

| 層次 | 技術 |
|------|------|
| 後端 | ASP.NET Core 9 Web API |
| ORM | Entity Framework Core 9 + PostgreSQL |
| AI | Google Gemini API（gemini-2.5-flash） |
| 前端 | React 19 + TypeScript + Vite |
| 樣式 | Tailwind CSS v3（深紫 dark 主題） |
| 狀態 | TanStack Query v5 |
| 路由 | React Router v6 |
| 表單 | React Hook Form + Zod |

## 快速開始

### 前置需求

- Docker Desktop
- .NET 9 SDK
- Node.js 20+

### 1. 設定環境變數

複製並編輯後端設定：
```bash
cp backend/DreamJournal.API/appsettings.Development.json.example \
   backend/DreamJournal.API/appsettings.Development.json
# 填入 PostgreSQL 連線字串與 Gemini API Key
```

### 2. 啟動資料庫

```bash
docker compose up -d
```

### 3. 啟動後端

```bash
cd backend/DreamJournal.API
dotnet run
# → http://localhost:5000
# → Swagger UI: http://localhost:5000/swagger
```

### 4. 啟動前端

```bash
cd frontend
npm install
npm run dev
# → http://localhost:5173
```

## API

| Method | Path | 說明 |
|--------|------|------|
| GET | `/api/dreams` | 取得所有夢境 |
| GET | `/api/dreams/{id}` | 取得單一夢境 |
| POST | `/api/dreams` | 新增夢境 |
| PUT | `/api/dreams/{id}` | 編輯夢境 |
| DELETE | `/api/dreams/{id}` | 刪除夢境 |
| POST | `/api/dreams/{id}/analyze` | AI 分析 |
