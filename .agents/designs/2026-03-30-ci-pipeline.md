# 技術設計：GitHub Actions CI Pipeline

**規格文件：** `.agents/specs/2026-03-27-ci-pipeline.md`
**設計日期：** 2026-03-30
**預估開發時間：** 0.5 天

## 架構概覽

本功能僅涉及新增一個 GitHub Actions workflow 設定檔（`.github/workflows/ci.yml`），不修改任何應用程式碼。

CI Pipeline 採用兩個並行 Job 架構：
- `backend-build`：在 ubuntu-latest 上啟動 .NET 8 SDK，執行 restore → build，BL-002 完成後加入 `dotnet test`
- `frontend-build`：在 ubuntu-latest 上啟動 Node.js 20 LTS，執行 npm ci → lint → build（TypeScript 型別檢查內含於 `npm run build`）

兩個 Job 可完全並行執行，各自獨立失敗/成功，加速整體 CI 時間。

觸發條件：
- `push` 到任何 branch
- `pull_request` 指向 `main` branch

## 資料庫變更

無（此功能不涉及 DB 變更）

## 後端 API 變更

無（此功能不涉及後端 API）

## 前端變更

無（此功能不涉及前端程式碼）

## 新增 workflow 設定檔

### 檔案路徑
`.github/workflows/ci.yml`

### 設計細節

**後端 Job（`backend-build`）：**
- Runner：`ubuntu-latest`
- working-directory：`backend/DreamJournal.API`
- Steps：
  1. `actions/checkout@v4`
  2. `actions/setup-dotnet@v4`（dotnet-version: `8.0.x`）
  3. `dotnet restore`
  4. `dotnet build --no-restore --configuration Release`
  5. （BL-002 完成後加入）`dotnet test --no-build --verbosity normal`，working-directory 切到 `backend/`

**前端 Job（`frontend-build`）：**
- Runner：`ubuntu-latest`
- working-directory：`frontend`
- Steps：
  1. `actions/checkout@v4`
  2. `actions/setup-node@v4`（node-version: `20`，cache: `npm`，cache-dependency-path: `frontend/package-lock.json`）
  3. `npm ci`
  4. `npm run lint`
  5. `npm run build`
  6. （BL-002 完成後加入）`npm run test -- --run`

**快取策略：**
- 後端：`actions/cache` 快取 `~/.nuget/packages`，key 基於 `*.csproj` hash
- 前端：`setup-node` 內建 npm cache，key 基於 `package-lock.json`

## 技術決策

1. **並行 Jobs 而非 Steps**：後端與前端完全獨立，並行可將 CI 時間縮短約一半（各自約 2-3 分鐘）
2. **ubuntu-latest 而非 windows-latest**：Linux runner 更快、更便宜，.NET 8 和 Node.js 20 均完整支援
3. **`dotnet build --configuration Release`**：確保 Release mode 可通過建置，比 Debug 更嚴格
4. **npm ci 而非 npm install**：確保 CI 環境使用 lock file，避免版本漂移
5. **後端 build working-directory 設為 API 專案層級**：避免需要 `.sln` 仍可執行 build；BL-002 加入測試時改到 `backend/` 層執行 `dotnet test`，讓 test runner 自動尋找所有測試專案
6. **不設定 branch protection rules 在此 Task**：屬於 GitHub repo 設定，由人工在 GitHub UI 完成，或在設計文件說明操作步驟即可

## PR Branch Protection 設定說明（人工操作）

CI 完成後，建議在 GitHub Repo Settings → Branches → Add branch protection rule 中：
1. Branch name pattern：`main`
2. 勾選 "Require status checks to pass before merging"
3. 新增 status checks：`backend-build`、`frontend-build`
4. 勾選 "Require branches to be up to date before merging"

## 風險與注意事項

- `appsettings.Development.json` 不在 git 中，但 `dotnet build` 是編譯期操作，不需要 runtime config，不影響 CI
- 後端 `Program.cs` 中使用 `UseNpgsql`，連線字串僅在 runtime 才需要，build 階段不受影響
- 初次設定後，若 `eslint.config.js` 規則較嚴格，可能導致 lint 步驟失敗，需先修正現有 lint 錯誤

## 任務依賴關係

- TASK-001（此任務）：無前置依賴，可立即開始
- TASK-001 完成後，BL-002 實作完成時需回來更新 `.github/workflows/ci.yml` 加入測試步驟（在 TASK-004/TASK-005 中完成）
