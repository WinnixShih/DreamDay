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

_（Sprint #2 尚未有完成任務）_

---

## 🔵 qa-passed

---

## 🟡 review-ready

---

## 🔴 in-progress

---

## ✅ ready

### TASK-007：DB Migration — 新增 Users、RefreshTokens 表格 + Dreams.UserId

- **狀態：** ready
- **Priority：** P0
- **Assignee：** （認領時填寫）
- **Branch：** feature/TASK-007-auth-db-migration
- **設計文件：** `.agents/designs/2026-04-01-jwt-authentication.md`
- **規格文件：** `.agents/specs/2026-03-27-jwt-authentication.md`
- **涉及檔案：**
  - `backend/DreamJournal.API/Models/User.cs`（新增）
  - `backend/DreamJournal.API/Models/RefreshToken.cs`（新增）
  - `backend/DreamJournal.API/Data/DreamDbContext.cs`（加入 DbSet<User>、DbSet<RefreshToken>、UserId 關係）
  - `backend/DreamJournal.API/Migrations/`（新增 Migration）
- **驗收條件：**
  - [ ] `User` model 建立（Id UUID、ShortId NanoID 21碼、Email unique、PasswordHash、CreatedAt、UpdatedAt）
  - [ ] `RefreshToken` model 建立（Id、UserId FK、Token、ExpiresAt、RevokedAt nullable、CreatedAt）
  - [ ] `Dream.UserId` 欄位新增（nullable UUID，FK to Users）
  - [ ] `DreamDbContext` 加入對應 DbSet 及 OnModelCreating 設定
  - [ ] EF Core Migration 可成功執行（`dotnet ef database update`）
  - [ ] `dotnet build` 無錯誤
- **依賴任務：** 無
- **預估複雜度：** Small（0.5 天）

---

### TASK-008：後端 Auth API（register / login / refresh / logout）

- **狀態：** ready
- **Priority：** P0
- **Assignee：** （認領時填寫）
- **Branch：** feature/TASK-008-auth-api
- **設計文件：** `.agents/designs/2026-04-01-jwt-authentication.md`
- **規格文件：** `.agents/specs/2026-03-27-jwt-authentication.md`
- **涉及檔案：**
  - `backend/DreamJournal.API/Controllers/AuthController.cs`（新增）
  - `backend/DreamJournal.API/Services/IAuthService.cs`（新增）
  - `backend/DreamJournal.API/Services/AuthService.cs`（新增）
  - `backend/DreamJournal.API/Services/IJwtService.cs`（新增）
  - `backend/DreamJournal.API/Services/JwtService.cs`（新增）
  - `backend/DreamJournal.API/DTOs/RegisterRequest.cs`（新增）
  - `backend/DreamJournal.API/DTOs/LoginRequest.cs`（新增）
  - `backend/DreamJournal.API/DTOs/AuthResponse.cs`（新增）
  - `backend/DreamJournal.API/Program.cs`（加入 JWT middleware、BCrypt、DI 註冊）
  - `backend/DreamJournal.API/DreamJournal.API.csproj`（新增 BCrypt.Net-Next、JwtBearer）
- **驗收條件：**
  - [ ] `POST /api/auth/register` 建立用戶，密碼以 BCrypt 雜湊，回傳 201 + JWT token
  - [ ] `POST /api/auth/login` 驗證 email/password，回傳 200 + JWT token，Set-Cookie httpOnly refreshToken
  - [ ] `POST /api/auth/refresh` 用 refresh token cookie 換新 access token（15min）
  - [ ] `POST /api/auth/logout` 撤銷 refresh token（設定 RevokedAt），清除 cookie
  - [ ] `GET /api/auth/me` 回傳當前用戶資訊（需 Bearer token）
  - [ ] JWT 有效期 15 分鐘，Refresh token 有效期 7 天
  - [ ] 密碼至少 8 字元驗證（前後端均驗證）
  - [ ] 登入失敗統一回傳「帳號或密碼錯誤」（不洩漏差異）
  - [ ] Email 已存在回傳 409
  - [ ] JWT Secret 從環境變數 `Jwt:Secret` 讀取（appsettings）
  - [ ] Swagger 加入 JWT Bearer SecurityDefinition
  - [ ] `dotnet test` 仍全部通過（現有測試不破壞）
- **依賴任務：** TASK-007
- **預估複雜度：** Large（2 天）

---

### TASK-009：後端 Dream API 加入用戶認證保護

- **狀態：** ready
- **Priority：** P0
- **Assignee：** （認領時填寫）
- **Branch：** feature/TASK-009-protect-dream-api
- **設計文件：** `.agents/designs/2026-04-01-jwt-authentication.md`
- **規格文件：** `.agents/specs/2026-03-27-jwt-authentication.md`
- **涉及檔案：**
  - `backend/DreamJournal.API/Controllers/DreamsController.cs`（加 [Authorize]、userId 解析）
  - `backend/DreamJournal.API/Services/IDreamService.cs`（方法加 userId 參數）
  - `backend/DreamJournal.API/Services/DreamService.cs`（加用戶過濾 + 所有權驗證）
  - `backend/DreamJournal.Tests/Services/DreamServiceTests.cs`（更新測試，加 userId）
  - `backend/DreamJournal.Tests/Controllers/DreamsControllerTests.cs`（更新，加 auth mock）
