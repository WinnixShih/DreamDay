# DreamLog — 專案規格書 (PRD / Spec)

> **給 Claude Code：** 讀完此文件你就能理解整個專案、目前進度，以及下一步要做什麼。

---

## 專案目標

建立一個夢境記錄與 AI 分析的全端應用程式。使用者可以記錄每天的夢境（標題、內容、日期、情緒、類型），並一鍵呼叫 Claude AI 進行深度心理分析。

---

## 技術架構

| 層次 | 技術 |
|------|------|
| 後端 | ASP.NET Core 8 Web API (`backend/DreamJournal.API/`) |
| ORM  | Entity Framework Core 8 + Npgsql (PostgreSQL) |
| 資料庫 | PostgreSQL 16（Docker Compose，port 5432） |
| AI 分析 | Anthropic Claude API `claude-sonnet-4-20250514` via `Anthropic.SDK 3.3.0` |
| 前端 | React 18 + TypeScript + Vite (`frontend/`) |
| 樣式 | Tailwind CSS（深紫/靛藍 dark 主題） |
| 狀態管理 | TanStack Query v5（React Query） |
| 路由 | React Router v6 |
| 表單 | React Hook Form + Zod |

---

## 資料庫 Schema

```sql
CREATE TABLE "Dreams" (
    "Id"        UUID PRIMARY KEY,
    "Title"     VARCHAR(200) NOT NULL,
    "Content"   TEXT NOT NULL,
    "DreamDate" DATE NOT NULL,
    "Emotion"   INTEGER NOT NULL,  -- DreamEmotion enum
    "DreamType" INTEGER NOT NULL,  -- DreamType enum
    "Analysis"  TEXT,              -- nullable，AI 分析結果
    "CreatedAt" TIMESTAMPTZ NOT NULL,
    "UpdatedAt" TIMESTAMPTZ NOT NULL
);
```

**Enum 對應：**

| DreamEmotion | 值 | DreamType | 值 |
|---|---|---|---|
| Happy | 0 | Normal | 0 |
| Peaceful | 1 | Nightmare | 1 |
| Anxious | 2 | LucidDream | 2 |
| Fearful | 3 | | |
| Excited | 4 | | |
| Neutral | 5 | | |

---

## 後端 API Endpoints

基礎 URL：`http://localhost:5000`

| Method | Path | 說明 | Request Body | Response |
|--------|------|------|-------------|----------|
| GET | `/api/dreams` | 取得所有夢境（DreamDate DESC） | — | `DreamResponse[]` |
| GET | `/api/dreams/{id}` | 取得單一夢境 | — | `DreamResponse` |
| POST | `/api/dreams` | 新增夢境 | `CreateDreamRequest` | `DreamResponse` (201) |
| PUT | `/api/dreams/{id}` | 編輯夢境 | `UpdateDreamRequest` | `DreamResponse` |
| DELETE | `/api/dreams/{id}` | 刪除夢境 | — | 204 |
| POST | `/api/dreams/{id}/analyze` | AI 分析，儲存至 Analysis 欄位 | — | `DreamResponse` |

**Swagger UI：** `http://localhost:5000/swagger`

---

## AI 分析 Prompt

```
你是一位夢境分析師，請分析以下夢境內容：

夢境標題：{title}
做夢日期：{date:yyyy-MM-dd}
情緒狀態：{emotionZh}   ← 中文：快樂/平靜/焦慮/恐懼/興奮/中性
夢境類型：{typeZh}       ← 中文：普通夢境/惡夢/清醒夢
夢境內容：{content}

請從以下幾個角度分析：
1. 主要主題與象徵
2. 情緒解讀
3. 潛在的心理意義
4. 給做夢者的建議

請用繁體中文回答，語氣溫和且具有洞察力。
```

---

## 前端頁面與路由

| 路由 | 頁面 | 說明 |
|------|------|------|
| `/` | `DreamListPage` | 卡片列表，顯示標題、日期、情緒 badge、類型 badge |
| `/dreams/new` | `CreateDreamPage` | 新增夢境表單 |
| `/dreams/:id` | `DreamDetailPage` | 完整內容 + AI 分析結果 + 一鍵分析按鈕 |
| `/dreams/:id/edit` | `EditDreamPage` | 編輯表單（預填現有資料） |

**API base URL：** 前端透過 Vite proxy（`/api` → `http://localhost:5000`）呼叫後端，不直接使用絕對 URL。

---

## 環境設定

### 後端

`backend/DreamJournal.API/appsettings.Development.json`（已加入 .gitignore，參考 `.example` 格式）：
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

### 前端

無需額外 `.env`，API URL 透過 Vite proxy 設定在 `vite.config.ts`。

---

## 目前進度

### ✅ 完成（已 commit：`59138c2`）

