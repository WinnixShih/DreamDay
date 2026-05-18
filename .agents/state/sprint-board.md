# Sprint Board — Sprint #6

## Meta

| 項目 | 值 |
|------|-----|
| Sprint | #6 |
| 開始日期 | 2026-05-12 |
| Sprint 目標 | 共鳴取消 toggle（BL-017）✅ + README 英文化（BL-029）✅ → i18n 基礎建設（BL-021/022/023） |
| 負責 PM | PM Agent |
| 負責 Architect | Architect Agent |

---

## 🟢 done

### TASK-018：後端共鳴取消 endpoint（BL-017）

- **狀態：** done
- **PR：** [#15](https://github.com/WinnixShih/DreamDay/pull/15) ✅ merged 2026-05-13

---

### TASK-019：前端共鳴 Toggle UI（BL-017）

- **狀態：** done
- **PR：** [#15](https://github.com/WinnixShih/DreamDay/pull/15) ✅ merged 2026-05-13

---

### TASK-020：README 英文化第一版（BL-029）

- **狀態：** done
- **PR：** [#16](https://github.com/WinnixShih/DreamDay/pull/16) ✅ merged 2026-05-13

---

### TASK-021：BL-021 — i18next 安裝與 Provider 設定

- **狀態：** done
- **Branch：** feat/BL-021-i18n-setup
- **Priority：** P1
- **設計文件：** `.agents/designs/2026-05-13-i18n-infrastructure.md`
- **涉及檔案：**
  - `frontend/package.json`（新增 i18next、react-i18next、i18next-browser-languagedetector）
  - `frontend/src/i18n/index.ts`（新增）
  - `frontend/src/locales/zh.json`（新增 skeleton）
  - `frontend/src/locales/en.json`（新增 skeleton）
  - `frontend/src/main.tsx`（修改：加入 `import './i18n'`）
- **驗收條件：**
  - [x] `npm install i18next react-i18next i18next-browser-languagedetector` 完成
  - [x] `frontend/src/i18n/index.ts` 建立，使用 LanguageDetector + initReactI18next，fallbackLng: `'zh'`
  - [x] `locales/zh.json` 與 `locales/en.json` skeleton 建立（含 `nav`、`common`、`form`、`error` 等空物件）
  - [x] `main.tsx` 在 `import App` 之前加入 `import './i18n'`
  - [x] `npm run build` 無 TypeScript 錯誤
  - [x] `npm run lint` 通過
- **依賴任務：** 無
- **預估複雜度：** Small
- **Merge 至 main：** 2026-05-13

---

## 🟢 done (continued)

### TASK-023：BL-023 — 後端 API error_code 結構 + 前端翻譯

- **狀態：** done
- **Branch：** feat/BL-023-error-code
- **Priority：** P2
- **設計文件：** `.agents/designs/2026-05-13-i18n-infrastructure.md`
- **QA 報告：** 2026-05-13 QA Agent — 全部通過（含 JsonPropertyName 修正驗證）
- **PR：** [#19](https://github.com/WinnixShih/DreamDay/pull/19) ✅ merged 2026-05-14

---

### TASK-022：BL-022 — 抽出 common UI 字串到 i18n

- **狀態：** done
- **Branch：** feat/BL-022-i18n-ui-strings
- **Priority：** P1
- **設計文件：** `.agents/designs/2026-05-13-i18n-infrastructure.md`
- **涉及檔案：**
  - `frontend/src/locales/zh.json`（填充所有 UI 字串翻譯）
  - `frontend/src/locales/en.json`（填充對應英文翻譯）
  - `frontend/src/components/layout/Navbar.tsx`（修改：使用 `useTranslation`）
  - `frontend/src/pages/DreamListPage.tsx`（修改）
  - `frontend/src/pages/CreateDreamPage.tsx`（修改）
  - `frontend/src/pages/EditDreamPage.tsx`（修改）
  - `frontend/src/components/dream/DreamForm.tsx`（修改）
  - `frontend/src/pages/LoginPage.tsx`（修改）
  - `frontend/src/pages/RegisterPage.tsx`（修改）
  - `frontend/src/pages/DreamDetailPage.tsx`（修改）
  - `frontend/src/components/dream/AnalysisPanel.tsx`（修改）
  - `frontend/src/components/dream/CommentSection.tsx`（修改）
  - `frontend/src/pages/ExplorePage.tsx`（修改）
  - `frontend/src/pages/PatternAnalysisPage.tsx`（修改）
- **驗收條件：**
  - [ ] Navbar 的「探索」「我的夢境」「記錄夢境」「登出」「登入」改用 `t('nav.*')`
  - [ ] DreamListPage 的頁面標題、Tab 按鈕文字、篩選文字、空狀態文字全部使用 `t()`
  - [ ] DreamForm 的 label 與 placeholder 全部使用 `t()`
  - [ ] LoginPage / RegisterPage 的 heading、button、link 文字全部使用 `t()`
  - [ ] DreamDetailPage 的返回、編輯、刪除、confirm dialog 全部使用 `t()`
  - [ ] AnalysisPanel、CommentSection、ExplorePage、PatternAnalysisPage 完成字串抽出
  - [ ] **不動** `EMOTION_LABELS`、`DREAM_TYPE_LABELS`（Badge 文字）
  - [ ] **不動** AI 解夢輸出欄位、行銷 tagline
  - [ ] `npm run build` 無 TypeScript 錯誤
  - [ ] `npm run test:run` 所有現有測試通過（不得因 i18n 改動而壞掉）
- **依賴任務：** TASK-021
- **預估複雜度：** Medium
- **Merge 至 main：** 2026-05-14（commit 963ad9d）

---

> ⚠️ TASK-016 / TASK-017（BL-007 評論系統）已在 2026-04-07 完成並 merge，Sprint #5 sprint board 未及時更新。已於 Sprint #6 初始化時清除。

---

## ══════════ Sprint #5（已完成）══════════

### TASK-016（已完成）：後端評論 API（BL-007）

- **狀態：** ready
- **Priority：** P2
- **Branch：** `feat/BL-007-comment-api`（待建立）
- **規格文件：** `.agents/specs/2026-04-07-comment-reply-system.md`
- **涉及檔案：**
  - `backend/DreamJournal.API/Models/Comment.cs`（新增）
  - `backend/DreamJournal.API/Data/DreamDbContext.cs`（新增 DbSet）
  - `backend/DreamJournal.API/Migrations/`（新增 EF migration）
  - `backend/DreamJournal.API/DTOs/CommentRequest.cs`、`CommentResponse.cs`（新增）
  - `backend/DreamJournal.API/Services/ICommentService.cs`、`CommentService.cs`（新增）
  - `backend/DreamJournal.API/Controllers/CommentsController.cs`（新增）
- **驗收條件：**
  - [ ] `Comment` model（Id、DreamId、UserId、Content、CreatedAt）
  - [ ] EF Core Migration 建立
  - [ ] `GET /api/dreams/{id}/comments` — 公開可讀
  - [ ] `POST /api/dreams/{id}/comments` — 需登入，1-500 字元驗證
  - [ ] `DELETE /api/comments/{commentId}` — 僅限作者本人，非作者回 403
  - [ ] `dotnet build` 無錯誤
- **依賴任務：** 無
- **預估複雜度：** Medium

---

### TASK-017：前端評論 UI（BL-007）

- **狀態：** ready
- **Priority：** P2
- **Branch：** `feat/BL-007-comment-ui`（待建立）
- **規格文件：** `.agents/specs/2026-04-07-comment-reply-system.md`
- **涉及檔案：**
  - `frontend/src/types/comment.ts`（新增）
  - `frontend/src/api/comments.ts`（新增）
  - `frontend/src/hooks/useComments.ts`、`useCreateComment.ts`、`useDeleteComment.ts`（新增）
  - `frontend/src/components/dream/CommentSection.tsx`（新增）
  - `frontend/src/pages/DreamDetailPage.tsx`（修改：加入 CommentSection）
- **驗收條件：**
  - [ ] DreamDetailPage 底部顯示評論區
  - [ ] 評論列表：頭像首字母、用戶名、時間、內容
  - [ ] 已登入用戶可送出新評論，即時更新
  - [ ] 未登入顯示「登入後即可留言」提示
  - [ ] 自己的評論顯示刪除按鈕，點擊確認後刪除
  - [ ] 空評論顯示引導文字
  - [ ] `import type` 用於型別 import
  - [ ] `npm run build` 無 TypeScript 錯誤
- **依賴任務：** TASK-016（API 契約）
- **預估複雜度：** Medium

---

## 📋 backlog

---

## ══════════ Sprint #4（已完成）══════════

# Sprint Board — Sprint #4

## Meta

| 項目 | 值 |
|------|-----|
| Sprint | #4 |
| 開始日期 | 2026-04-02 |
| Sprint 目標 | 夢境日曆視圖（BL-005）+ AI 跨夢境模式分析（BL-006） |
| 負責 PM | PM Agent |
| 負責 Architect | Architect Agent |

---

## 🟢 done（Sprint #4 完成項目）

### TASK-012：前端夢境日曆視圖（BL-005）

- **狀態：** done
- **Priority：** P1
- **設計文件：** `.agents/designs/2026-04-02-dream-calendar.md`
- **規格文件：** `.agents/specs/2026-04-02-dream-calendar.md`
- **涉及檔案：**
  - `frontend/src/components/dream/DreamCalendar.tsx`（新增）
  - `frontend/src/pages/DreamListPage.tsx`（修改：加 Tab、anchor id、日曆模式）
  - `frontend/package.json`（新增 date-fns 依賴）
- **驗收條件：**
  - [ ] 安裝 date-fns
  - [ ] DreamListPage 頂部新增「列表 | 日曆」Tab 切換
  - [ ] DreamCalendar 顯示當月日期格，有夢境的日期顯示情緒色點（最多 3 個，超過顯示 +N）
  - [ ] 可切換上/下月
  - [ ] 點擊日期切換到列表 Tab 並 scrollIntoView 至對應夢境
  - [ ] 無夢境的日期/月份顯示正常（不報錯）
  - [ ] RWD：手機版 7 欄日曆可正常操作
  - [ ] `npm run build` 無 TypeScript 錯誤
- **依賴任務：** 無
- **預估複雜度：** Medium

---

### TASK-013：後端 AI 模式分析 endpoint（BL-006）

- **狀態：** done
- **Priority：** P1
- **設計文件：** `.agents/designs/2026-04-02-ai-pattern-analysis.md`
- **規格文件：** `.agents/specs/2026-04-02-ai-pattern-analysis.md`
- **涉及檔案：**
  - `backend/DreamJournal.API/DTOs/PatternAnalysisResponse.cs`（新增）
  - `backend/DreamJournal.API/Services/IAnthropicService.cs`（新增方法）
  - `backend/DreamJournal.API/Services/AnthropicService.cs`（新增 AnalyzePatternsAsync）
  - `backend/DreamJournal.API/Services/IDreamService.cs`（新增方法）
  - `backend/DreamJournal.API/Services/DreamService.cs`（新增 AnalyzePatternsAsync + IMemoryCache 注入）
  - `backend/DreamJournal.API/Controllers/DreamsController.cs`（新增 POST pattern-analysis action）
  - `backend/DreamJournal.API/Program.cs`（新增 AddMemoryCache()）
- **驗收條件：**
  - [ ] `POST /api/dreams/pattern-analysis` 實作，接收 `{ days: 7|30|90 }`
  - [ ] 筆數 < 3 回傳 400
  - [ ] Claude API 呼叫回傳 JSON，解析為 `PatternAnalysisResponse`（含 themes, emotionTrend, insight）
  - [ ] 快取 key = `patterns:{userId}:{days}:{dreamCount}`，TTL 24h
  - [ ] Program.cs 加 `builder.Services.AddMemoryCache()`
  - [ ] `dotnet build` 無錯誤
- **依賴任務：** 無
- **預估複雜度：** Medium

---

### TASK-014：前端 AI 模式分析頁面（BL-006）

- **狀態：** done
- **Priority：** P1
- **設計文件：** `.agents/designs/2026-04-02-ai-pattern-analysis.md`
- **規格文件：** `.agents/specs/2026-04-02-ai-pattern-analysis.md`
- **涉及檔案：**
  - `frontend/src/types/dream.ts`（新增 PatternTheme, PatternAnalysisResult 型別）
  - `frontend/src/api/dreams.ts`（新增 postPatternAnalysis 函式）
  - `frontend/src/hooks/usePatternAnalysis.ts`（新增 hook）
  - `frontend/src/pages/PatternAnalysisPage.tsx`（新增）
  - `frontend/src/App.tsx`（新增路由 /my-dreams/patterns，PrivateRoute 包裝）
  - `frontend/src/pages/DreamListPage.tsx`（新增「模式分析」入口連結）
- **驗收條件：**
  - [ ] `/my-dreams/patterns` 頁面可訪問（需登入）
  - [ ] 分析範圍選擇：7 天 / 30 天 / 90 天
  - [ ] 點擊「開始分析」呼叫 API，載入中顯示動畫
  - [ ] 結果展示：重複主題（含次數+說明）、情緒趨勢、綜合洞察
  - [ ] 筆數不足（400 回應）顯示提示訊息
  - [ ] API 失敗顯示錯誤訊息
  - [ ] `import type` 用於 PatternAnalysisResult、PatternTheme
  - [ ] `npm run build` 無 TypeScript 錯誤
- **依賴任務：** TASK-013（API 契約，可先用 mock 跑 UI）
- **預估複雜度：** Medium

## ══════════ Sprint #2（已完成）══════════

# Sprint Board — Sprint #2

## Meta

| 項目 | 值 |
|------|-----|
| Sprint | #2 |
| 開始日期 | 2026-04-01 |
| Sprint 目標 | 實作 JWT 用戶認證系統，讓 DreamLog 可安全上線（多用戶隔離） |
| 負責 PM | PM Agent |
| 負責 Architect | Architect Agent |

---

## 🟢 done

### TASK-007：DB Migration — 新增 Users、RefreshTokens 表格 + Dreams.UserId

- **狀態：** done
- **Priority：** P0
- **Branch：** feature/TASK-007-auth-db-migration
- **涉及檔案：**
  - `backend/DreamJournal.API/Models/User.cs`
  - `backend/DreamJournal.API/Models/RefreshToken.cs`
  - `backend/DreamJournal.API/Data/DreamDbContext.cs`
  - `backend/DreamJournal.API/Migrations/20260401053927_AddUserAuthentication.cs`
- **驗收條件：**
  - [x] `User` model 建立
  - [x] `RefreshToken` model 建立
  - [x] `Dream.UserId` 欄位新增
  - [x] `DreamDbContext` 加入對應 DbSet 及 OnModelCreating 設定
  - [x] EF Core Migration 建立（`20260401053927_AddUserAuthentication`）
  - [x] `dotnet build` 無錯誤
- **Merge 至 main：** 2026-04-01

---

### TASK-008：後端 Auth API（register / login / refresh / logout）

- **狀態：** done
- **Priority：** P0
- **Branch：** feature/TASK-008-auth-api
- **涉及檔案：**
  - `backend/DreamJournal.API/Controllers/AuthController.cs`
  - `backend/DreamJournal.API/Services/IAuthService.cs`、`AuthService.cs`
  - `backend/DreamJournal.API/Services/IJwtService.cs`、`JwtService.cs`
- **驗收條件：**
  - [x] `POST /api/auth/register`、`/login`、`/refresh`、`/logout`、`GET /me` 實作
  - [x] JWT + BCrypt 整合
- **Merge 至 main：** 2026-04-01

---

### TASK-009：後端 Dream API 加入用戶認證保護

- **狀態：** done
- **Priority：** P0
- **Branch：** feature/TASK-009-protect-dream-api
- **涉及檔案：**
  - `backend/DreamJournal.API/Controllers/DreamsController.cs`
  - `backend/DreamJournal.API/Services/IDreamService.cs`、`DreamService.cs`
- **驗收條件：**
  - [x] Dream API 加入 [Authorize]，依 UserId 過濾
  - [x] 非所有者回傳 403
  - [x] 公開端點保持 AllowAnonymous
- **Merge 至 main：** 2026-04-01

---

### TASK-010：前端認證系統（AuthContext + 登入/註冊頁 + Protected Routes）

- **狀態：** done
- **Priority：** P0
- **Branch：** feature/TASK-010-frontend-auth
- **涉及檔案：**
  - `frontend/src/context/AuthContext.tsx`
  - `frontend/src/api/auth.ts`
  - `frontend/src/pages/LoginPage.tsx`、`RegisterPage.tsx`
  - `frontend/src/components/auth/PrivateRoute.tsx`
- **驗收條件：**
  - [x] AuthContext、PrivateRoute、LoginPage、RegisterPage 實作
  - [x] Axios interceptors（Bearer token + silent refresh）
  - [x] `npm run build` 無 TypeScript 錯誤
- **Merge 至 main：** 2026-04-01

---

### TASK-011：Auth 功能測試套件（後端 + 前端）

- **狀態：** done
- **Priority：** P0
- **Branch：** feature/TASK-011-auth-tests
- **涉及檔案：**
  - `backend/DreamJournal.Tests/Services/AuthServiceTests.cs`
  - `backend/DreamJournal.Tests/Controllers/AuthControllerTests.cs`
  - `frontend/src/context/AuthContext.test.tsx`
  - `frontend/src/pages/LoginPage.test.tsx`
- **驗收條件：**
  - [x] 後端 AuthServiceTests、AuthControllerTests 新增
  - [x] 前端 AuthContext.test.tsx、LoginPage.test.tsx 新增
- **Merge 至 main：** 2026-04-01

---

## 🔵 qa-passed

### TASK-024：pgvector extension + Dream.Embedding 欄位 + EF Migration（BL-024）

- **狀態：** qa-passed
- **Priority：** P0（其他 RAG task 的前置）
- **Assignee：** Engineer Agent
- **Branch：** `feat/BL-024-pgvector-embedding`
- **設計文件：** `.agents/designs/2026-05-14-rag-infrastructure.md`
- **涉及檔案：**
  - `docker-compose.yml`（修改：image 改為 `pgvector/pgvector:pg16`）
  - `backend/DreamJournal.API/DreamJournal.API.csproj`（新增 `Pgvector.EntityFrameworkCore` NuGet）
  - `backend/DreamJournal.API/Models/Dream.cs`（新增 `Vector? Embedding` 欄位）
  - `backend/DreamJournal.API/Data/DreamDbContext.cs`（新增 HasPostgresExtension + `vector(768)` column type）
  - `backend/DreamJournal.API/Migrations/`（新增 AddDreamEmbedding migration，含 `CREATE EXTENSION IF NOT EXISTS vector;`）
- **驗收條件：**
  - [x] `docker-compose.yml` 改用 `pgvector/pgvector:pg16`（保留其餘設定不變）
  - [x] `Pgvector.EntityFrameworkCore` NuGet 安裝成功（v0.2.0，相容 Npgsql 8.x）
  - [x] `Dream.cs` 新增 `public Vector? Embedding { get; set; }`（using Pgvector）
  - [x] `DreamDbContext.OnModelCreating` 加入 `builder.HasPostgresExtension("vector")` 與 `e.Property(x => x.Embedding).HasColumnType("vector(768)").IsRequired(false)`
  - [x] Migration 新增，內含 `CREATE EXTENSION IF NOT EXISTS vector;` SQL
  - [x] `dotnet build` 無錯誤（0 errors）
  - [x] `docker compose up -d` 後 `dotnet ef database update` 可成功執行（QA 已用真實 pgvector DB 驗證：extension v0.8.2 安裝、`Embedding vector(768)` 欄位建立、Down 回滾可逆）
- **依賴任務：** 無
- **預估複雜度：** Small（1-2 hr）
- **QA 報告：** 2026-05-18 QA Agent — 全部 7 項驗收條件通過，`dotnet build` 0 error 0 warning，真實 pgvector DB migration up/down/re-apply 全程驗證通過，無 bug。詳見 `.agents/reviews/2026-05-14-qa-TASK-024.md`

---

### TASK-025：EmbeddingService（Gemini text-embedding-004）（BL-025）

- **狀態：** ready
- **Priority：** P0（BL-026 / BL-027 的前置）
- **Assignee：** （認領時填寫）
- **Branch：** `feat/BL-025-embedding-service`（待建立）
- **設計文件：** `.agents/designs/2026-05-14-rag-infrastructure.md`
- **涉及檔案：**
  - `backend/DreamJournal.API/Services/IEmbeddingService.cs`（新增）
  - `backend/DreamJournal.API/Services/EmbeddingService.cs`（新增）
  - `backend/DreamJournal.API/Program.cs`（新增 `AddScoped<IEmbeddingService, EmbeddingService>()`）
- **驗收條件：**
  - [ ] `IEmbeddingService` 定義 `Task<float[]> GenerateEmbeddingAsync(string text, CancellationToken ct)`
  - [ ] `EmbeddingService` 實作：呼叫 `https://generativelanguage.googleapis.com/v1beta/models/{model}:embedContent?key={apiKey}`
  - [ ] Request body 格式：`{ "model": "models/text-embedding-004", "content": { "parts": [{"text": "..."}] } }`
  - [ ] 回傳 `response.embedding.values`（float[] 長度應為 768）
  - [ ] 共用 `Gemini:ApiKey`；`Gemini:EmbeddingModel` 預設 `"text-embedding-004"`
  - [ ] `Program.cs` 加入 DI 註冊
  - [ ] `dotnet build` 無錯誤
- **依賴任務：** TASK-024
- **預估複雜度：** Small（1-2 hr）

---

### TASK-026：Dream 建立/編輯時自動產生 Embedding（BL-026）

- **狀態：** ready
- **Priority：** P1
- **Assignee：** （認領時填寫）
- **Branch：** `feat/BL-026-auto-embedding`（待建立）
- **設計文件：** `.agents/designs/2026-05-14-rag-infrastructure.md`
- **涉及檔案：**
  - `backend/DreamJournal.API/Services/IDreamService.cs`（不需修改 interface，實作層注入）
  - `backend/DreamJournal.API/Services/DreamService.cs`（修改：注入 IEmbeddingService + ILogger，在 CreateAsync / UpdateAsync 末尾加 embedding 產生邏輯）
- **驗收條件：**
  - [ ] `DreamService` constructor 新增 `IEmbeddingService embeddingService`、`ILogger<DreamService> logger` 參數
  - [ ] `CreateAsync` 主流程存完 Dream 後，呼叫 `IEmbeddingService.GenerateEmbeddingAsync($"{dream.Title}. {dream.Content}")`，成功則更新 `dream.Embedding` 並再次 `SaveChangesAsync`
  - [ ] 若 embedding 生成失敗（任意 Exception），`catch` 只做 `_logger.LogWarning(...)`，**不重新拋出**（best-effort）
  - [ ] `UpdateAsync` 同樣實作（重新計算 embedding，不論 content 是否改變）
  - [ ] `dotnet build` 無錯誤
  - [ ] 現有 `dotnet test` 仍全部通過（DreamService mock 需更新，加入 IEmbeddingService 參數）
- **依賴任務：** TASK-024、TASK-025
- **預估複雜度：** Small（1-2 hr）

---

### TASK-027：Similarity Search API（GET /api/dreams/{id}/similar）（BL-027）

- **狀態：** ready
- **Priority：** P1
- **Assignee：** （認領時填寫）
- **Branch：** `feat/BL-027-similarity-search`（待建立）
- **設計文件：** `.agents/designs/2026-05-14-rag-infrastructure.md`
- **涉及檔案：**
  - `backend/DreamJournal.API/Services/IDreamService.cs`（新增 `GetSimilarDreamsAsync` 方法簽名）
  - `backend/DreamJournal.API/Services/DreamService.cs`（實作 `GetSimilarDreamsAsync`，使用 `FromSqlRaw` + `<=>` operator）
  - `backend/DreamJournal.API/Controllers/DreamsController.cs`（新增 `GET /{id}/similar` action）
- **驗收條件：**
  - [ ] `GET /api/dreams/{id}/similar?limit=5` endpoint 可訪問（需登入，`[Authorize]`）
  - [ ] 若 dream 不存在，回傳 `404`
  - [ ] 若 dream.Embedding 為 null，回傳 `200` + 空列表（不報錯）
  - [ ] 使用 pgvector `<=>` cosine distance 排序
  - [ ] `limit` 預設 5，最大 20（`Math.Clamp`）
  - [ ] 回傳結果不含查詢自身（WHERE ShortId != {id}）
  - [ ] 存取控制：dream owner 可看自己所有 dreams 中的相似；非 owner 只看公開 dreams
  - [ ] 回傳格式複用 `DreamResponse` DTO
  - [ ] `dotnet build` 無錯誤
- **依賴任務：** TASK-024、TASK-025（embedding 型別）
- **預估複雜度：** Medium（2-3 hr）

---

### TASK-028：RAG 基礎建設單元測試（BL-028）

- **狀態：** ready
- **Priority：** P2
- **Assignee：** （認領時填寫）
- **Branch：** `feat/BL-028-rag-tests`（待建立）
- **設計文件：** `.agents/designs/2026-05-14-rag-infrastructure.md`
- **涉及檔案：**
  - `backend/DreamJournal.Tests/Services/EmbeddingServiceTests.cs`（新增）
  - `backend/DreamJournal.Tests/Services/DreamService_EmbeddingTests.cs`（新增）
  - 既有測試檔（可能需修改 DreamService mock 加入 IEmbeddingService 參數）
- **驗收條件：**
  - [ ] `EmbeddingServiceTests`：mock HttpClient → 驗證回傳 float[] length == 768
  - [ ] `EmbeddingServiceTests`：ApiKey missing → `InvalidOperationException`
  - [ ] `EmbeddingServiceTests`：API 回傳 empty response → `InvalidOperationException`
  - [ ] `DreamService_EmbeddingTests`：`CreateAsync` 正確呼叫 `IEmbeddingService.GenerateEmbeddingAsync`（文字 = title + ". " + content）
  - [ ] `DreamService_EmbeddingTests`：`CreateAsync` embedding 失敗時**不拋出**（NSubstitute mock 拋出 exception → service 不拋）
  - [ ] `DreamService_EmbeddingTests`：`UpdateAsync` 觸發 embedding 重新計算
  - [ ] 既有所有 `dotnet test` 仍通過（不因新測試壞掉現有測試）
  - [ ] 測試不依賴真實 DB 或 Gemini API（全部 mock）
- **依賴任務：** TASK-025、TASK-026、TASK-027
- **預估複雜度：** Small-Medium（2 hr）

---

## 📋 backlog（待 Architect 設計）

> Sprint #2 完成。以下為已完成的額外功能（Sprint #2 後）

| ID | 功能 | 狀態 | 說明 |
|----|------|------|------|
| BL-004 | 情緒趨勢圖（30 天折線圖） | done | commits d9bf6d9, 451c082 |
| BL-012 | 我的夢境導航入口 + 篩選功能 | done | commits c588497, 5904c3a |
| BL-013 | 共鳴一人一次限制 | done | branch feat/resonateOncePerUser，merge 2026-04-02 |

---

## ══════════ Sprint #1（已完成）══════════

# Sprint Board — Sprint #1

## Meta

| 項目 | 值 |
|------|-----|
| Sprint | #1 |
| 開始日期 | 2026-03-27 |
| Sprint 目標 | 建立 CI/CD + 測試基礎設施，讓產品可以安全迭代 |
| 負責 PM | PM Agent |
| 負責 Architect | Architect Agent |

---

## 🟢 done

### TASK-001：建立 GitHub Actions CI Workflow

- **狀態：** done
- **Priority：** P0
- **Assignee：** Engineer-A
- **Branch：** feature/TASK-001-ci-workflow
- **設計文件：** `.agents/designs/2026-03-30-ci-pipeline.md`
- **規格文件：** `.agents/specs/2026-03-27-ci-pipeline.md`
- **涉及檔案：**
  - `.github/workflows/ci.yml`（新增）
- **驗收條件：**
  - [x] 推送到任何 branch 時，GitHub Actions 自動觸發 CI workflow
  - [x] CI workflow 包含後端建置檢查：`dotnet build` 在 `backend/DreamJournal.API/` 成功執行
  - [x] CI workflow 包含前端建置檢查：`npm run build`（含 TypeScript 型別檢查）在 `frontend/` 成功執行
  - [x] CI workflow 包含前端 lint 檢查：`npm run lint` 通過
  - [x] 當後端或前端建置失敗時，CI 整體標記為 FAILED
  - [x] 當所有步驟通過時，CI 整體標記為 SUCCESS
  - [x] 後端 Job 與前端 Job 並行執行
  - [x] CI 執行時間控制在 5 分鐘以內（一般情況）
- **依賴任務：** 無
- **QA 報告：** 2026-04-01 DevOps Agent — 以 `git merge -s ours` 合入 main（ci.yml 已由 TASK-006 的更完整版本覆蓋，保留含測試步驟的版本）。
- **備註：** CI 設定完成後，需在 GitHub Repo Settings 手動啟用 branch protection rules（詳見設計文件）
- **Merge 至 main：** 2026-04-01（commit 694d05a，ours 策略，ci.yml 由 TASK-006 版本主導）

---

### TASK-002：建立後端 xUnit 測試專案

- **狀態：** done
- **Priority：** P0
- **Assignee：** Engineer-B
- **Branch：** feature/TASK-002-backend-test-setup
- **設計文件：** `.agents/designs/2026-03-30-testing-infrastructure.md`
- **規格文件：** `.agents/specs/2026-03-27-testing-infrastructure.md`
- **涉及檔案：**
  - `backend/DreamJournal.Tests/DreamJournal.Tests.csproj`（新增）
  - `backend/DreamJournal.API/Program.cs`（新增 `public partial class Program { }`）
  - `backend/DreamJournal.sln`（新增，加入 API + Tests 專案）
- **驗收條件：**
  - [x] `backend/DreamJournal.Tests/` 專案建立，加入 solution
  - [x] 所需 NuGet 套件安裝：xunit、NSubstitute、Microsoft.EntityFrameworkCore.InMemory、Microsoft.AspNetCore.Mvc.Testing
  - [x] `dotnet build` 在 `backend/` 根目錄可成功執行（含測試專案）
  - [x] `dotnet test` 在 `backend/` 根目錄可執行（1 passed）
  - [x] `Program.cs` 加入 `public partial class Program { }` 使 WebApplicationFactory 可用
- **依賴任務：** 無
- **QA 報告：** 2026-04-01 QA Agent — dotnet build: 0 errors 0 warnings。dotnet test: 17/17 passed（含 TASK-003 測試）。MSB3277 EF Core Relational 版本衝突 warning 屬既存問題，不影響建置/測試。詳見 `.agents/reviews/2026-03-30-qa-TASK-006.md`。
- **備註：** 此為純設定任務，不撰寫測試邏輯；TASK-003 依賴此任務
- **Merge 至 main：** 2026-04-01（包含於 TASK-006 合併，commit ed7dcaf）

---

### TASK-003：撰寫後端 xUnit 測試套件

- **狀態：** done
- **Priority：** P0
- **Assignee：** Engineer-B
- **Branch：** feature/TASK-003-backend-tests
- **設計文件：** `.agents/designs/2026-03-30-testing-infrastructure.md`
- **規格文件：** `.agents/specs/2026-03-27-testing-infrastructure.md`
- **涉及檔案：**
  - `backend/DreamJournal.Tests/Services/DreamServiceTests.cs`（新增）
  - `backend/DreamJournal.Tests/Services/DreamServiceAnalyzeTests.cs`（新增）
  - `backend/DreamJournal.Tests/Controllers/DreamsControllerTests.cs`（新增）
- **驗收條件：**
  - [x] `DreamService` 單元測試：CRUD 操作主要路徑通過（GetAll、GetById、Create、Update、Delete）
  - [x] `DreamService.AnalyzeAsync` 單元測試：驗證正確呼叫 `IAnthropicService` 並儲存分析結果
  - [x] `DreamsController` 整合測試：涵蓋 GET all（200）、GET by id（200/404）、POST（201）的 HTTP 回應
  - [x] `dotnet test` 輸出全部 PASS，無失敗測試
  - [x] 測試不依賴外部服務（資料庫、Anthropic API）
- **依賴任務：** TASK-002
- **QA 報告：** 2026-04-01 QA Agent — dotnet test: 17/17 passed（8 DreamService + 4 AnalyzeAsync + 4 DreamsController + 1 placeholder）。InMemory DB per-test isolation 確認。NSubstitute mock IAnthropicService 確認。詳見 `.agents/reviews/2026-03-30-qa-TASK-006.md`。
- **備註：** 詳細測試案例設計見設計文件；InMemory DB 每個測試用獨立 database name 隔離
- **Merge 至 main：** 2026-04-01（包含於 TASK-006 合併，commit ed7dcaf）

---

### TASK-004：建立前端 Vitest 測試設定

- **狀態：** done
- **Priority：** P0
- **Assignee：** Engineer-C
- **Branch：** feature/TASK-004-frontend-test-setup
- **設計文件：** `.agents/designs/2026-03-30-testing-infrastructure.md`
- **規格文件：** `.agents/specs/2026-03-27-testing-infrastructure.md`
- **涉及檔案：**
  - `frontend/vitest.config.ts`（新增）
  - `frontend/src/test/setup.ts`（新增）
  - `frontend/package.json`（更新 devDependencies 和 scripts）
  - `frontend/tsconfig.app.json`（更新，加入 vitest/globals types）
- **驗收條件：**
  - [x] 安裝 vitest、@testing-library/react、@testing-library/user-event、@testing-library/jest-dom、jsdom
  - [x] `vitest.config.ts` 設定完成（environment: jsdom、setupFiles 指向 setup.ts）
  - [x] `package.json` 新增 `test`（vitest watch）和 `test:run`（vitest run）scripts
  - [x] `npm run test:run` 可執行（初始無測試時輸出 0 tests passed）
  - [x] TypeScript 能識別 `describe`/`it`/`expect` 全域型別
- **依賴任務：** 無
- **QA 報告：** 2026-04-01 QA Agent — npm run build: 234 modules 無錯誤。npm run lint: 0 errors/warnings。npm run test:run: 4 passed / 38 tests。vitest.config.ts 及 setup.ts 內容符合設計文件。詳見 `.agents/reviews/2026-03-30-qa-TASK-005.md`。
- **備註：** vitest.config.ts 額外加入 `passWithNoTests: true`（合理超規，讓 CI 在無測試時不報錯）
- **Merge 至 main：** 2026-04-01（包含於 TASK-005 合併，commit 156714f）

---

### TASK-005：撰寫前端 Vitest 元件測試套件

- **狀態：** done
- **Priority：** P0
- **Assignee：** Engineer-C
- **Branch：** feature/TASK-005-frontend-tests
- **設計文件：** `.agents/designs/2026-03-30-testing-infrastructure.md`
- **規格文件：** `.agents/specs/2026-03-27-testing-infrastructure.md`
- **涉及檔案：**
  - `frontend/src/components/dream/DreamCard.test.tsx`（新增）
  - `frontend/src/components/dream/EmotionBadge.test.tsx`（新增）
  - `frontend/src/components/dream/DreamTypeBadge.test.tsx`（新增）
  - `frontend/src/types/dream.test.ts`（新增）
- **驗收條件：**
  - [x] `DreamCard` 元件測試：驗證正確渲染標題、日期、EmotionBadge、DreamTypeBadge
  - [x] `EmotionBadge` 元件測試：所有 6 種 emotion 值顯示正確中文標籤
  - [x] `DreamTypeBadge` 元件測試：所有 3 種 type 值顯示正確中文標籤
  - [x] `dreamSchema`（Zod）單元測試：合法輸入通過、不合法輸入（空標題、超長標題、非法 enum）驗證失敗
  - [x] `npm run test:run` 輸出全部 PASS（4 test files, 38 tests）
  - [x] 測試不發送真實 HTTP 請求
- **依賴任務：** TASK-004
- **QA 報告：** 2026-04-01 QA Agent — npm run build: 通過。npm run lint: 通過。npm run test:run: 4 passed / 38 tests。DreamCard 使用 MemoryRouter 包裹，EmotionBadge 涵蓋全部 6 種 emotion，DreamTypeBadge 涵蓋全部 3 種 type，dreamSchema Zod v4 相容性確認。詳見 `.agents/reviews/2026-03-30-qa-TASK-005.md`。
- **備註：** 只測試元件渲染和 Zod 邏輯，不測試 API hooks（留待後續迭代）
- **Merge 至 main：** 2026-04-01（commit 156714f）

---

### TASK-006：更新 CI Workflow 加入測試步驟

- **狀態：** done
- **Priority：** P0
- **Assignee：** Engineer-D
- **Branch：** feature/TASK-006-ci-add-tests
- **設計文件：** `.agents/designs/2026-03-30-testing-infrastructure.md`
- **規格文件：** `.agents/specs/2026-03-27-ci-pipeline.md`
- **涉及檔案：**
  - `.github/workflows/ci.yml`（更新，加入測試步驟）
- **驗收條件：**
  - [x] 後端 Job 加入 `dotnet test --no-build --verbosity normal`（working-directory: `backend/`）
  - [x] 前端 Job 加入 `npm run test:run`（working-directory: `frontend/`）
  - [ ] CI 在 GitHub Actions 實際執行時所有測試通過，顯示綠勾（待 push 後確認）
  - [ ] CI 整體執行時間仍控制在 5 分鐘以內（待 push 後確認）
- **依賴任務：** TASK-001、TASK-003、TASK-005
- **QA 報告：** 2026-04-01 QA Agent — YAML 靜態驗證通過，jobs 結構、觸發條件、快取策略、測試步驟 working-directory 均符合設計文件。本地 dotnet test 17/17 passed。GitHub Actions 實際執行需待 push 確認。詳見 `.agents/reviews/2026-03-30-qa-TASK-006.md`。
- **備註：** 後端測試步驟使用步驟層級 working-directory: backend 覆蓋 Job 預設，確保找到 DreamJournal.sln
- **Merge 至 main：** 2026-04-01（commit ed7dcaf）

---

## 🔵 qa-passed

_（Sprint #1 所有任務已完成 merge）_

---

## 🟡 review-ready

---

## 🔴 in-progress

---

## 📋 backlog（待 Architect 設計）

> Architect 完成技術設計後，這些項目會被拆分為具體任務並移到 ready

| ID | 功能 | Priority | 規格文件 |
|----|------|----------|---------|
| BL-003 | 用戶認證系統（JWT） | P0 | [2026-03-27-jwt-authentication.md](../specs/2026-03-27-jwt-authentication.md) ✅ approved — 等 BL-001/002 完成後開始 |

---

## 任務模板

當 Architect 新增任務時，使用以下格式：

```markdown
### TASK-{序號}：{任務標題}

- **狀態：** ready / in-progress / review-ready / qa-passed / done
- **Priority：** P{0/1/2/3}
- **Assignee：** （認領時填寫）
- **Branch：** feature/TASK-{序號}-{slug}
- **設計文件：** `.agents/designs/{file}.md`
- **規格文件：** `.agents/specs/{file}.md`
- **涉及檔案：** （列出主要檔案）
- **驗收條件：**
  - [ ] {條件 1}
  - [ ] {條件 2}
- **依賴任務：** 無 / TASK-{序號}
- **QA 報告：** （完成後填寫）
- **備註：** （狀態說明、bug 回報等）
```

---

## 狀態流程

```
backlog → ready（Architect 設計完） → in-progress（Engineer 認領）
→ review-ready（開發完成） → qa-passed（QA 通過）→ done（merge 到 main）
```

---

## Sprint #3 — UI Redesign (BL-UI)

| Task | Description | Status |
|------|-------------|--------|
| TASK-UI-01 | Tailwind color token update | ✅ Done |
| TASK-UI-02 | Google Fonts + global body styles | ✅ Done |
| TASK-UI-03 | Button/Input/Textarea/Select redesign | ✅ Done |
| TASK-UI-04 | Navbar + RootLayout redesign | ✅ Done |
| TASK-UI-05 | DreamCard + badge components | ✅ Done |
| TASK-UI-06 | DreamListPage grid + empty state | ✅ Done |
| TASK-UI-07 | Login/Register glass card pages | ✅ Done |

**Theme:** Light dreamy (#e0ffff primary, lavender #d4a5f5, rose #f8a8d8)
**Fonts:** Nunito (body) + Quicksand (headings)
**Completed:** 2026-04-01
