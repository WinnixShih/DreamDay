# CLAUDE.md — DreamLog 開發者指南

## 常用指令

### 啟動開發環境

```bash
# 1. 資料庫（Docker）
docker compose up -d

# 2. 後端 (port 5000)
cd backend/DreamJournal.API
dotnet run

# 3. 前端 (port 5173)
cd frontend
npm run dev
```

### 前端

```bash
cd frontend
npm run dev        # 開發模式
npm run build      # 生產建置（TypeScript 檢查）
npm run lint       # ESLint 檢查
```

### 後端

```bash
cd backend/DreamJournal.API
dotnet run         # 啟動（含 Swagger UI at http://localhost:5000/swagger）
dotnet build       # 建置檢查
```

## 專案架構

```
DreamLog/
├── backend/
│   └── DreamJournal.API/
│       ├── Controllers/    DreamsController (6 endpoints)
│       ├── DTOs/           CreateDreamRequest, UpdateDreamRequest, DreamResponse
│       ├── Models/         Dream, Enums (DreamEmotion, DreamType)
│       ├── Data/           DreamDbContext (EF Core + PostgreSQL)
│       ├── Services/       IDreamService/DreamService, IAnthropicService/AnthropicService
│       └── Program.cs      DI, CORS, Swagger
├── frontend/
│   └── src/
│       ├── api/            client.ts (Axios), dreams.ts (6 functions)
│       ├── components/
│       │   ├── dream/      DreamCard, DreamForm, DreamTypeBadge, EmotionBadge, AnalysisPanel
│       │   ├── layout/     Navbar, RootLayout
│       │   └── ui/         Button, Input, Textarea, Select, Spinner
│       ├── hooks/          queryKeys, useDreams, useDream, useCreateDream,
│       │                   useUpdateDream, useDeleteDream, useAnalyzeDream
│       ├── pages/          DreamListPage, DreamDetailPage, CreateDreamPage, EditDreamPage
│       └── types/          dream.ts (Dream, DreamEmotion, DreamType, Zod schema)
├── docker-compose.yml      PostgreSQL 16 (port 5432)
└── SPEC.md                 完整規格書
```

## 注意事項

- **後端 enum 序列化**：DB 存整數，API 回傳字串（JsonStringEnumConverter）— 前端接收 `"Happy"` 不是 `0`
- **DreamDate**：DateOnly → 序列化為 `"YYYY-MM-DD"` 字串
- **Vite proxy**：前端用 `/api` 相對路徑，proxy 轉發至 `http://localhost:5000`，無需設定 CORS
- **NanoID**：夢境 ID 對外使用 NanoID（非 GUID）
- **appsettings.Development.json**：已加入 .gitignore，請參考 `.example` 檔案建立
- **TypeScript strict mode**：`verbatimModuleSyntax` 啟用，type-only import 需加 `type` 關鍵字

## 環境設定

`backend/DreamJournal.API/appsettings.Development.json`（不進 git）：
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=dreamjournal;Username=postgres;Password=postgres"
  },
  "Anthropic": {
    "ApiKey": "sk-ant-YOUR_KEY_HERE"
  }
}
```
