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

## Git 分支與 Commit 規範

### 分支規則

**任何新功能或修正都必須在獨立分支上開發，不得直接 commit 到 main 或 develop。**

> **對 Claude Code 的強制要求：** 執行任何檔案修改前，必須先確認目前分支。若在 `main`、`master` 或 `develop`，必須立即 `git checkout -b <branch>` 建立新分支，再進行任何修改。這條規則沒有例外，包含 `.gitignore`、`CLAUDE.md` 等設定檔。

### develop 分支用途

`develop` 是 QA 整合分支，**只接受 feature branch merge 進來，不得直接在上面修改 code**。

- 發現 bug 或需要修正：切到對應的 feature/fix branch 修正，再 merge 回 develop
- `develop` 的角色是「驗收用的整合環境」，不是開發工作區
- 若直接在 develop 上改了 code，後續 merge 進其它 branch 時會把 develop 的 commit 歷史帶進去，污染 main 的歷史

分支命名格式：
- 功能：`feat/{BL-ID}-{slug}`（例：`feat/BL-005-dream-calendar`）
- 修正：`fix/{BL-ID}-{slug}`（例：`fix/BL-019-comment-text-color`）
- Sprint 整體：`feat/sprint{N}-{slug}`（例：`feat/sprint4-calendar-pattern-analysis`）

流程：
1. 從 `main` 建立 feature branch：`git checkout main && git checkout -b feat/BL-xxx-slug`
2. 在 feature branch 上開發、commit
3. merge 到 `develop` 驗收：`git checkout develop && git merge --no-ff feat/BL-xxx-slug`
4. 驗收通過後開 PR → review → merge 回 `main`

### Commit 分段規範

**每個 commit 只做一件事。** 不要把多個功能或層次的變更打包成一個 commit。

分段原則：
- Model/Migration 是一個 commit
- Service 邏輯是一個 commit
- Controller 是一個 commit
- 前端 type/hook/component 各自是獨立 commit（或依關聯性合理分組）

範例（BL-013 共鳴防重複）：
```
feat(BL-013): 新增 DreamResonance model 與 EF migration
feat(BL-013): 後端防重複共鳴邏輯（DreamService + IDreamService）
feat(BL-013): controller 共鳴 endpoint 改為 Authorize，回傳 409
feat(BL-013): 前端共鳴按鈕顯示已共鳴狀態
```

---

## 注意事項

- **後端 enum 序列化**：DB 存整數，API 回傳字串（JsonStringEnumConverter）— 前端接收 `"Happy"` 不是 `0`
- **DreamDate**：DateOnly → 序列化為 `"YYYY-MM-DD"` 字串
- **Vite proxy**：前端用 `/api` 相對路徑，proxy 轉發至 `http://localhost:5000`，無需設定 CORS
- **NanoID**：夢境 ID 對外使用 NanoID（非 GUID）
- **appsettings.Development.json**：已加入 .gitignore，請參考 `.example` 檔案建立
- **TypeScript strict mode**：`verbatimModuleSyntax` 啟用，type-only import 需加 `type` 關鍵字

## 多 Agent 自主開發系統

本專案使用多 Agent 系統自主迭代開發。Agent 間透過 `.agents/` 目錄下的 markdown 檔案溝通。

### 角色分工

| 角色 | Prompt | 職責 |
|------|--------|------|
| Orchestrator | `.agents/prompts/orchestrator.md` | 每 30 分鐘觸發，調度其他 agent |
| PM | `.agents/prompts/pm.md` | 維護 backlog、撰寫規格、每日摘要 |
| Architect | `.agents/prompts/architect.md` | 技術設計、任務分解 |
| Engineer | `.agents/prompts/engineer.md` | 在 worktree 中實作功能 |
| QA | `.agents/prompts/qa.md` | 測試驗證、品質報告 |
| UI/UX | `.agents/prompts/uiux.md` | 設計審查、視覺一致性 |
| DevOps | `.agents/prompts/devops.md` | CI/CD、Docker、部署 |

### CEO 互動

- **看進度：** 讀 `.agents/ceo/daily-digest.md`
- **下指令：** 在 `.agents/ceo/directives.md` 新增一條，Orchestrator 下次執行時處理
- **看任務板：** `.agents/state/sprint-board.md`
- **看產品 backlog：** `.agents/state/backlog.md`

### 手動觸發 Agent

若需要手動觸發某個 agent，只需在 Claude Code 中說：
> 「讀取 .agents/prompts/orchestrator.md，按照調度邏輯執行一次。」

或指定角色：
> 「以 PM 角色執行，讀取 .agents/prompts/pm.md。」

---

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
