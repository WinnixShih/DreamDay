# 功能規格：GitHub Actions CI Pipeline

> **Backlog ID：** BL-001
> **撰寫日期：** 2026-03-27
> **PM：** PM Agent

---

## 背景與動機

目前 DreamLog 的開發流程完全依賴人工驗證。每次 Pull Request 合併前，沒有自動化機制確認程式碼能正確建置、測試通過，導致以下風險：

1. **回歸風險**：程式碼改動可能破壞現有功能，但無法在 review 前自動偵測
2. **人工成本**：開發者需手動在本地執行 `dotnet build` 和 `npm run build` 才能確認
3. **信心不足**：沒有 CI 的情況下，難以安心快速迭代

Sprint #1 目標明確：建立 CI/CD Pipeline，讓每一個 PR 都有自動化保護。這是所有後續功能安全開發的前提。

---

## 用戶故事

- 作為**開發者**，我希望每次推送程式碼到 GitHub 時，CI 能自動執行建置與測試，以便在 code review 前就能發現問題
- 作為**開發者**，我希望 PR 無法在 CI 失敗的情況下被合併，以便保護 main 分支的穩定性
- 作為**PM/CEO**，我希望能在 GitHub PR 頁面直接看到 CI 狀態（綠燈/紅燈），以便快速判斷是否可以合併

---

## 驗收條件

- [ ] 推送到任何 branch 時，GitHub Actions 自動觸發 CI workflow
- [ ] CI workflow 包含後端建置檢查：`dotnet build` 在 `backend/DreamJournal.API/` 成功執行
- [ ] CI workflow 包含前端建置檢查：`npm run build`（含 TypeScript 型別檢查）在 `frontend/` 成功執行
- [ ] CI workflow 包含前端 lint 檢查：`npm run lint` 通過
- [ ] 當後端或前端建置失敗時，CI 整體標記為 FAILED，PR 顯示紅叉
- [ ] 當所有步驟通過時，CI 整體標記為 SUCCESS，PR 顯示綠勾
- [ ] CI 執行時間控制在 5 分鐘以內（一般情況）
- [ ] BL-002（測試基礎設施）完成後，CI 自動包含測試執行步驟

---

## 範圍界定

### 包含（In Scope）
- GitHub Actions workflow 設定檔（`.github/workflows/ci.yml`）
- 後端 .NET 8 建置檢查（`dotnet build`）
- 後端測試執行（xUnit，BL-002 完成後啟用）
- 前端 TypeScript 建置（`npm run build`）
- 前端 ESLint 檢查（`npm run lint`）
- 前端單元測試（Vitest，BL-002 完成後啟用）
- PR 狀態檢查（required status checks）設定說明

### 不包含（Out of Scope）
- CD（持續部署）到任何環境 — 本次只做 CI
- Docker image 建置與推送
- 效能測試或 E2E 測試
- 環境變數/Secret 管理（Anthropic API Key 等）— 測試環境下跳過需要 API key 的測試
- 部署到 staging/production 環境

---

## 設計參考

### Workflow 觸發條件

```
觸發：push 到任何 branch，或 PR 指向 main branch
```

### Jobs 結構（並行執行）

```
CI Pipeline
├── Job 1: backend-build
│   ├── actions/checkout
│   ├── Setup .NET 8
│   ├── dotnet restore
│   ├── dotnet build --no-restore
│   └── dotnet test（BL-002 完成後啟用）
│
└── Job 2: frontend-build
    ├── actions/checkout
    ├── Setup Node.js 20
    ├── npm ci
    ├── npm run lint
    └── npm run build
```

### 環境需求
- 後端：.NET 8 SDK，無需資料庫連線（建置階段不需要）
- 前端：Node.js 20 LTS

---

## 優先級與複雜度

- **優先級：** P0（必做，影響開發安全性）
- **預估複雜度：** Small（< 1 天）
  - 主要工作是撰寫一個 YAML workflow 檔案
  - 無需修改現有程式碼
  - 環境相對簡單（後端不需要 DB 連線即可 build）

---

## 依賴關係

- **前置依賴：** 無（可立即開始）
- **後續解鎖：** BL-002（測試基礎設施）完成後，需回來更新此 workflow 加入測試步驟
- **建議順序：** BL-001 → BL-002（測試加入 CI）→ BL-003（認證）

---

## 備註

- `.github/workflows/ci.yml` 為唯一需要新增的檔案
- `appsettings.Development.json` 不在 git 中，需確認後端 build 在沒有此檔案的情況下能通過（`dotnet build` 只檢查編譯，不需要 runtime config）
- 未來可在此基礎上加入 `dotnet format` 程式碼風格檢查
