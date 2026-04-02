# 功能規格：前後端測試基礎設施（xUnit + Vitest）

> **Backlog ID：** BL-002
> **撰寫日期：** 2026-03-27
> **PM：** PM Agent

---

## 背景與動機

DreamLog 目前擁有完整的前後端功能（CRUD、AI 分析、社群功能），但**零測試覆蓋率**。這意味著：

1. **無法安全重構**：任何改動都可能引入隱性 bug，開發者只能靠手動點擊測試
2. **認證系統風險**：BL-003（JWT 認證）是安全敏感功能，沒有測試基礎設施就貿然開發，風險極高
3. **CI 效益打折**：BL-001（CI Pipeline）如果沒有測試可跑，只能做建置檢查，保護力有限

建立測試基礎設施是一次性投資，之後每個新功能都會因此受益。這也是 Sprint #1 的核心目標之一。

---

## 用戶故事

- 作為**後端開發者**，我希望能用 xUnit 撰寫 API 邏輯的單元測試，以便在不啟動資料庫的情況下驗證業務邏輯正確性
- 作為**前端開發者**，我希望能用 Vitest 撰寫 React 元件測試，以便確認 UI 元件在各種狀態下的行為符合預期
- 作為**開發者**，我希望在本地只需一行指令就能執行所有測試，以便快速獲得反饋
- 作為**開發者**，我希望 CI pipeline 自動執行測試，以便 PR 合併前確認所有測試通過

---

## 驗收條件

### 後端（xUnit）
- [ ] 建立 `backend/DreamJournal.Tests/` 專案，加入 `.sln` 中
- [ ] `DreamService` 單元測試：CRUD 操作的主要路徑通過測試（使用 InMemory DbContext 或 Mock）
- [ ] `DreamService.AnalyzeAsync` 單元測試：驗證正確呼叫 `IAnthropicService` 並儲存分析結果
- [ ] `DreamsController` 整合測試：至少涵蓋 GET all、GET by id、POST 的 HTTP 回應碼與 response body 格式
- [ ] `dotnet test` 在 `backend/` 根目錄可執行，輸出測試結果摘要
- [ ] 測試不依賴外部服務（資料庫、Anthropic API）

### 前端（Vitest）
- [ ] 安裝並設定 Vitest + `@testing-library/react` + `@testing-library/user-event`
- [ ] `DreamCard` 元件測試：驗證正確渲染標題、日期、情緒 badge、類型 badge
- [ ] `EmotionBadge` 元件測試：驗證各 emotion 值對應正確的文字與 CSS class
- [ ] `DreamTypeBadge` 元件測試：驗證各 type 值對應正確的文字
- [ ] `dreamFormSchema`（Zod）單元測試：驗證合法/不合法輸入的 validation 行為
- [ ] `npm run test` 指令可執行，輸出測試結果
- [ ] 測試不發送真實 HTTP 請求（需設定 MSW 或 vitest mock）

### 整合
- [ ] 更新 BL-001 的 CI workflow，加入後端測試步驟（`dotnet test`）
- [ ] 更新 BL-001 的 CI workflow，加入前端測試步驟（`npm run test -- --run`）

---

## 範圍界定

### 包含（In Scope）
- 後端：xUnit 測試專案設定 + 初始測試套件（DreamService + Controller）
- 前端：Vitest 設定 + Testing Library + 初始元件測試
- Mock 策略：後端用 Mock/InMemory，前端用 vitest mock
- `package.json` 新增 `test` script
- CI workflow 更新（與 BL-001 協作）
- 測試覆蓋率基準建立（不要求特定百分比，但要能測量）

### 不包含（Out of Scope）
- E2E 測試（Playwright/Cypress）— 未來再考慮
- 100% 覆蓋率目標 — 本次建立基礎，後續逐步補充
- 效能測試（load testing）
- 快照測試（snapshot testing）
- API contract testing

---

## 設計參考

### 後端測試結構

```
backend/
├── DreamJournal.API/          （現有）
└── DreamJournal.Tests/        （新增）
    ├── DreamJournal.Tests.csproj
    ├── Services/
    │   ├── DreamServiceTests.cs
    │   └── AnthropicServiceTests.cs
    └── Controllers/
        └── DreamsControllerTests.cs
```

**後端測試套件說明：**
- `DreamServiceTests`：使用 `Microsoft.EntityFrameworkCore.InMemory`，測試 CRUD 邏輯
- `AnthropicServiceTests`：Mock `IAnthropicService`，測試 AnalyzeAsync 的整合
- `DreamsControllerTests`：使用 `WebApplicationFactory<Program>`，做輕量整合測試

### 前端測試結構

```
frontend/
├── src/
│   ├── components/
│   │   └── dream/
│   │       ├── DreamCard.tsx
│   │       └── DreamCard.test.tsx    （新增）
│   └── types/
│       ├── dream.ts
│       └── dream.test.ts             （新增，Zod schema 測試）
└── vitest.config.ts                  （新增）
```

### 必要套件

**後端 NuGet：**
- `Microsoft.EntityFrameworkCore.InMemory`
- `Moq` 或 `NSubstitute`
- `Microsoft.AspNetCore.Mvc.Testing`

**前端 npm：**
- `vitest`
- `@testing-library/react`
- `@testing-library/user-event`
- `@testing-library/jest-dom`
- `jsdom`（vitest environment）
- `msw`（可選，用於 API mock）

---

## 優先級與複雜度

- **優先級：** P0（必做，所有後續功能的安全基礎）
- **預估複雜度：** Medium（1-3 天）
  - 後端：設定 xUnit 專案 + 撰寫初始測試套件（約 1 天）
  - 前端：設定 Vitest + 撰寫初始元件測試（約 1 天）
  - CI 整合與除錯（約 0.5 天）

---

## 依賴關係

- **前置依賴：** BL-001（CI Pipeline）建議先完成，但技術上可並行
- **後續解鎖：**
  - BL-003（JWT 認證）：認證邏輯需要有測試保護
  - 所有後續功能開發：每個新功能都應附帶測試
- **與 BL-001 的協作點：** BL-002 完成後需更新 `.github/workflows/ci.yml`，加入測試步驟

---

## 備註

- 測試不應依賴 `appsettings.Development.json`（不在 git 中），需用 test-specific 設定
- Anthropic API key 在測試環境中應被 mock，不發送真實請求（避免費用與 CI 環境限制）
- 初期目標是「能跑」而非「高覆蓋率」，建立文化和工具鏈比數字更重要