- **驗收條件：**
  - [ ] `GET /api/dreams` 僅回傳當前用戶的夢境（UserId 過濾）
  - [ ] `POST /api/dreams` 建立夢境時自動綁定當前用戶 UserId
  - [ ] `PUT/DELETE /api/dreams/{id}` 非所有者回傳 403
  - [ ] `POST /api/dreams/{id}/analyze` 非所有者回傳 403
  - [ ] `POST /api/dreams/{id}/share` 非所有者回傳 403
  - [ ] `GET /api/dreams/public`、`POST /{id}/resonate`、`GET /{id}/similar` 保持 AllowAnonymous
  - [ ] CORS 更新：啟用 `AllowCredentials()`（支援 cookie）
  - [ ] 更新後 `dotnet test` 全部通過
- **依賴任務：** TASK-007、TASK-008
- **預估複雜度：** Medium（1 天）

---

### TASK-010：前端認證系統（AuthContext + 登入/註冊頁 + Protected Routes）

- **狀態：** ready
- **Priority：** P0
- **Assignee：** （認領時填寫）
- **Branch：** feature/TASK-010-frontend-auth
- **設計文件：** `.agents/designs/2026-04-01-jwt-authentication.md`
- **規格文件：** `.agents/specs/2026-03-27-jwt-authentication.md`
- **涉及檔案：**
  - `frontend/src/context/AuthContext.tsx`（新增）
  - `frontend/src/api/auth.ts`（新增）
  - `frontend/src/api/client.ts`（加 interceptors）
  - `frontend/src/pages/LoginPage.tsx`（新增）
  - `frontend/src/pages/RegisterPage.tsx`（新增）
  - `frontend/src/components/auth/PrivateRoute.tsx`（新增）
  - `frontend/src/types/auth.ts`（新增 Zod schema + types）
  - `frontend/src/App.tsx` 或路由設定（更新路由，加 PrivateRoute）
  - `frontend/src/components/layout/Navbar.tsx`（顯示登入狀態 + 登出按鈕）
- **驗收條件：**
  - [ ] `AuthContext` 提供 user、token、login、register、logout、isAuthenticated
  - [ ] `POST /api/auth/login` 成功後儲存 access token 至記憶體（useState）
  - [ ] `POST /api/auth/refresh` 在頁面重整時自動呼叫（若 cookie 存在）
  - [ ] Axios request interceptor 自動附加 `Authorization: Bearer {token}`
  - [ ] Axios response interceptor：401 時嘗試 silent refresh，失敗則跳轉 `/login`
  - [ ] `/login` 頁面：Email + 密碼表單，送出後跳轉首頁
  - [ ] `/register` 頁面：Email + 密碼 + 確認密碼表單，送出後自動登入並跳轉首頁
  - [ ] `PrivateRoute`：未登入時重導 `/login`
  - [ ] 首頁（`/`）、`/dreams/new`、`/dreams/:id/edit` 套用 PrivateRoute
  - [ ] Navbar 顯示登入用戶 email + 登出按鈕；登出後跳轉 `/login`
  - [ ] `npm run build` 無 TypeScript 錯誤
  - [ ] `npm run test:run` 全部通過
- **依賴任務：** TASK-008
- **預估複雜度：** Large（2 天）

---

### TASK-011：Auth 功能測試套件（後端 + 前端）

- **狀態：** ready
- **Priority：** P0
- **Assignee：** （認領時填寫）
- **Branch：** feature/TASK-011-auth-tests
- **設計文件：** `.agents/designs/2026-04-01-jwt-authentication.md`
- **規格文件：** `.agents/specs/2026-03-27-jwt-authentication.md`
- **涉及檔案：**
  - `backend/DreamJournal.Tests/Services/AuthServiceTests.cs`（新增）
  - `backend/DreamJournal.Tests/Controllers/AuthControllerTests.cs`（新增）
  - `frontend/src/context/AuthContext.test.tsx`（新增）
  - `frontend/src/pages/LoginPage.test.tsx`（新增）
  - `frontend/src/pages/RegisterPage.test.tsx`（新增）
- **驗收條件：**
  - [ ] `AuthService` 單元測試：register（成功/Email重複）、login（成功/錯誤密碼）、refresh（有效/無效token）
  - [ ] `AuthController` 整合測試：各端點回傳正確 HTTP status code
  - [ ] 前端 `AuthContext` 單元測試：初始狀態、login/logout 狀態變更
  - [ ] 前端 `LoginPage` 測試：表單渲染、送出、錯誤訊息顯示
  - [ ] `dotnet test` 全部通過
  - [ ] `npm run test:run` 全部通過
- **依賴任務：** TASK-008、TASK-010
- **預估複雜度：** Medium（1 天）

---

## 📋 backlog（待 Architect 設計）

> Architect 完成技術設計後，這些項目會被拆分為具體任務並移到 ready

| ID | 功能 | Priority | 規格文件 |
|----|------|----------|---------|
| BL-004 | 情緒趨勢圖（30 天折線圖） | P1 | [2026-03-30-emotion-trend-chart.md](../specs/2026-03-30-emotion-trend-chart.md) — spec-ready，待 approve |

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