**Chunk 1 — 後端基礎設施**
- [x] `DreamJournal.sln` + `backend/DreamJournal.API/` 專案（net8.0）
- [x] NuGet：EF Core 8、Npgsql 8、Swashbuckle 6、Anthropic.SDK 3.3.0
- [x] `Models/Enums.cs`：DreamEmotion、DreamType
- [x] `Models/Dream.cs`：完整實體
- [x] `DTOs/`：CreateDreamRequest、UpdateDreamRequest、DreamResponse
- [x] `Data/DreamDbContext.cs`：含 SaveChangesAsync 自動更新 UpdatedAt
- [x] EF Core migration `InitialCreate` 已套用，Dreams 資料表已建立
- [x] `Program.cs`：DbContext、Controllers、Swagger、CORS（service 行待 Chunk 2 解除註解）
- [x] `docker-compose.yml`：PostgreSQL 16（已啟動，healthy）
- [x] `.gitignore`、`appsettings.Development.json.example`

### ⏳ 待完成

**Chunk 2 — 後端 Services + Controller**
- [ ] `Services/IAnthropicService.cs` + `Services/AnthropicService.cs`
  - 使用 `Anthropic.SDK 3.3.0`，model `claude-sonnet-4-20250514`，MaxTokens 1500
  - `AnthropicClient(apiKey)` → `Messages.GetClaudeMessageAsync(MessageParameters)`
  - 回傳 `response.Content[0].Text`
- [ ] `Services/IDreamService.cs` + `Services/DreamService.cs`
  - CRUD + AnalyzeAsync（呼叫 IAnthropicService，存回 Analysis 欄位）
  - ToResponse() 私有靜態映射方法
- [ ] `Controllers/DreamsController.cs`（6 個 endpoints，見 API 表格）
- [ ] **Program.cs**：解除 TODO 註解，加入：
  ```csharp
  using DreamJournal.API.Services;
  builder.Services.AddScoped<IDreamService, DreamService>();
  builder.Services.AddScoped<IAnthropicService, AnthropicService>();
  ```
- [ ] 驗證：`dotnet build` 通過，`curl http://localhost:5000/api/dreams` 回傳 `[]`

**Chunk 3 — 前端基礎設施**
- [ ] Vite + React + TypeScript scaffold（`frontend/`）
- [ ] 套件：react-router-dom@6、@tanstack/react-query@5、react-hook-form、@hookform/resolvers、zod、axios
- [ ] Tailwind CSS v3（postcss + autoprefixer）
- [ ] `vite.config.ts`：proxy `/api` → `http://localhost:5000`
- [ ] `tailwind.config.ts`：dark 主題，custom dream 色盤（bg=#0f0a1e, surface=#1a1035, border=#2d2060, accent=#7c3aed, glow=#a78bfa）
- [ ] `src/types/dream.ts`：Emotion/DreamType types、Dream interface、LABELS maps、dreamFormSchema (Zod)
- [ ] `src/api/client.ts`：Axios instance baseURL='/api'，error interceptor
- [ ] `src/api/dreams.ts`：6 個 API 函式
- [ ] `src/hooks/queryKeys.ts` + 6 個 hooks（useDreams、useDream、useCreateDream、useUpdateDream、useDeleteDream、useAnalyzeDream）

**Chunk 4 — 前端 UI 元件與頁面**
- [ ] `components/ui/`：Button（variant: primary/secondary/danger）、Input、Textarea、Select、Spinner
- [ ] `components/dream/`：EmotionBadge（5色）、DreamTypeBadge（3色）、DreamForm（React Hook Form + Zod）、DreamCard、AnalysisPanel
- [ ] `components/layout/`：Navbar（含 Logo + 新增按鈕）、RootLayout
- [ ] `pages/`：DreamListPage、DreamDetailPage、CreateDreamPage、EditDreamPage
- [ ] `App.tsx`：createBrowserRouter 路由設定
- [ ] `main.tsx`：QueryClientProvider + RouterProvider

**Chunk 5 — 文件**
- [ ] `README.md`：啟動說明、API 表格、功能說明
- [ ] `CLAUDE.md`：常用指令、架構說明、注意事項

---

## 啟動順序（開發環境）

```bash
# 1. 啟動 PostgreSQL（若尚未啟動）
cd D:/Github/Dreaming
docker compose up -d

# 2. 後端（port 5000）— 需先設定 appsettings.Development.json
cd backend/DreamJournal.API
dotnet run

# 3. 前端（port 5173）— Chunk 3 完成後可用
cd frontend
npm run dev
```

---

## 重要設計決策

| 決策 | 說明 |
|------|------|
| 無 Repository 層 | DreamService 直接用 DbContext，簡單夠用 |
| UpdatedAt 自動更新 | DreamDbContext.SaveChangesAsync override 統一處理，Service 不需手動設 |
| Enum 序列化 | DB 存整數（HasConversion<int>）；API 序列化字串（JsonStringEnumConverter）|
| Vite proxy | 前端用 `/api` 相對路徑，proxy 轉發至後端，避免 CORS 問題 |
| DateOnly | DreamDate 使用 DateOnly（對應 PostgreSQL date），避免 UTC 時區問題 |

---

## 實作計畫文件

完整逐步計畫：`C:\Users\user1\.claude\plans\rippling-inventing-thompson.md`
